using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using DG.Tweening;

public class GameState : GameStateBase, IZoneController, ICardController, ICharacterCardController
{
    public override GameStateType StateType => GameStateType.Game;

    [SerializeField] private Canvas _canvas;
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _cardsLeftText;
    [SerializeField] private RectTransform _cardStartPos;
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _redistributeCard;
    [Space]
    [SerializeField] private InteractZoneBase[] _allZones;
    [SerializeField] private InteractZoneBase _emptyZone;
    [Space]
    [SerializeField] private InteractZoneDistribution[] _distributionZones;
    [SerializeField] private InteractCharacterZone _characterZone;
    [SerializeField] private CardCharacter _characterCard;
    [Space]
    [SerializeField] private int _cardsNum;
    [Space]
    [SerializeField] private Vector2 _dragOffSet;
    [Space]
    [SerializeField] private DamageDealer _damageDealer;
    [SerializeField] private HealDealer _healDealer;
    [Space]
    [SerializeField] private CardSummonerBase _cardSummoner;
    [SerializeField] private CardSummonerBase _lifedrawCard;
    [Space]
    [SerializeField] private StateObject[] _stateObjects;

    private CardBase _dragCard;
    private Coroutine _process;

    private int _gold;
    private int _distributedCard;
    private int _tempCard;

    private CardBase[] _cards;
    
    private Camera _cachedCamera;
    private RectTransform _dragCardParent;
    private int _allZonesLength;
    private int _distributionZonesLength;
    private int _stateObjectsLength;
    private const float DRAG_SCALE = 1.1f;
    private static readonly Vector3 ScaleOne = Vector3.one;
    private static readonly Vector3 ScaleDrag = Vector3.one * DRAG_SCALE;

    public override void Init(GameController controller)
    {
        base.Init(controller);

        _allZonesLength = _allZones.Length;
        _distributionZonesLength = _distributionZones.Length;
        _stateObjectsLength = _stateObjects.Length;
        _cachedCamera = Camera.main;

        for (int i = 0; i < _stateObjectsLength; i++)
            _stateObjects[i].Init();

        for (int i = 0; i < _allZonesLength; i++)
            _allZones[i].Init(this, this);

        _cards = new CardBase[_cardsNum];

        _characterCard.Init(this, this);

        _redistributeCard.onClick.AddListener(TryMakeRedistribution);
        _pauseButton.onClick.AddListener(OnPauseButtonClick);
    }
    
    private void OnPauseButtonClick()
    {
        _controller.LaunchState(GameStateType.Pause);
    }
    public override void ContinState()
    {
        for (int i = 0; i < _stateObjectsLength; i++)
            _stateObjects[i].Continue();

        for (int i = 0; i < _allZonesLength; i++)
            _allZones[i].StartLerpingCard();

        _process = StartCoroutine(ProcessDragUpdate());
    }
    
    public override void LaunchState()
    {
        if (_process != null)
            StopCoroutine(_process);

        _distributedCard = int.MinValue;

        for (int i = 0; i < _stateObjectsLength; i++)
            _stateObjects[i].Launch();

        int cardsLength = _cards.Length;
        for (int i = 0; i < cardsLength; i++)
        {
            _cards[i] = _cardSummoner.SummonCard();
            _cards[i].Init(this, this);
            _cards[i].Hide(0);
        }

        _tempCard = 0;
        _gold = 0;
        UpdateCardsLeftText();
        _dragCard = null;

        UpdateGoldText();

        for (int i = 0; i < _allZonesLength; i++)
            _allZones[i].StartLerpingCard();

        _characterCard.Show();
        _characterZone.InteractCard(_characterCard);

        for (int i = 0; i < cardsLength; i++)
            _cards[i].Init(this, this);

        ShuffleCardArray(0);

        MakeDistribution();

        _process = StartCoroutine(ProcessDragUpdate());
    }

    public override void StopState()
    {
        for (int i = 0; i < _stateObjectsLength; i++)
            _stateObjects[i].Stop();

        if (_process != null)
            StopCoroutine(_process);

        for (int i = 0; i < _allZonesLength; i++)
            _allZones[i].StopLerpingCard();
    }
    
    private void UpdateGoldText()
    {
        _goldText.text = _gold.ToString();
    }
    
    private void UpdateCardsLeftText()
    {
        _cardsLeftText.text = (_cards.Length - _tempCard).ToString();
    }

    public void Lose()
    {
        SaveManager.SaveInt(SaveManager.SaveKey.TempBalanse, _gold);
        _controller.LaunchState(GameStateType.Lose);
    }
    public void Win()
    {
        SaveManager.SaveInt(SaveManager.SaveKey.TempBalanse, _gold);

        int balanse = SaveManager.GetInt(SaveManager.SaveKey.Balanse);
        balanse += _gold;
        SaveManager.SaveInt(SaveManager.SaveKey.Balanse, balanse);

        _controller.LaunchState(GameStateType.Win);
    }

    public void InteractToCharacterCard(CardBase card)
    {
        card.Interact(_characterCard);
    }

    public void AddMoney(int value)
    {
        _gold += value;
        UpdateGoldText();
    }

    private InteractZoneBase _zoneOfDragCard;

    public void OnDown(InteractZoneBase interactZone, CardBase card)
    {
        if (_dragCard != null) return;

        for (int i = 0; i < _allZonesLength; i++)
        {
            if (_allZones[i].CanInteractCard(card))
                _allZones[i].Mark(true);
        }

        _zoneOfDragCard = interactZone;
        _zoneOfDragCard.StopLerpingCard();
        _dragCard = card;
        SoundsManager.PlaySound("Cart_1");
        _dragCard.transform.localScale = ScaleDrag;
        _dragCard.RectTransform.SetAsLastSibling();
    }

    public void OnUp(InteractZoneBase interactZone)
    {
        if (_dragCard != null && interactZone.CanInteractCard(_dragCard))
        {
            SoundsManager.PlaySound("Cart_2");
            interactZone.InteractCard(_dragCard);
        }

        if (_zoneOfDragCard != null)
            _zoneOfDragCard.StartLerpingCard();

        for (int i = 0; i < _allZonesLength; i++)
            _allZones[i].Mark(false);

        _zoneOfDragCard = null;

        if (_dragCard != null)
        {
            _dragCard.transform.localScale = ScaleOne;
            _dragCard = null;
        }
    }

    private Vector2 _newAnchoredPosition;
    private IEnumerator ProcessDragUpdate()
    {
        var waitForEndOfFrame = new WaitForEndOfFrame();
        
        while (true)
        {
            if (_dragCard != null)
            {
                _dragCardParent = _dragCard.RectTransform.parent as RectTransform;
                
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _dragCardParent,
                    Input.mousePosition,
                    _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _cachedCamera,
                    out _newAnchoredPosition
                );

                _dragCard.RectTransform.anchoredPosition = _newAnchoredPosition + _dragOffSet;
            }

            yield return waitForEndOfFrame;
        }
    }

    private Vector2 _newLocal;
    private Vector2 _min;
    private Vector2 _max;

    private void Update()
    {
        if (!Input.GetMouseButtonUp(0) || _dragCard == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _emptyZone.RectTransform.parent as RectTransform,
            Input.mousePosition,
            _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _cachedCamera,
            out _newLocal
        );

        bool foundZone = false;

        for (int i = 0; i < _allZonesLength; i++)
        {
            var zone = _allZones[i];
            var zoneRect = zone.RectTransform;
            
            _min.x = zoneRect.anchoredPosition.x - zoneRect.anchorMin.x * zoneRect.sizeDelta.x - _dragOffSet.x;
            _min.y = zoneRect.anchoredPosition.y - zoneRect.anchorMin.y * zoneRect.sizeDelta.y - _dragOffSet.y;

            _max.x = zoneRect.anchoredPosition.x + zoneRect.anchorMax.x * zoneRect.sizeDelta.x - _dragOffSet.x;
            _max.y = zoneRect.anchoredPosition.y + zoneRect.anchorMax.y * zoneRect.sizeDelta.y - _dragOffSet.y;

            if (_newLocal.x < _max.x && _newLocal.x > _min.x &&
                _newLocal.y < _max.y && _newLocal.y > _min.y)
            {
                OnUp(zone);
                foundZone = true;
                break;
            }
        }

        if (!foundZone)
        {
            OnUp(_emptyZone);
        }
    }

    public void OnRemoveCardFromDistribution()
    {
        _distributedCard++;

        if (_distributedCard >= _distributionZonesLength - 1)
        {
            MakeDistribution();
        }
    }

    private void TryMakeRedistribution()
    {
        for (int i = 0; i < _distributionZonesLength; i++)
            if (_distributionZones[i].IsFree)
                return;

        _damageDealer.Parameter = 5;
        _damageDealer.Interact(_characterCard);

        _distributedCard = int.MinValue;

        for (int i = 0; i < _distributionZonesLength; i++)
            _distributionZones[i].HideCard();

        _tempCard -= _distributionZonesLength;

        ShuffleCardArray(_tempCard);

        MakeDistribution();
    }

    private void MakeDistribution()
    {
        int cardsLength = _cards.Length;
        if (_tempCard > cardsLength - _distributionZonesLength)
        {
            if (_distributedCard >= _distributionZonesLength)
            {
                Win();
            }
            return;
        }

        foreach (var item in _allZones)
            item.Distribute();

        _distributedCard = 0;

        int i = 0;

        foreach (var item in _distributionZones)
        {
            if (item.IsFree)
            {
                DOVirtual.DelayedCall(i * 0.2f, () =>
                {
                    SoundsManager.PlaySound("Cart_1");
                    item.InteractCard(GetDistributionCard());
                });
                i++;
            }
        }
    }

    private CardBase _currentCard;
    private CardBase GetDistributionCard()
    {
        _currentCard = _cards[_tempCard];
        Debug.Log("GetDistributionCard - " + _currentCard);
        _currentCard.Show();
        _currentCard.RectTransform.anchoredPosition = _cardStartPos.anchoredPosition;
        _currentCard.Open();
        _tempCard++;
        UpdateCardsLeftText();
        return _currentCard;
    }

    private void ShuffleCardArray(int _from)
    {
        for (int i = _cards.Length - 1; i > _from; i--)
        {
            int j = UnityEngine.Random.Range(_from, i + 1);
            (_cards[i], _cards[j]) = (_cards[j], _cards[i]);
        }
    }

    public void Expulsion()
    {
        _tempCard--;
        UpdateCardsLeftText();
        ShuffleCardArray(_tempCard);
    }

    public void Lifedraw(CardBase card)
    {
        InteractZoneBase zone = card.Zone;

        card.Hide();

        CardBase newCard = _lifedrawCard.SummonCard();

        newCard.Show();
        newCard.RectTransform.anchoredPosition = zone.RectTransform.anchoredPosition;

        zone.InteractCard(newCard);
    }

    public void Deflection(int damage)
    {
        int targetIndex = UnityEngine.Random.Range(0, _distributionZonesLength);

        while (_distributionZones[targetIndex].IsFree)
            targetIndex = UnityEngine.Random.Range(0, _distributionZonesLength);

        _damageDealer.Parameter = damage;
        _distributionZones[targetIndex].InteractCard(_damageDealer);
    }

    public void Mulligan()
    {
        _distributedCard = int.MinValue;

        for (int i = 0; i < _distributionZonesLength; i++)
        {
            if (_distributionZones[i].IsFree)
            {
                _tempCard--;
                _distributionZones[i].HideCard();
            }
        }
        
        UpdateCardsLeftText();
        MakeDistribution();
    }

    public void Ricochet()
    {
        int remainingHits = UnityEngine.Random.Range(1, 4);

        _damageDealer.Parameter = 3;

        for (int i = 0; i < _distributionZonesLength && remainingHits > 0; i++)
        {
            var zone = _distributionZones[i];
            if (!zone.IsFree && zone.CardType == CardBase.CardType.Enemy)
            {
                _damageDealer.Interact(zone.Card);
                remainingHits--;
            }
        }
    }

    public void Permutation(CardBase card)
    {
        int param1 = card.Parameter;
        int param2 = 0;

        int currentIndex = -1;

        for (int i = 0; i < _distributionZonesLength; i++)
        {
            if (_distributionZones[i] == card.Zone)
            {
                currentIndex = i;
                break;
            }
        }

        if (currentIndex == -1) return;

        int direction = UnityEngine.Random.Range(0, 2) == 0 ? 1 : -1;

        int targetIndex = currentIndex + direction;
        if (IsValidSwapTarget(targetIndex))
        {
            SwapCardParameters(targetIndex, currentIndex, param1);
        }
        else
        {
            targetIndex = currentIndex - direction;

            if (IsValidSwapTarget(targetIndex))
            {
                SwapCardParameters(targetIndex, currentIndex, param1);
            }
        }
    }

    private bool IsValidSwapTarget(int index)
    {
        return index > 0 &&
               index < _distributionZonesLength &&
               !_distributionZones[index].IsFree &&
               _distributionZones[index].Card.Parameter != 0;
    }

    private void SwapCardParameters(int targetIndex, int sourceIndex, int sourceParam)
    {
        int targetParam = _distributionZones[targetIndex].Card.Parameter;
        _distributionZones[targetIndex].Card.Parameter = sourceParam;
        _distributionZones[sourceIndex].Card.Parameter = targetParam;
    }

    public void Lifedrain(CardBase card)
    {
        _healDealer.Parameter = card.Parameter;
        card.Hide();
        _characterZone.InteractCard(_healDealer);
    }
}
