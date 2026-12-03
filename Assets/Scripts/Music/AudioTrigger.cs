using System;
using System.Collections;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.Events;
using UnityEngine;

[System.Serializable]


public class AudioTrigger : MonoBehaviour
{
    [Header("ParameterChange")]
    
    [SerializeField] private string parameterName;
    [SerializeField] private float[] parameterValue;
    
    
    public UnityEvent OnTrigger;

    private void OnTriggerEnter(Collider other)

    {
        if (other.tag == "Player")
        {
            OnTrigger.Invoke();
            Debug.Log("Player");
            
            AudioManager.instance.PlaySong();
            
            AudioManager.instance.ApplyParameter(parameterName, parameterValue[0]);



        }
    }
    
  

    
    
   }
