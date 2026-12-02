using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using Gamekit3D;


public class MusicTrigger : MonoBehaviour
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
            AudioManager.instance.IndoorMusic();
        }

    }

    private void OnTriggerExit(Collider other)
    {
       
        
    }
    
    


}
