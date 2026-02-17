using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEngine.GridBrushBase;

public class SpecialCardSummoner : CardSummonerBase
{
    [SerializeField] private CardSummonerBase _defaultCartSummon;
    [SerializeField] private SummonData[] _datas;

    private bool _someOpened;

    public override void Continue() { }

    public override void Init()
    {
        foreach(var item in  _datas)
            item.Init();
    }

    public override void Launch() 
    {
        foreach (var item in _datas)
            item.OnLaunch();

        foreach (var item in _datas)
        {
            if (item.Opened)
            {
                _someOpened = true;
                break;
            }
        }
    }

    public override void Stop() { }

    public override CardBase SummonCard()
    {
        if (_someOpened)
        {
            int _td = UnityEngine.Random.Range(0,_datas.Length);

            while (!_datas[_td].Opened)
            {
                _td = UnityEngine.Random.Range(0, _datas.Length);
            }

            return _datas[_td].SummonCard();
        }
        return _defaultCartSummon.SummonCard();
    }
    [System.Serializable]
    private class SummonData
    {
        public bool Opened => _opened;

        [SerializeField] private SaveManager.SaveKey _key;
        [SerializeField] private CardPool _pool;

        private bool _opened;

        public CardBase SummonCard()
        {
            return _pool.Summon();
        }
        public void Init()
        {
            _pool.Init(); 
        }
        public void OnLaunch()
        {
            _pool.Launch();
            _opened = SaveManager.GetBool(_key);
        }
    }
}
