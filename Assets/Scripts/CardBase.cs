using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static InteractZoneBase;

public abstract class CardBase : MonoBehaviour
{
    [SerializeField] private Image[] _fadeImages;
    [SerializeField] private RectTransform _rect;
    [SerializeField] protected Animator _animator;
    public RectTransform RectTransform => _rect;
    public InteractZoneType ZoneType => _zone.ZoneType;
    public InteractZoneBase Zone => _zone;

    protected ICardController _cardController;
    protected ICharacterCardController _characterController;

    private InteractZoneBase _zone;

    private Tween _waitTween;

    public void Init(ICardController controller, ICharacterCardController charController)
    {
        _cardController = controller;
        _characterController = charController;
    }
    public abstract int Parameter { get; set; }
    public abstract CardType TempCardType { get; }
    public abstract bool CanDrag();
    public abstract bool CanInteract(CardBase cartBase);
    public abstract void Interact(CardBase cartBase);
    protected virtual void OnHide(float time) { }
    protected virtual void OnShow() { }

    public void Open()
    {
        _animator.SetBool("IsBack", true);

        _waitTween = DOVirtual.DelayedCall(0.5f, () => 
        {
            _animator.SetTrigger("Open");
            _animator.SetBool("IsBack", false);
        });
    }

    public void Show()
    {
        gameObject.SetActive(true);
        OnShow();

        if (_waitTween != null)
            _waitTween.Kill();

        foreach (var item in _fadeImages)
        {
            item.DOKill();
            item.DOFade(1, 0);
        }
    }
    public void Hide(float time = 0.5f)
    {
        OnHide(time);

        foreach (var item in _fadeImages)
        {
            item.DOKill();
            item.DOFade(0, time);
        }

        if (_zone != null)
        {
            _zone.RemoveCart();
            _zone = null;
        }

        if (_waitTween != null)
            _waitTween.Kill();
    }
    public void SetZone(InteractZoneBase interactZone)
    {
        if (_zone != null)
            _zone.RemoveCart();

        _zone = interactZone;
    }

    public enum CardType
    {
        Spesial,
        Character,
        MellAttack,
        RangeAttack,
        Heal,
        Enemy,
        Gold,
        DamageDealer
    }
}
