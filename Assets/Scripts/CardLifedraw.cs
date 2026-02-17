using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardLifedraw : CardBase
{
    public override CardType TempCardType => CardType.Spesial;

    public override int Parameter { get => 0; set { } }

    public override bool CanDrag()
    {
        return true;
    }

    public override bool CanInteract(CardBase cartBase)
    {
        return 
            cartBase.ZoneType == InteractZoneBase.InteractZoneType.Distribution && 
            ZoneType == InteractZoneBase.InteractZoneType.Hand && 
            (cartBase.TempCardType == CardType.Gold || cartBase.TempCardType == CardType.RangeAttack || cartBase.TempCardType == CardType.MellAttack);
    }

    public override void Interact(CardBase cartBase)
    {
        Hide();
        _cardController.Lifedraw(cartBase);
    }
}
