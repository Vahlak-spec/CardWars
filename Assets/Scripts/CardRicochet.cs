using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CardBase;

public class CardRicochet : CardBase
{
    public override CardType TempCardType => CardType.Spesial;

    public override int Parameter { get => 0; set { } }

    public override bool CanDrag()
    {
        return true;
    }

    public override bool CanInteract(CardBase cartBase)
    {
        return cartBase.TempCardType == CardType.Character && ZoneType == InteractZoneBase.InteractZoneType.Hand;
    }

    public override void Interact(CardBase cartBase)
    {
        _cardController.Ricochet();
        Hide();
    }
}
