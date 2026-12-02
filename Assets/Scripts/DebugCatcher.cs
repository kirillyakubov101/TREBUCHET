using UnityEngine;
using UnityEngine.Events;
namespace WallClock.Debugs
{
    public class DebugCatcher : MonoBehaviour
    {
        public void RegisterClock(UnityEvent<string> clockEvent)
        {
            clockEvent.AddListener(MessageReceived);
        }

        public void MessageReceived(string clockName)
        {
            Debug.Log($"{clockName}'s minute hand, has passed the hour hand");

        }
    }

}
