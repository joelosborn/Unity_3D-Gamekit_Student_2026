using UnityEngine;
using UnityEngine.Events;
using FMODUnity;
using FMOD.Studio;

public class WS2 : MonoBehaviour
{
    
    private int hour = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(hour);
        
    }

    // Update is called once per frame
    void Update()
    {
      hour = AddNumberToTotal(1);
      Debug.Log(hour);
    }

    private int AddNumberToTotal(int hourToAdd)
    {
       return (hourToAdd +  hour);
    }
    
    /*private EventInstance SetAnEventInstance()
    {
        return 
    }*/

    private PLAYBACK_STATE GetPlaybackState(EventInstance ourEvent)
    {
        ourEvent.getPlaybackState(out PLAYBACK_STATE state);
        return state;
    }
    
    public void PrintDebugMessage(string message)
    {
        Debug.Log(message + " from " + gameObject.name);
    }
}
