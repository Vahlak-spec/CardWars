using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardCharacter : CardBase
{
    [SerializeField] private int _maxHP;
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private ParticleSystem _healVFX;
    [SerializeField] private ParticleSystem _damageVFX;

    public override CardType TempCardType => CardType.Character;

    public override int Parameter { get => 0; set { } }

    private int _tempHP;

    private bool _isResurrect;
    private bool _isDeflection;

    public void Resurrect()
    {
        _isResurrect = true;
    }

    public void Deflection()
    {
        _isDeflection = true;
    }

    public void AddHP(int value)
    {
        _healVFX.Play();

        _tempHP += value;

        if(_tempHP > _maxHP)
            _tempHP = _maxHP;

        _hpText.text = _tempHP.ToString() + "/" + _maxHP.ToString();
    }

    public void TakeDamage(int damage)
    {
        if (_isDeflection)
        {
            _cardController.Deflection(damage);
            _isDeflection = false;
            return;
        }

        _damageVFX.Play();
        SoundsManager.PlaySound("Kick");
        _tempHP -= damage;
        _hpText.text = _tempHP.ToString() + "/" + _maxHP.ToString();

        if (_tempHP <= 0)
        {
            if (_isResurrect)
            {
                _tempHP = 1;
                _isResurrect = false;
            }
            else
            {
                _cardController.Lose();
            }
        }
    }

    public override bool CanDrag()
    {
        return true;
    }

    public override bool CanInteract(CardBase cartBase)
    {
        return cartBase.TempCardType == CardType.Enemy;
    }

    public override void Interact(CardBase cartBase)
    {
        if (cartBase.TempCardType != CardType.Enemy) return;

        int damage = cartBase.GetComponent<CardEnemy>().Parameter;

        _tempHP -= damage;

        SoundsManager.PlaySound("Kick");
        cartBase.GetComponent<CardEnemy>().TakeRangeDamage(damage);

        _hpText.text = _tempHP.ToString() + "/" + _maxHP.ToString();


        if (_tempHP <= 0)
            _cardController.Lose();
    }

    protected override void OnHide(float time)
    {
        _hpText.DOKill();
        _hpText.DOFade(0, time);
    }

    protected override void OnShow()
    {
        _hpText.DOKill();
        _hpText.DOFade(1, 0);

        _tempHP = _maxHP;
        _hpText.text = _tempHP.ToString() + "/" + _maxHP.ToString();
    }
}
