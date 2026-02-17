using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CardBase;

public class CardLifedrain : CardBase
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
            cartBase.TempCardType != CardType.Spesial;
    }

    public override void Interact(CardBase cartBase)
    {
        _cardController.Lifedrain(cartBase);
        Hide();
    }
}
