using UnityEngine;

public static class PlayerStats
{
    public static int Coins
    {
        get => PlayerPrefs.GetInt("Coins", 0);
        set => PlayerPrefs.SetInt("Coins", value);
    }

    public static int ClickPower
    {
        get => PlayerPrefs.GetInt("ClickPower", 10); // Початкова сила кліку — 10 HP за удар
        set => PlayerPrefs.SetInt("ClickPower", value);
    }
}