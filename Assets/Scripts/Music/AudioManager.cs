using System.Collections;
using FMODUnity;
using UnityEngine;
using FMOD.Studio;


[System.Serializable]
public struct AudioParameter
{
    public string ParameterName; 
    public float ParameterValue;
}




public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    
    private bool inCombat = false;
    public EventReference combatRef;
    public EventReference songRef;
    private EventInstance songInstance;
    private EventInstance combatInstance;
    //Array
    
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlaySong();
        }
    }
    
    
    public AudioParameter[] parameters;

    public float GetParameterValue(string parameterName)
    {
        foreach (AudioParameter parameter in parameters)
        {
            if (parameter.ParameterName == parameterName)
            {
                return parameter.ParameterValue;
            }
        }

        return 0f;
    }

// Sends a parameter from your Inspector array to FMOD.
    public void ApplyParameter(EventInstance audioInstance, string parameterName)
    {
        // Search through all parameters in the array.
        foreach (AudioParameter parameter in parameters)
        {
            // Find the parameter with the matching name.
            if (parameter.ParameterName == parameterName)
            {
                // Send its name and value to the FMOD event.
                audioInstance.setParameterByName(
                    parameter.ParameterName,
                    parameter.ParameterValue
                );

                // Stop searching once we find it.
                return;
            }
        }

        // Warn us if the parameter wasn't found.
        Debug.LogWarning("Parameter not found: " + parameterName);
    }


    public void PlaySong()
    {
        // Check whether the music is already playing.
        songInstance.getPlaybackState(out PLAYBACK_STATE state);

        if (state != PLAYBACK_STATE.PLAYING)
        {
            songInstance.start();
        }
    }
    
    

    private Coroutine combatCoroutine;
    
    //ser till så bara en instans av AudioManager finns.
    void Awake()
    {
        if ((instance != null) && (instance != this))
        {
            Destroy(gameObject);
        }
        else if (instance == null || instance != this)

        {
            instance = this;
            DontDestroyOnLoad(gameObject);

        }
    }

   
        
    void Start()
    {
        combatInstance = RuntimeManager.CreateInstance(combatRef);
        
        songInstance = RuntimeManager.CreateInstance(songRef);
    }

    
    //Combat triggerer
    public void Combat()
    {
        if (inCombat == false)
        {
            inCombat = true;
            combatInstance.start();
            combatCoroutine = StartCoroutine(routine: CombatCoroutine());

        }
        
        else

        {
            StopCoroutine(combatCoroutine);
            combatCoroutine = StartCoroutine(routine: CombatCoroutine());
        }
    
        //timer
        
        
    }
    
    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(3f);
        //Hard kodad till 3 sekunder, går göra modulated.
        combatInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }
    
    public void PlaySound(string soundname)
    {
        Debug.Log(soundname);
    }
    
  
    
}

