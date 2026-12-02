using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/StaticTimeSource", order = 1)]
public class StaticTimeSource : TimeSource
{
   [Range(0, 59)] [SerializeField] private float m_overrideMinutes;
   [Range(0, 12)] [SerializeField] private float m_overrideHours;

    public override void InitValues()
    {
        m_minutes = 0;
        m_hours = 0;
    }

    public override (float minutes, float hours) GetTime(float elapsedTime)
    {
        m_minutes = m_overrideMinutes;
        m_hours = m_overrideHours;
        return (m_minutes, m_hours);
    }
}
