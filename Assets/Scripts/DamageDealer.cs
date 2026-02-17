using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageDealer : CardBase
{
    private int _damage;
    public override CardType TempCardType => CardType.Spesial;

    public override int Parameter { get => _damage; set { _damage = value; } }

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
         switch(cartBase.TempCardType) 
        {
            case CardType.Character:
                cartBase.GetComponent<CardCharacter>().TakeDamage(_damage);
                break;
            case CardType.Enemy:
                cartBase.GetComponent<CardEnemy>().TakeRangeDamage(_damage);
                break;
        }
    }
}
