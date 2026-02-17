using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "infinityLevel_", menuName = "ScriptableObjects/InfinityLevelSO")]
public class InfinityLevelSO : LevelSO
{
    public override bool IsWon(int count) => false;
}
