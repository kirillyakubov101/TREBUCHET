using UnityEngine;
using System;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/ComputerTimeSource", order = 1)]
public class ComputerTimeSource : TimeSource
{
    public override (float minutes, float hours) GetTime(float elapsedTime)
    {
        DateTime now = DateTime.Now;

        float seconds = now.Second + (now.Millisecond / 1000f);
        float minutes = now.Minute + (seconds / 60f);
        float hours = (now.Hour % 12) + (minutes / 60f);

        return (minutes, hours);
    }
}
        