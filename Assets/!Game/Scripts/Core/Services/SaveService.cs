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

        Data.UnlockedCatIds ??= new();
        Data.UnlockedBackgroundIds ??= new();

        if (!Data.UnlockedCatIds.Contains("cat_default"))
        {
            Data.UnlockedCatIds.Add("cat_default");
        }

        if (!Data.UnlockedBackgroundIds.Contains("bg_default"))
        {
            Data.UnlockedBackgroundIds.Add("bg_default");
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
