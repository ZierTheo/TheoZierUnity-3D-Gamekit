using FMOD.Studio;
using UnityEngine;

//Måste förstå för att få godkänt.
//
public class WS3 : MonoBehaviour
{
    public int mynumber = 7;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Kallar efter singleton, kommunicerar med annat script
        mynumber = WS4.Instance.nummer = 100;
        WS4.Instance.MyPublicMethod();
        //Debug.Log(mynumber);
        AddNumberToTotal(1000);
    }

    // Update is called once per frame
    void Update()
    {
        mynumber = AddNumberToTotal(12);
        //Debug.Log(mynumber);

        //PLAYBACK_STATE playbackState = GetPlayBackState(outdoorEvent);

    }

    
    //Returnar summan av mynumber och numberToAdd. Måste veta hur man skickar info till metod.
    private int AddNumberToTotal(int numberToAdd)
    {
        return (numberToAdd + mynumber);
    }
    
    
    //spelas event eller ej, skickar tillbaka resultatet
    private PLAYBACK_STATE GetPlayBackState (EventInstance ourEvent)
    {
        ourEvent.getPlaybackState(out PLAYBACK_STATE state);
        return state;
    }

    
    public void PrintDebugMessage(string message)
    {
        
        //Debug.Log(message + " from " + gameObject.name);
    }
    
}
