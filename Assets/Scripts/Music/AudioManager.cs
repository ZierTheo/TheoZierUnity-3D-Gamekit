using System.Collections;
using FMODUnity;
using UnityEngine;
using FMOD.Studio;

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
    public AudioParameter[] parameters; 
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
        
        
        foreach (AudioParameter parameter in parameters)
        {
            AppplyParameter(songInstance, parameter.ParameterName);
            AppplyParameter(combatInstance, parameter.ParameterName);
        } 
        
        
        //AudioSon.Instance.AudioOffSnapShot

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
    
    public void PlaySong()
    {
        // 
        songInstance.getPlaybackState(out PLAYBACK_STATE state);

        if (state != PLAYBACK_STATE.PLAYING)
        {
            songInstance.start();
        }
    }


    public void ApplyParameter(string parameterName, float parameterValue)
    {
        songInstance.setParameterByName(parameterName, parameterValue);
        
    }

    public void AppplyParameter(EventInstance audioInstance, string parameterName)
    {
        // Search through all parameters in the array.
        foreach (AudioParameter parameter in parameters)
        {
            // Letar parameter namn.
            if (parameter.ParameterName == parameterName)
            {
                // Send its name and value to the FMOD event.
                audioInstance.setParameterByName(
                    parameter.ParameterName,
                    parameter.ParameterValue
                );

                // sluta sök
                return;
            }
        }

        // Debug för när parameter ej finns
        Debug.LogWarning("Parameter not found: " + parameterName);
    }
    
}

