using System;
using UnityEngine;

public class WalletService
{
    private readonly SaveService _saveService;

    public int Coins => _saveService.Data.Coins;

    public event Action<int> CoinsChanged;

    public WalletService(SaveService saveService)
    {
        _saveService = saveService;
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _saveService.Data.Coins += amount;
        _saveService.Save();
        CoinsChanged?.Invoke(_saveService.Data.Coins);
    }

    public bool TrySpendCoins(int amount)
    {
        if (amount < 0 || _saveService.Data.Coins < amount)
        {
            return false;
        }

        _saveService.Data.Coins -= amount;
        _saveService.Save();
        CoinsChanged?.Invoke(_saveService.Data.Coins);
        return true;
    }
}
