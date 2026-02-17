using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefaultCardSummoner : CardSummonerBase
{
    [SerializeField] private SummonerData[] _datas;

    public override void Continue() { }

    public override void Init()
    {
        foreach (var data in _datas)
            data.Init();
    }

    public override void Launch()
    {
        foreach (var data in _datas)
            data.Launch();
    }

    public override void Stop()
    {

    }

    public override CardBase SummonCard()
    {
        float rv = UnityEngine.Random.Range(0, 100);
        float tv = 0;

        foreach (var data in _datas)
        {
            tv += data.Chanse;

            if (tv > rv)
            {
                return data.SummonCard();
            }
        }

        return null;
    }

    [System.Serializable]
    private class SummonerData
    {
        public float Chanse => _chanse;
        public CardBase SummonCard() => _pool.Summon().GetComponent<CardBase>();

        [SerializeField] private float _chanse;
        [SerializeField] private CardPool _pool;

        public void Init()=> _pool.Init();
        public void Launch()=> _pool.Launch();
        public void Stop()=> _pool.Stop();
    }
}
