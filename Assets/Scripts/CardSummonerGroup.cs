using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSummonerGroup : CardSummonerBase
{
    [SerializeField] private SummonData[] _datas;

    public override void Continue() { }

    public override void Init()
    {
        foreach (var item in _datas)
            item.Init();
    }

    public override void Launch()
    {
        foreach (var item in _datas)
            item.Launch();
    }

    public override void Stop()
    {
        foreach (var item in _datas)
            item.Stop();
    }

    public override CardBase SummonCard()
    {
        float rv = UnityEngine.Random.Range(0, 100);
        float tv = 0;

        foreach (var data in _datas)
        {
            tv += data.Chanse;

            if(tv > rv)
            {
                return data.SummonCard();
            }
        }

        return null;
    }

    [System.Serializable]
    private class SummonData
    {
        public float Chanse => _chanse;
        public CardBase SummonCard() => _cardSummoner.SummonCard();

        [SerializeField] private float _chanse;
        [SerializeField] private CardSummonerBase _cardSummoner;

        public void Init() => _cardSummoner.Init();
        public void Launch() => _cardSummoner.Launch();
        public void Stop() => _cardSummoner.Stop();
    }
}
