using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/ElapsedTimeSource", order = 1)]
public class ElapsedTimeSource : TimeSource
{
    [SerializeField] private float m_multiplier = 1f;


    public override (float minutes, float hours) GetTime(float elapsedTime)
    {
       
        float test = Time.time * m_multiplier;
        m_seconds = test % 60f;
        m_minutes = (test / 60f) % 60f;
        m_hours = (test / 3600f) % 12f;

        return (minutes: m_minutes, hours: m_hours);
    }
}
