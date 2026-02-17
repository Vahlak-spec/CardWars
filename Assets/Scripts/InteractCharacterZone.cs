using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractCharacterZone : InteractZoneBase
{
    public override InteractZoneType ZoneType => InteractZoneType.Character;

    public override bool CanInteractCard(CardBase card)
    {
        return CanCartInteract(card);
    }

    public override void InteractCard(CardBase card)
    {
        if (_tempCard == null)
        {
            _tempCard = card;
            _tempCard.SetZone(this);
        }
        else
        {
            InteractToCart(card);
        }
    }
}
