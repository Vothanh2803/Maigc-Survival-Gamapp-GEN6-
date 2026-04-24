[System.Serializable]
public struct StatModifier
{
    public StatType statType;
    public float value;
    public bool isMultiplier; // true = nhân, false = cộng
}
