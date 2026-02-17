using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardDeflection : CardBase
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
        cartBase.GetComponent<CardCharacter>().Deflection();
        Hide();
    }
}
