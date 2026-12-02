using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class WS4 : MonoBehaviour
{
    
    public static WS4 Instance;

    public int nummer;
    
    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();

    private VCA vcaVariable;

    public EventReference eventRef;
    private EventInstance eventInstans;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            DontDestroyOnLoad(this.gameObject);
        }
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vcaVariable = RuntimeManager.GetVCA("vca:/VCA 1");
        vcaDictionary.Add("Master", vcaVariable);
        
        eventInstans = RuntimeManager.CreateInstance(eventRef);
        
        eventInstans.getDescription(out EventDescription eventDescription);
        eventDescription.getPath(out string path);
        Debug.Log(path);
        Debug.Log(eventRef.Path);


    }

    public void MyPublicMethod()
    {
        if (vcaDictionary.ContainsKey("Master"))
        {
            vcaDictionary["Master"].setVolume(1);
            vcaDictionary["Master"].getVolume(out float volume);
            vcaDictionary.Remove("Master");
        }
    }
}
