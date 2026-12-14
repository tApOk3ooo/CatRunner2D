using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int Coins;
    public int HighScore;
    public bool IsTutorialCompleted;
    public string SelectedCatId = "cat_default";
    public string SelectedBackgroundId = "bg_default";
    public List<string> UnlockedCatIds = new() { "cat_default" };
    public List<string> UnlockedBackgroundIds = new() { "bg_default" };
}
