using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class MusicTrigger2 : MonoBehaviour
{
    public EventReference eventRef;
    private EventInstance eventInstance;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        eventInstance = RuntimeManager.CreateInstance(eventRef);
        
        eventInstance.getPlaybackState(out PLAYBACK_STATE state);

        if (state == PLAYBACK_STATE.PLAYING)
        {
            eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }
        
        
    }
    


    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter (Collider other)
    {
        if (other.tag == "Player")
        {
            
            AudioManager.instance.OutdoorMusic();
            
        }

    }

    private void OnTriggerExit(Collider other)
    {
       
        
    }
   
}
