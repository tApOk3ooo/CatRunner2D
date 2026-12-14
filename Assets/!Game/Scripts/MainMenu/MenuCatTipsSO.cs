using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MenuCatTips", menuName = "CatRunner2D/Menu Cat Tips")]
public class MenuCatTipsSO : ScriptableObject
{
    [SerializeField] private List<string> _tips = new()
    {
        "Мурр... Води предметом быстрее, чтобы помочь котику!",
        "Рыбка - голодным, расчёска - лохматым, мыло - грязным.",
        "Две ошибки - и смена окончена. Не тяни с таймером!",
        "Загляни в магазин за новыми котиками и фонами!"
    };

    public string GetNextTip(ref int currentIndex)
    {
        string tip = _tips[currentIndex];
        currentIndex = (currentIndex + 1) % _tips.Count;
        return tip;
    }
}
