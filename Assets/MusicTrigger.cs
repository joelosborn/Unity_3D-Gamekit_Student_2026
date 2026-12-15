using System;
using System.Collections.Generic;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;
using Gamekit3D;

public enum ChooseEvent
{
    Indoor,
    Outdoor,
    Boss,
}

public enum EventState
{
    Play,
    Stop,
    SetParameter,
}

public class MusicTrigger : MonoBehaviour
{
    
    public ChooseEvent eventChoice;
    public EventState eventState;
    public int parameterValue;
    
    public void OnTriggerEnter (Collider other)
    {
        if (other.tag == "Player" && eventChoice  == ChooseEvent.Indoor)
        {
            AudioManager.instance.IndoorMusic();
        }
        else if (other.tag == "Player" && eventChoice == ChooseEvent.Outdoor)
        {
            AudioManager.instance.OutdoorMusic();
        }
      
            
       
    }

    private void OnTriggerExit(Collider other)
    {
       
        
    }
    
    


}
