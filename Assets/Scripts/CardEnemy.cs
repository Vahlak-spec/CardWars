using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardEnemy : CardBase
{
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private ParticleSystem _hitVFX;
    [SerializeField] private int[] _hps;
    public override CardType TempCardType => CardType.Enemy;

    private Tween _waitTween;

    public override int Parameter
    {
        get => _tempHP;
        set
        {
            _tempHP = value;
            _hpText.text = _tempHP.ToString();
        }
    }

    private int _tempHP;

    public void TakeMeleeDamage(int damage)
    {
        _hitVFX.Play();

        _tempHP -= damage;

        _hpText.text = _tempHP.ToString();

        if (_tempHP <= 0)
        {
            SoundsManager.PlaySound("Ahh");
            Hide();
        }
        else
        {
            _waitTween = DOVirtual.DelayedCall(1, () =>
            {
                _animator.SetTrigger("Attack");
                _characterController.InteractToCharacterCard(this);
            });
        }
    }

    public void TakeRangeDamage(int damage)
    {
        _hitVFX.Play();

        _tempHP -= damage;

        _hpText.text = _tempHP.ToString();

        if (_tempHP <= 0)
        {
            SoundsManager.PlaySound("Ahh");
            Hide();
        }
    }

    public override bool CanDrag()
    {
        return false;
    }

    public override bool CanInteract(CardBase cartBase)
    {
        return cartBase.TempCardType == CardType.Character;
    }

    public override void Interact(CardBase cartBase)
    {
        cartBase.GetComponent<CardCharacter>().TakeDamage(_tempHP);

       _tempHP = 0;

        _hpText.text = _tempHP.ToString();

        if (_tempHP <= 0)
        {
            SoundsManager.PlaySound("Ahh");
            Hide();
        }
    }

    protected override void OnHide(float time)
    {
        if (_waitTween != null)
            _waitTween.Kill();

        _hpText.DOKill();
        _hpText.DOFade(0, time);
    }

    protected override void OnShow()
    {
        _hpText.DOKill();
        _hpText.DOFade(1, 0);

        _tempHP = _hps[Random.Range(0,_hps.Length)];

        _hpText.text = _tempHP.ToString();
    }
}
