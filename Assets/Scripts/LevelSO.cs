using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Level_", menuName = "ScriptableObjects/LevelSO")]
public class LevelSO : ScriptableObject
{
    public int ID => _levelId;

    [SerializeField] private int _levelId;
    public virtual void Init() { }
    public virtual void OnPlayState() { }
    public virtual void OnLaunchState() { }
    public virtual void OnStopState() { }
    public virtual bool IsWon(int count) => false;
}