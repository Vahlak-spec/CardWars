using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardMeleeWeapon : CardBase
{
    [SerializeField] private int[] _maxPower;
    [SerializeField] private TextMeshProUGUI _powerText;

    private int _tempPower;

    public override CardType TempCardType => CardType.MellAttack;

    public override int Parameter 
    { 
        get => _tempPower; 
        set 
        { 
            _tempPower = value;
            _powerText.text = _tempPower.ToString();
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
        int damage = cartBase.GetComponent<CardEnemy>().Parameter;

        if (damage > _tempPower)
        {
            damage = _tempPower;
        }

        SoundsManager.PlaySound("Kick");
        cartBase.GetComponent<CardEnemy>().TakeMeleeDamage(damage);

        _tempPower -= damage;
        _powerText.text = _tempPower.ToString();

        if (_tempPower <= 0)
            Hide();
    }

    protected override void OnHide(float time)
    {
        _powerText.DOKill();
        _powerText.DOFade(0, time);
    }

    protected override void OnShow()
    {
        _powerText.DOKill();
        _powerText.DOFade(1, 0);

        _tempPower = _maxPower[UnityEngine.Random.Range(0,_maxPower.Length)];
        _powerText.text = _tempPower.ToString();
    }
}
