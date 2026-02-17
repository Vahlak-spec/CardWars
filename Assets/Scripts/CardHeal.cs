using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardHeal : CardBase
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private int[] _hps;

    private int _hp;
    public override CardType TempCardType => CardType.Heal;

    public override int Parameter
    {
        get => _hp;
        set
        {
            _hp = value;
            _text.text = _hp.ToString();
        }
    }

    public override bool CanDrag()
    {
        return true;
    }

    public override bool CanInteract(CardBase cartBase)
    {
        return false;
    }

    public override void Interact(CardBase cartBase)
    {
        cartBase.GetComponent<CardCharacter>().AddHP(_hp);
        SoundsManager.PlaySound("Food");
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

        _hp = _hps[UnityEngine.Random.Range(0, _hps.Length)];

        _text.text = _hp.ToString();
    }
}
