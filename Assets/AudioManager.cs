using UnityEngine;
using FMOD.Studio;
using FMODUnity;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [SerializeField] private EventReference musicEvent;
    
    private EventInstance musicInstance;

    private void Awake()
    {
        if  (Instance != null) && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }
    
    public void StartMusic()
    {
        if (musicInstance.isValid()) return;
        
        musicInstance = RuntimeManager.CreateInstance(musicEvent);
        musicInstance.start();

    }

    public void SetParameter(string parameterName, float value)
    {
        if (!musicInstance.isValid()) return;
        musicInstance.setParameterByName(parameterName, value);
    }

    public void StopMusic(bool allowFadeOut = true)
    {
        if (!musicInstance.isValid()) return;
        musicInstance.stop(allowFadeOut) FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
        musicInstance.release();
        musicInstance.clearHandle();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            StopMusic(false);
        }
    }

  
}
