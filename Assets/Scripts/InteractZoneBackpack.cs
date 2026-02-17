using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractZoneBackpack : InteractZoneBase
{
    [SerializeField] private Image _blockImage;

    private bool _isBlocked;
    public override InteractZoneType ZoneType => InteractZoneType.Backpack;

    public override bool CanInteractCard(CardBase card)
    {
        if (_isBlocked) return false;

        if (_tempCard == null)
        {
            return
                card.TempCardType != CardBase.CardType.Character && card.TempCardType != CardBase.CardType.Enemy;
        }

        return false;
    }

    public override void InteractCard(CardBase card)
    {
        if(card.TempCardType == CardBase.CardType.Gold)
        {
            SoundsManager.PlaySound("Money");
            card.GetComponent<CardGold>().PlayParticle();
            _zoneController.AddMoney(card.Parameter);
            card.Hide();

            _blockImage.gameObject.SetActive(true);
            _isBlocked = true;

            return;
        }

        _tempCard = card; 
        card.SetZone(this);
    }

    protected override void OnDistribute()
    {
        _blockImage.gameObject.SetActive(false);
        _isBlocked = false;
    }
}
