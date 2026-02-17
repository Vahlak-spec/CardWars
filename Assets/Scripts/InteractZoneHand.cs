using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractZoneHand : InteractZoneBase
{
    [SerializeField] private Image _blockImage;

    private bool _isBlocked;

    public override InteractZoneType ZoneType => InteractZoneType.Hand;

    public override bool CanInteractCard(CardBase card)
    {
        if (_isBlocked) return false;
        if (card.ZoneType == InteractZoneType.Character) return false;

        if (_tempCard == null)
        {
            return
                card.TempCardType != CardBase.CardType.Character && card.TempCardType != CardBase.CardType.Enemy;
        }

        return CanCartInteract(card);
    }

    public override void InteractCard(CardBase card)
    {
        if (_tempCard == null)
            switch (card.TempCardType)
            {
                case CardBase.CardType.Heal:
                    _blockImage.gameObject.SetActive(true);
                    _isBlocked = true;
                    _characterController.InteractToCharacterCard(card);
                    break;
                case CardBase.CardType.Gold:
                    SoundsManager.PlaySound("Money");
                    card.GetComponent<CardGold>().PlayParticle();
                    _zoneController.AddMoney(card.Parameter);
                    _blockImage.gameObject.SetActive(true);
                    _isBlocked = true;
                    card.Hide();
                    break;
                default: 
                    _tempCard = card;
                    card.SetZone(this);
                    break;
            }
    }

    protected override void OnDistribute()
    {
        _blockImage.gameObject.SetActive(false);
        _isBlocked = false;
    }
}
