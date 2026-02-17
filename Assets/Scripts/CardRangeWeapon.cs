using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardRangeWeapon : CardBase
{
    [SerializeField] private int[] _powers;
    [SerializeField] private TextMeshProUGUI _text;
    public override CardType TempCardType => CardType.RangeAttack;

    private int _power;

    public override int Parameter 
    { 
        get => _power;
        set 
        { 
            _power = value;
            _text.text = _power.ToString();
        } 
    }

    public override bool CanDrag()
    {
        return true;
    }
    public override bool CanInteract(CardBase cartBase)
    {
        return cartBase.TempCardType == CardType.Enemy && ZoneType == InteractZoneBase.InteractZoneType.Hand; 
    }
    public override void Interact(CardBase cartBase) 
    {
        cartBase.GetComponent<CardEnemy>().TakeRangeDamage(_power);
        SoundsManager.PlaySound("Shot");
        Hide();
    }
    protected override void OnHide(float time)
    {
        _text.DOKill();
        _text.DOFade(0, time);
    }
    protected override void OnShow()
    {
        _text.DOKill();
        _text.DOFade(1, 0);

        _power = _powers[UnityEngine.Random.Range(0, _powers.Length)];

        _text.text = _power.ToString();
    }
}
