using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/StaticTimeSource", order = 1)]
public class StaticTimeSource : TimeSource
{
   [Range(0, 59)] [SerializeField] private float m_overrideMinutes;
   [Range(0, 12)] [SerializeField] private float m_overrideHours;


    public override (float minutes, float hours) GetTime()
    {
        float minutes = m_overrideMinutes;
        float hours = m_overrideHours;
        return (minutes, hours);
    }
}
