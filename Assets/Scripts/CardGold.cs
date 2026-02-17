using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardGold : CardBase
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private int[] _golds;
    [SerializeField] private ParticleSystem _upVFX;
    public override CardType TempCardType => CardType.Gold;

    public void PlayParticle() => _upVFX.Play();

    private int _gold;

    public override int Parameter
    {
        get => _gold;
        set
        {
            _gold = value;
            _text.text = _gold.ToString();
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

    }
    protected override void OnShow()
    {
        _text.DOKill();
        _text.DOFade(1, 0);

        _gold = _golds[UnityEngine.Random.Range(0, _golds.Length)];

        _text.text = _gold.ToString();
    }
}
