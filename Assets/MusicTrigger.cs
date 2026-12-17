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
    public float parameterValue;
    [ParamRef] public string parameterName;
   
    public void OnTriggerEnter (Collider other)
    {
        if (other.tag == "Player")
        {
            if (eventState == EventState.SetParameter)
            {
                RuntimeManager.StudioSystem.setParameterByName(parameterName, parameterValue);
            }
            else if (eventState == EventState.Play)
            {
                if (eventChoice == ChooseEvent.Indoor)
                {
                    AudioManager.instance.IndoorMusic();
                }
                else if (eventChoice == ChooseEvent.Outdoor)
                {
                    AudioManager.instance.OutdoorMusic();
                }
                else if (eventChoice == ChooseEvent.Boss)
                {
                    AudioManager.instance.PlayBoss();
                }

            }
            
            
        }
    }
    
    
}
