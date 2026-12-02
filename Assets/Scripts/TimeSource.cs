using UnityEngine;


public abstract class TimeSource : ScriptableObject
{
    public abstract (float minutes,float hours) GetTime();
   
}
