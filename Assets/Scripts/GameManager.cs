using UnityEngine;

using WallClock.Debugs;

namespace WallClock.Core
{
    public class GameManager : MonoBehaviour
    {
        [Header("Clock Creation")]
        [SerializeField] private Clock m_ClockPrefab;
        [SerializeField] private TimeSource m_timeSource;
        [SerializeField] private int m_clockToCreateAtStart = 3;
        [SerializeField] private float m_offsetX;

        [Header("Camera-Target")]
        [SerializeField] private Unity.Cinemachine.CinemachineTargetGroup m_cinemachineTarget;

        private Vector3 m_StartPosition = Vector3.zero;
        private static int s_clockIndex = 1;
        private const string c_clockNamePrefix = "Clock ";
        private const float c_TargetGroupRadius = 10f;

        private DebugCatcher m_debugCatcher;

        private void Awake()
        {
            if (!TryGetComponent(out m_debugCatcher))
            {
                m_debugCatcher = gameObject.AddComponent<DebugCatcher>();
            }

            if (m_timeSource == null)
            {
                m_timeSource = ScriptableObject.CreateInstance<ComputerTimeSource>();
            }
        }

        private void Start()
        {
            CreateClocks();
        }

        private void CreateClocks()
        {
            for (int i = 0; i < m_clockToCreateAtStart; i++)
            {
                CreateAdditionalClock();
            }
        }

        public void CreateAdditionalClock()
        {
            Clock instance = Instantiate(m_ClockPrefab, m_StartPosition, Quaternion.identity);
            string nameToAssign = c_clockNamePrefix + s_clockIndex++;
            instance.SetName(nameToAssign);
            instance.InitTimeSource(timeSource: m_timeSource);
            m_cinemachineTarget.AddMember(instance.transform, 1f, c_TargetGroupRadius);
            m_StartPosition.x += m_offsetX;
            m_debugCatcher.RegisterClock(instance.OnMinutePassHour);
        }
    }

}
