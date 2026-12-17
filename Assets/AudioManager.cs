using System.Collections;
using FMODUnity;
using FMOD.Studio;
using Gamekit3D;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    private bool inCombat = false;
    
    public EventReference combatRef;
    private EventInstance combatInstance;
    
    private Coroutine combatCoroutine;
    
    public EventReference indoorMusicRef;
    private EventInstance indoorMusicInstance;
   
    public EventReference onDeathStingerRef;
    private EventInstance onDeathStingerInstance;
    
    public EventReference outdoorMusicRef;
    private EventInstance outdoorMusicInstance;

    private EventInstance combatParameter;

    private EventInstance checkPointStinger;
    public EventReference checkPointStingerRef;

    public EventReference bossRef;
    private EventInstance bossInstance;

    [Header("Boss")] 
    public int bossStageValue;
    public string bossParamName;
    
    
    
  
    
    


    void Awake()
    {
        if ((instance != null) && (instance != this))
        {
            Destroy(gameObject);
        }
        else if (instance == null || instance == this)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // creating instances at start
        combatInstance = RuntimeManager.CreateInstance(combatRef);
        indoorMusicInstance = RuntimeManager.CreateInstance(indoorMusicRef);
        outdoorMusicInstance = RuntimeManager.CreateInstance(outdoorMusicRef);
        onDeathStingerInstance = RuntimeManager.CreateInstance(onDeathStingerRef);
        checkPointStinger = RuntimeManager.CreateInstance(checkPointStingerRef);
        bossInstance = RuntimeManager.CreateInstance(bossRef);

      
        // this music will play at start
        IndoorMusic();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    

    public void Combat()
    {
        if (inCombat == false)
        {
            inCombat = true;
            RuntimeManager.StudioSystem.setParameterByName("Combat", 1f);
            combatInstance.setParameterByName("Combat", 1f);
            combatCoroutine = StartCoroutine(CombatCoroutine());

        }
        else
        {
            {
                StopCoroutine(combatCoroutine);
                combatCoroutine = StartCoroutine(CombatCoroutine());
                //RuntimeManager.StudioSystem.setParameterByName("Combat", 0f);
                //combatInstance.setParameterByName("Combat", 0f);
            }
        }
    }

    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(2f);
        //combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        RuntimeManager.StudioSystem.setParameterByName("Combat", 0f);
        combatInstance.setParameterByName("Combat", 0f);
        inCombat = false;
    }

    public void IndoorMusic()
    {
        //Outdoor music stops and Indoor music starts
        outdoorMusicInstance.stop(STOP_MODE.ALLOWFADEOUT);
        
        
        indoorMusicInstance.getPlaybackState(out PLAYBACK_STATE state);
        if (state == PLAYBACK_STATE.STOPPED)
        {
           indoorMusicInstance.start(); 
        }
        
    }

    public void OutdoorMusic()
    {
        indoorMusicInstance.stop(STOP_MODE.ALLOWFADEOUT);
        
        
        outdoorMusicInstance.getPlaybackState(out PLAYBACK_STATE state);
        if (state == PLAYBACK_STATE.STOPPED)
        { 
            outdoorMusicInstance.start();
        }
    }


    public void CheckPointStinger()
    {
        //RuntimeManager.PlayOneShot(checkPointStingerRef);
    }


    public void onDeathStinger()
    {
        RuntimeManager.PlayOneShot(onDeathStingerRef);
        GameObject boss = GameObject.Find("Grenadier");
        if (boss != null)
        { 
            boss.GetComponentInChildren<Damageable>().ResetDamage();
        }
        Debug.Log("boss" + boss);
    }

    public void PlayBoss()
    {
        //play boss music variable
        bossInstance.getPlaybackState(out PLAYBACK_STATE state);
        if (state == PLAYBACK_STATE.STOPPED)
        { 
            bossInstance.start();
        }
        
     
    }
    
    public void IncrementBossStage()
    {
       bossStageValue++;
       bossInstance.setParameterByName(bossParamName, bossStageValue);
    }
    
    //reset bossStageValue

    public void ResetBossStageValue()
    {
        bossStageValue = 0;
    }

 
    
}
