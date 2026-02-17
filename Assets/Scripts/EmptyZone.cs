using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmptyZone : InteractZoneBase
{
    public override InteractZoneType ZoneType => InteractZoneType.None;
    public override bool CanInteractCard(CardBase card)
    {
        return false;
    }
    public override void InteractCard(CardBase card) { }
}
