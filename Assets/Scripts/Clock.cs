using System;
using UnityEngine;
using UnityEngine.Events;

namespace WallClock.Core
{
    public class Clock : MonoBehaviour
    {
        [Header("Hands")]
        [SerializeField] private GameObject m_MinutesHand;
        [SerializeField] private GameObject m_HoursHand;

        [Header("Hands Models Sets")]
        [SerializeField] private Transform[] m_minutesModels;
        [SerializeField] private Transform[] m_hoursModels;

        [Header("Acceptance")]
        [SerializeField] private float m_handsDifferenceThreshold = 1f;


        public UnityEvent<string> OnMinutePassHour = new UnityEvent<string>();

        private string m_clockName = "";
        //the way to get the time source
        private TimeSource m_currentTimeSource = null;

        //every 6 degrees in unity = 1 minute (same as seconds)
        private const int c_degreesPerMinute = 6;

        //every 30 degrees in unity = 1 hour
        private const int c_degreesPerHour = 30;

        private float m_minutes;
        private float m_hours;
        private bool m_clockReady = false;
        private bool m_isOverlappingHands = false;

        private void Update()
        {
            // update minutes
            if (!m_clockReady) { return; }
            (m_minutes, m_hours) = m_currentTimeSource.GetTime();
            m_MinutesHand.transform.localRotation = Quaternion.Euler(0f, m_minutes * c_degreesPerMinute, 0f);
            m_HoursHand.transform.localRotation = Quaternion.Euler(0f, m_hours * c_degreesPerHour, 0f);
            MinPassHour();
        }

        public void InitTimeSource(TimeSource timeSource)
        {
            m_currentTimeSource = timeSource;
            InitClock();
            ActivateRandomModelsSet();
        }

        public void SetName(string name)
        {
            m_clockName = name;
            gameObject.name = name;
        }

        public string GetName()
        {
            return m_clockName;
        }

        private void InitClock()
        {
            m_MinutesHand.transform.localRotation = Quaternion.Euler(0f, m_minutes * c_degreesPerMinute, 0f);
            m_HoursHand.transform.localRotation = Quaternion.Euler(0f, m_hours * c_degreesPerHour, 0f);
            m_clockReady = true;
        }

        //Exercise 4 addition
        private void ActivateRandomModelsSet()
        {
            int upperLimit = m_minutesModels.Length;
            int index = UnityEngine.Random.Range(0, upperLimit);
            m_minutesModels[index].gameObject.SetActive(true);
            m_hoursModels[index].gameObject.SetActive(true);
        }

        private void MinPassHour()
        {
            float hourHandAngle = Mathf.Repeat(m_HoursHand.transform.localEulerAngles.y,360f);
            float minuteHandAngle = Mathf.Repeat(m_MinutesHand.transform.localEulerAngles.y,360f);
            float difference = Mathf.Abs(Mathf.DeltaAngle(hourHandAngle, minuteHandAngle));

            bool isOverlapping = difference < m_handsDifferenceThreshold;

            if(isOverlapping && !m_isOverlappingHands)
            {
                OnMinutePassHour?.Invoke(GetName());
            }

            m_isOverlappingHands = isOverlapping;
        }
    }
}

