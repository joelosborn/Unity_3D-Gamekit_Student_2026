using System.Collections;
using FMODUnity;
using FMOD.Studio;
using Gamekit3D;
using UnityEngine;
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
        combatInstance = RuntimeManager.CreateInstance(combatRef);
        indoorMusicInstance = RuntimeManager.CreateInstance(indoorMusicRef);
        outdoorMusicInstance = RuntimeManager.CreateInstance(outdoorMusicRef);
        //IndoorMusic();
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
            combatInstance.start();
            combatCoroutine = StartCoroutine(CombatCoroutine());

        }
        else
        {
            {
                StopCoroutine(combatCoroutine);
                combatCoroutine = StartCoroutine(CombatCoroutine());
            }
        }
    }

    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(3f);
        combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }

    public void IndoorMusic()
    {
        //Outdoor music stops and Indoor music starts
        outdoorMusicInstance.stop(STOP_MODE.ALLOWFADEOUT);
        indoorMusicInstance.start();
    }

    public void OutdoorMusic()
    {
        indoorMusicInstance.stop(STOP_MODE.ALLOWFADEOUT);
        outdoorMusicInstance.start();
    }
    
    
    


}
