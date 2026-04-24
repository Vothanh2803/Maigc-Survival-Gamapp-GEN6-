using UnityEngine;

public static class ExpCaculator
{
    public static int GetExpForNextLevel(int level)
    {
        if (level < 1) return 0;

        if (level <= 5)
        {
            return 12 + level * 5;
        }

        if (level <= 15)
        {
            return 20 + level * 8;
        }

        if (level <= 30)
        {
            return 140 + (level - 15) * 30;
        }

        if (level <= 50)
        {
            return 590 + (level - 30) * 65;
        }

        if (level <= 75)
        {
            int d = level - 50;
            return 1890 + d * d * 12;
        }

        if (level <= 100)
        {
            int d = level - 75;
            return 9390 + d * d * 20;
        }

        return int.MaxValue;
    }
}