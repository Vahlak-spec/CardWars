using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SpecialCardOpenManager 
{
    private static SaveManager.SaveKey tempOpenCart = SaveManager.SaveKey.TempOpeningCart;
    public static SaveManager.SaveKey GetNextKey()
    {
        int ti = SaveManager.GetInt(tempOpenCart);

        if (ti >= specialCartDatas.Length) return SaveManager.SaveKey.None;

        return specialCartDatas[ti].Key;
    }
    public static int GetPriceOfNextCart()
    {
        int ti = SaveManager.GetInt(tempOpenCart);

        if (ti >= specialCartDatas.Length) return 100000;

        return specialCartDatas[ti].Price;
    }
    public static bool TryOpenNextcart()
    {
        int ti = SaveManager.GetInt(tempOpenCart);
        int balanse = SaveManager.GetInt(SaveManager.SaveKey.Balanse);

        if (ti >= specialCartDatas.Length) return false;
        if (balanse < specialCartDatas[ti].Price) return false;

        specialCartDatas[ti].Open();
        balanse -= specialCartDatas[ti].Price;
        ti++;

        SaveManager.SaveInt(tempOpenCart, ti);
        SaveManager.SaveInt(SaveManager.SaveKey.Balanse, balanse);

        return true;
    }

    private static SpecialCartData[] specialCartDatas =
    {
        new SpecialCartData(SaveManager.SaveKey.SC1,100),
        new SpecialCartData(SaveManager.SaveKey.SC2,200),
        new SpecialCartData(SaveManager.SaveKey.SC3,300),
        new SpecialCartData(SaveManager.SaveKey.SC4,400),
        new SpecialCartData(SaveManager.SaveKey.SC5,500),
        new SpecialCartData(SaveManager.SaveKey.SC6,700),
        new SpecialCartData(SaveManager.SaveKey.SC7,800),
        new SpecialCartData(SaveManager.SaveKey.SC8,1000)
    };

    private class SpecialCartData
    {
        public int Price => _price;
        public SaveManager.SaveKey Key => _key;
        public SpecialCartData(SaveManager.SaveKey key, int price)
        {
            _key = key;
            _price = price;
        }
        public void Open()
        {
            SaveManager.SaveBool(_key, true);
        }
        private SaveManager.SaveKey _key;
        private int _price;
    }
}
