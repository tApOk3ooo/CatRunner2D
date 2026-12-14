using System;
using System.Xml.Serialization;
using UnityEngine;

public class SaveService
{
    private const string SaveKey = "SaveData_v1";

    public SaveData Data { get; private set; }

    public SaveService()
    {
        Load();
    }

    public void Load()
    {
        if (PlayerPrefs.HasKey(SaveKey))
        {
            string json = PlayerPrefs.GetString(SaveKey);
            Data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
        }
        else
        {
            Data = new SaveData();
        }
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(Data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        Load();
    }
}
