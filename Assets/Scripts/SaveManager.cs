using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveManager
{
    public static void SaveBool(SaveKey key, bool value)
    {
        if (value)
            PlayerPrefs.SetInt(key.ToString(), 1);
        else
            PlayerPrefs.SetFloat(key.ToString(), 0);

        PlayerPrefs.Save();
    }

    public static bool GetBool(SaveKey key)
    {
        if (PlayerPrefs.HasKey(key.ToString()))
        {
            if (PlayerPrefs.GetInt(key.ToString()) == 1)
                return true;
            else
                return false;
        }
        int defV = Array.Find(intSaveDatas, d => d.key == key).defaultValue;
        PlayerPrefs.SetInt(key.ToString(), defV);

        if (defV == 1)
            return true;
        else
            return false;

    }
    public static void SaveInt(SaveKey key, int value)
    {
        PlayerPrefs.SetInt(key.ToString(), value);
        PlayerPrefs.Save();
    }
    public static void SaveFloat(SaveKey key, float value)
    {
        PlayerPrefs.SetFloat(key.ToString(), value);
        PlayerPrefs.Save();
    }
    public static int GetInt(SaveKey key)
    {
        if (PlayerPrefs.HasKey(key.ToString()))
        {
            return PlayerPrefs.GetInt(key.ToString());
        }
        int defV = Array.Find(intSaveDatas, d => d.key == key).defaultValue;
        PlayerPrefs.SetInt(key.ToString(), defV);
        return defV;
    }

    public static float GetFloat(SaveKey key)
    {
        if (PlayerPrefs.HasKey(key.ToString()))
        {
            return PlayerPrefs.GetFloat(key.ToString());
        }
        float defV = Array.Find(floatSaveDatas, d => d.key == key).defaultValue;
        PlayerPrefs.SetFloat(key.ToString(), defV);
        return defV;
    }

    private static SaveData[] intSaveDatas =
    {
        new SaveData(SaveKey.Balanse, 0),
        new SaveData(SaveKey.TempBalanse,0),

        new SaveData(SaveKey.OpenedLevel, 1),
        new SaveData(SaveKey.TempLevel, 0),

        new SaveData(SaveKey.SC1,0),
        new SaveData(SaveKey.SC2,0),
        new SaveData(SaveKey.SC3,0),
        new SaveData(SaveKey.SC4,0),
        new SaveData(SaveKey.SC5,0),
        new SaveData(SaveKey.SC6,0),
        new SaveData(SaveKey.SC7,0),
        new SaveData(SaveKey.SC8,0),

        new SaveData(SaveKey.TempOpeningCart,0)
    };

    private static SaveData[] floatSaveDatas =
{
        new SaveData(SaveKey.MusicValue, 1),
        new SaveData(SaveKey.SoundFalue, 1),
    };

    public class SaveData
    {
        public SaveData(SaveKey key, int defValue)
        {
            this.key = key;
            this.defaultValue = defValue;
        }

        public SaveKey key;
        public int defaultValue;
    }

    public enum SaveKey
    {
        OpenedLevel,
        TempLevel,

        SoundFalue,
        MusicValue,

        TempBalanse,
        Balanse,

        SC1,
        SC2,
        SC3,
        SC4,
        SC5,
        SC6,
        SC7,
        SC8,

        TempOpeningCart,
        None
    }
}
