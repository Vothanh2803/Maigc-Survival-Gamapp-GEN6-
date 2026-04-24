using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] public struct MinuteSecondTime
{
    public int minute;
    public float second;

    public float ToSeconds()
    {
        return minute * 60f + second;
    }
}
