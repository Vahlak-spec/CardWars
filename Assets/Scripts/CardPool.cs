using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardPool : StateObject
{
    [SerializeField] private int _lenth;
    [SerializeField] private CardBase _prefab;
    [SerializeField] private Transform _parent;

    private CardBase[] _pool;

    private int _tempIndex;

    public override void Continue()
    {

    }

    public override void Init()
    {
        _pool = new CardBase[_lenth];

        for (int i = 0; i < _pool.Length; i++)
        {
            _pool[i] = Instantiate(_prefab);
            _pool[i].GetComponent<Transform>().parent = _parent;
            _pool[i].transform.localScale = Vector3.one;
            _pool[i].Hide();
        }
    }

    public override void Launch()
    {
        foreach (var item in _pool)
            item.Hide(0);
    }

    public override void Stop()
    {

    }

    public CardBase Summon()
    {
        CardBase res = _pool[_tempIndex];

        _tempIndex++;

        if (_tempIndex >= _pool.Length)
            _tempIndex = 0;

        return res;
    }
}
