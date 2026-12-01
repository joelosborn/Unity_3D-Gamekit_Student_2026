using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class ParameterChange : MonoBehaviour
{
    private EventInstance parameterInstance;
    public EventReference  parameterRef;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            RuntimeManager.StudioSystem.setParameterByName("Progress", 2f);
            parameterInstance.setParameterByName("Progress", 2f);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            RuntimeManager.StudioSystem.setParameterByName("Progress", 0f);
            parameterInstance.setParameterByName("Progress", 0f);
        }
    }
}
