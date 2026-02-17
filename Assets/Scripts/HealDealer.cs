using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CardBase;

public class HealDealer : CardBase
{
    private int _heal;
    public override CardType TempCardType => CardType.Spesial;

    public override int Parameter { get => _heal; set { _heal = value; } }

    public override bool CanDrag()
    {
        return false;
    }

    public override bool CanInteract(CardBase cartBase)
    {
        return true;
    }

    public override void Interact(CardBase cartBase)
    {
        switch (cartBase.TempCardType)
        {
            case CardType.Character:
                cartBase.GetComponent<CardCharacter>().AddHP(_heal);
                break;
        }
    }
}
