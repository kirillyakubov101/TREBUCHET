using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/ElapsedTimeSource", order = 1)]
public class ElapsedTimeSource : TimeSource
{
    [SerializeField] private float m_multiplier = 1f;
    public override void InitValues()
    {
        m_seconds = 0f;
        m_minutes = 0f;
        m_hours   = 0f;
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
        float test = Time.time * m_multiplier;
        m_seconds = test % 60f;
        m_minutes = (test / 60f) % 60f;
        m_hours = (test / 3600f) % 12f;

        return (minutes: m_minutes, hours: m_hours);
    }
}
