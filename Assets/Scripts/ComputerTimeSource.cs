using UnityEngine;
using System;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/ComputerTimeSource", order = 1)]
public class ComputerTimeSource : TimeSource
{
    public override void InitValues()
    {
        m_minutes = DateTime.Now.Minute;
        m_hours = DateTime.Now.Hour;
        m_seconds = DateTime.Now.Second;
    }

    public override (float minutes, float hours) GetTime(float elapsedTime)
    {
        if (m_seconds >= 60)
        {
            m_seconds = 0f;
        }
        if (m_minutes >= 60)
        {
            m_minutes = 0f;
        }
        if (m_hours >= 12)
        {
            m_hours = 0f;
        }
        m_seconds = elapsedTime % 60f;
        m_minutes = (elapsedTime / 60f) % 60f;
        m_hours = (elapsedTime / 3600f) % 12f;

        return (minutes: m_minutes, hours: m_hours);
    }
}
