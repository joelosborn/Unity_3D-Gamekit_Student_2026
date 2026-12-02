using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class FMODExamples : MonoBehaviour
{
    public EventReference playerStateEvent;
    private EventInstance playerState;
    public EventReference damageEvent;
    public EventReference healEvent;
    public EventReference playerIntroEvent;
    private EventInstance playerIntro;
    
    public int startingHealth = 100;
    int health;
    private PARAMETER_ID healthParameterId, fullHealthParameterId;
    
    Rigidbody cachedRigidbody;
    
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
