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
public struct SongTrack
{
    public string trackName;
    public EventReference eventRef;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Music Tracks")]
    public SongTrack[] musicTracks;
    private Dictionary<string, EventInstance> songInstances = new Dictionary<string, EventInstance>();
    private string currentTrackName = "";

    [Header("Combat Parameter")]
    public string combatParameterName = "Combat"; // Match your FMOD Studio parameter name
    public float combatActiveValue = 1f;
    public float combatInactiveValue = 0f;
    private bool inCombat = false;
    private Coroutine combatCoroutine;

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
            Debug.LogWarning("Track not found in AudioManager: " + trackName);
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
            
            // Ensure the new song starts with the current combat state
            ApplyParameter(combatParameterName, inCombat ? combatActiveValue : combatInactiveValue);
        }
    }

    public void StopSong(string trackName)
    {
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
}

