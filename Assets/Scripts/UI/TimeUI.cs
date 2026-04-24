using UnityEngine;
using TMPro;

public class TimeUI : MonoBehaviour
{
    [SerializeField] float time;
    [SerializeField] TMP_Text timeText;
    private int minute;
    private int second;

    private string minuteText;
    private string secondText;

    void Update()
    {
        time = TimeManager.Instance.DisplayTime;

        minute = (int)time / 60;
        second = (int)time % 60;

        minuteText = (minute < 10) ? "0" + minute : "" + minute;
        secondText = (second < 10) ? "0" + second : "" + second;

        timeText.text = minuteText + " : " + secondText;
    }
}