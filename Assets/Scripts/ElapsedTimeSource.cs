using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/ElapsedTimeSource", order = 1)]
public class ElapsedTimeSource : TimeSource
{
    [SerializeField] private float m_multiplier = 1f;


    public override (float minutes, float hours) GetTime()
    {
       
        float ElapsedTimeSource = Time.time * m_multiplier;
        float seconds = ElapsedTimeSource % 60f;
        float minutes = (ElapsedTimeSource / 60f) % 60f;
        float hours = (ElapsedTimeSource / 3600f) % 12f;

        return (minutes: minutes, hours: hours);
    }
}
