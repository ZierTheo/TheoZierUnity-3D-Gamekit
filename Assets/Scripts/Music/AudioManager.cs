using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using UnityEngine;
using FMOD.Studio;

[System.Serializable]
public struct AudioParameter
{
    public string ParameterName;
    public float ParameterValue;
}

[System.Serializable]
public struct SongTrack //Struct för att inte behöva göra två separata, underlättar tillkallelse.
{
    public string trackName;
    public EventReference eventRef;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [Header("Musik Spår")]
    public SongTrack[] musicTracks; //Skapar Array vid namn musicTracks för SongTrack struct
    private Dictionary<string, EventInstance> songInstances = new Dictionary<string, EventInstance>(); //nyckeln är stringnamnet du medger för att komma åt Eventinstasen du sätter
    private string currentTrackName = "";

    [Header("Combat Parameter")]
    public string combatParameterName = "Combat"; // Hitta Parameternamn
    public float combatActiveValue = 1f; //f = behandla som float, tolkas annars som double vilket tar extra minne
    public float combatInactiveValue = 0f;
    private bool inCombat = false;
    private Coroutine combatCoroutine;


    [Header("Death")] 
    public EventReference GameOver;
    
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (musicTracks != null)
        {
            foreach (SongTrack track in musicTracks)
            {
                if (!track.eventRef.IsNull && !string.IsNullOrEmpty(track.trackName) && !songInstances.ContainsKey(track.trackName))
                    //om track
                {
                    songInstances.Add(track.trackName, RuntimeManager.CreateInstance(track.eventRef));
                }
            }
        }
    }

    public void PlaySong(string trackName)
    {
        if (!songInstances.ContainsKey(trackName))
        {
            Debug.LogWarning("Track not found in AudioManager: " + trackName); //finns ej nyckel = Debug
            return;
        }

        if (!string.IsNullOrEmpty(currentTrackName) && currentTrackName != trackName)
        {
            StopSong(currentTrackName);
        }

        EventInstance instanceToPlay = songInstances[trackName];
        instanceToPlay.getPlaybackState(out PLAYBACK_STATE state);

        if (state != PLAYBACK_STATE.PLAYING)
        {
            instanceToPlay.start();
            currentTrackName = trackName;
            
            
            ApplyParameter(combatParameterName, inCombat ? combatActiveValue : combatInactiveValue); //? : mellan rummet imellan = true, det efter = false
        }
    }

    public void StopSong(string trackName)
    {
        
        //vi vill hitta eventinstansen som har samma namn som trackName string,
        
        if (songInstances.TryGetValue(trackName, out EventInstance instanceToStop))
        {
            instanceToStop.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            if (currentTrackName == trackName)
            {
                currentTrackName = "";
            }
        }
    }

    public void StopCurrentSong()
    {
        if (!string.IsNullOrEmpty(currentTrackName))
        {
            StopSong(currentTrackName);
        }
    }

    public void ApplyParameter(string parameterName, float parameterValue)
    {
        if (!string.IsNullOrEmpty(currentTrackName) && songInstances.TryGetValue(currentTrackName, out EventInstance activeSong))
        {
            activeSong.setParameterByName(parameterName, parameterValue);
        }
    }

    public void Combat()
    {
        if (!inCombat)
        {
            inCombat = true;
            ApplyParameter(combatParameterName, combatActiveValue);
        }
        
        if (combatCoroutine != null)
        {
            StopCoroutine(combatCoroutine);
        }
        combatCoroutine = StartCoroutine(CombatCoroutine());
    }

    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(3f);
        ApplyParameter(combatParameterName, combatInactiveValue);
        inCombat = false;
    }

    public void PlaySound(string soundname)
    {
        Debug.Log(soundname);
    }

    private void OnDestroy()
    {
        foreach (var instance in songInstances.Values)
        {
            if (instance.isValid())
            {
                instance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
                instance.release();
            }
        }
    }


    
    
    public void PlayDeathSound()
    {
        RuntimeManager.PlayOneShot(GameOver);
        
        GameObject boss = GameObject.Find("Grenadier");
        Debug.Log("Boss" + boss);
    }

  
    
    public void ResetBossStageValue()
    {
        //
    }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
}

