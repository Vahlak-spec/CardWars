using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class InteractZoneBase : MonoBehaviour, IPointerDownHandler
{
    public CardBase Card => _tempCard;
    public RectTransform RectTransform => _rectTransform;
    public abstract InteractZoneType ZoneType { get; }

    [SerializeField] private GameObject _canInteractMark;
    [SerializeField] private RectTransform _rectTransform;

    private Coroutine _process;

    protected CardBase _tempCard;

    protected IZoneController _zoneController;
    protected ICharacterCardController _characterController;

    Vector2 localPoint;

    private float _cartClempSpeed = 500;

    public Vector2 LocalPoint()
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _rectTransform,
            Input.mousePosition,
            null,
            out localPoint
        );
        return localPoint;
    }

    public void StopLerpingCard()
    {
        if (_process != null)
            StopCoroutine(_process);
    }
    public void StartLerpingCard()
    {
        if (_process != null)
            StopCoroutine(_process);

        _process = StartCoroutine(Procces());
    }

    private IEnumerator Procces()
    {
        while (true)
        {
            yield return new WaitForEndOfFrame();

            if (_tempCard == null) continue;

            if ((_rectTransform.anchoredPosition - _tempCard.RectTransform.anchoredPosition).magnitude < 5)
                continue;

            _tempCard.RectTransform.anchoredPosition = _tempCard.RectTransform.anchoredPosition +
                (_rectTransform.anchoredPosition - _tempCard.RectTransform.anchoredPosition).normalized * Time.deltaTime * _cartClempSpeed;
        }
    }

    public void Init(IZoneController zoneController, ICharacterCardController characterCartController)
    {
        _zoneController = zoneController;
        _characterController = characterCartController;
    }

    public void Mark(bool value)
    {
        _canInteractMark.SetActive(value);
    }
    public void RemoveCart()
    {
        _tempCard = null;
        OnRemoweCart();
    }
    public void Distribute()
    {
        OnDistribute();
    }
    protected virtual void OnRemoweCart() { }
    protected virtual void OnDistribute() { }
    public abstract bool CanInteractCard(CardBase card);
    public abstract void InteractCard(CardBase card);

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_tempCard != null && _tempCard.CanDrag())
            _zoneController.OnDown(this, _tempCard);
    }

    protected bool CanCartInteract(CardBase cartBase)
    {
        if(_tempCard == null)
            return false;

        return cartBase.CanInteract(_tempCard);
    }
    protected void InteractToCart(CardBase cartBase)
    {
        if (_tempCard == null)
            return;

        cartBase.Interact(_tempCard);
    }
    public enum InteractZoneType
    {
        None,
        Character,
        Hand,
        Backpack,
        Distribution
    }
}
