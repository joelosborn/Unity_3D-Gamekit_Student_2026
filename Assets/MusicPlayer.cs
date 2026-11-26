using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class MusicPlayer : MonoBehaviour
{
    public EventReference eventReference;
    FMOD.Studio.EventInstance MusicInst;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MusicInst = FMODUnity.RuntimeManager.CreateInstance(eventReference);
        MusicInst.start();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
