using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "InteractableAudio", menuName = "Scriptable Objects/InteractableAudio")]
public class InteractableAudio : ScriptableObject
{
    //Deklarerar event referenser, som routeas till FMOD Studio via string/struct path
    [SerializeField] private EventReference Scene1Event, boxDestroyEvent, keyPickEvent, doorEvent;

    public void PlayScene1Event()
    
    
    {
        RuntimeManager.PlayOneShot(Scene1Event);
        
    }
    
    public void StopScene1Event()
    {
        RuntimeManager.PlayOneShot(Scene1Event);
    }

    //() Referenserar till transform position för Fmod 3D spatialiser distans
    public void BoxDestroyPlay(Transform objTransform)
    {
        RuntimeManager.PlayOneShot(boxDestroyEvent, objTransform.position);
    }
    
    public void KeyPickEvent(Transform objTransform)
    
    {
        RuntimeManager.PlayOneShot(keyPickEvent, objTransform.position);
    }

    public EventInstance DoorOpen(EventInstance eventInstance, GameObject obj)
    {
        //Event instance håller nu en referens till doorEvent fmod projektet
        eventInstance = RuntimeManager.CreateInstance(doorEvent);
        //Applicerar eventinstance till objekt i relations till rigidbody
        RuntimeManager.AttachInstanceToGameObject(eventInstance, obj, obj.GetComponent<Rigidbody>());
        //får ljudet att spela
        eventInstance.start();
        //Skickar tillbaka signal till public EventInstance, håller resultatet å skickar tillbaka
        return eventInstance;

    }


    public void DoorClose(EventInstance eventInstance)
        {
            //release måste finnas för att det inte ska bli en stack överlappning
            eventInstance.keyOff();
            eventInstance.release();
            
        }

    public void SetParameter(
        EventInstance instance,
        string parameterName,
        float value)
    {
        instance.setParameterByName(parameterName, value);
    }

    
    
    
       
    }
        
    

    

