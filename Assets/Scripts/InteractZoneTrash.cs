using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractZoneTrash : InteractZoneBase
{
    public override InteractZoneType ZoneType => InteractZoneType.Hand;

    public override bool CanInteractCard(CardBase card)
    {
        if(card.TempCardType == CardBase.CardType.Character) return false;

        return true;
    }

    public override void InteractCard(CardBase card)
    {
        card.Hide();
    }
}
