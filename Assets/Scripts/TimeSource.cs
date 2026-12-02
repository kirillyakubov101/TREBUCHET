using UnityEngine;


public abstract class TimeSource : ScriptableObject
{
    protected float m_seconds;
    protected float m_minutes;
    protected float m_hours;

    public float Minutes { get => m_minutes; }
    public float Hours { get => m_hours; }


    public abstract void InitValues();
    public abstract (float minutes,float hours) GetTime(float elapsedTime);
   
}
