using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IZoneController
{
    public void OnRemoveCardFromDistribution();
    public void AddMoney(int value);
    public void OnDown(InteractZoneBase interactZone, CardBase cartBase);
    public void OnUp(InteractZoneBase zoneBase);
}
