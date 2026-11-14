using UnityEngine;

public static class GameSetting
{
    public static ReturnMethod _selectedMethod;
}

public enum ReturnMethod
{
    Human,
    Rocket,
    Dog
}