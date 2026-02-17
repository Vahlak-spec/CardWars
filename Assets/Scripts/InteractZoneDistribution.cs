using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractZoneDistribution : InteractZoneBase
{
    public bool IsFree => _tempCard == null;

    public override InteractZoneType ZoneType => InteractZoneType.Distribution;
    public CardBase.CardType CardType => _tempCard.TempCardType;

    public void HideCard()
    {
        if (_tempCard == null) return;

        _tempCard.Hide();
    }

    public override bool CanInteractCard(CardBase card)
    {
        if (_tempCard == null)
        {
            return false;
        }

        return CanCartInteract(card);
    }

    public override void InteractCard(CardBase card)
    {
        Debug.Log("Interact Distibution");

        if (_tempCard == null)
        {
            _tempCard = card;
            _tempCard.SetZone(this);

            return;
        }

        InteractToCart(card);
    }
    protected override void OnRemoweCart()
    {
        _zoneController.OnRemoveCardFromDistribution();
    }
}
