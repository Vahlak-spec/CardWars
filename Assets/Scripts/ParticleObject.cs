using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ParticleObject : PoolObject
{
    [SerializeField] private ParticleSystem _particleSystem;
    [SerializeField] private float _lifeTime;

    public override void Summon()
    {
        base.Summon();
        _particleSystem.Play();

        DOVirtual.DelayedCall(_lifeTime, Hide);
    }
    public override void Hide()
    {
        base.Hide();
        _particleSystem.Stop();
    }
}
