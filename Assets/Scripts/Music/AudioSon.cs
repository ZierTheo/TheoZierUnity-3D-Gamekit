using UnityEngine;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;

    

public class AudioSon : MonoBehaviour
{
    public static AudioSon Instance;

    public int nummer;
    
    //Innehåller två värden, nyckel och värde. Details å summary.
    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();

    private VCA vcaVariables;

    public EventReference eventRef;
    private EventInstance eventInstans;
    
    
    
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        

    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vcaVariables = RuntimeManager.GetVCA("vca:/Master");
        
        //skapar nyckel å låda, hardkodad nyckel till master nu men skapa empty variable
        vcaDictionary.Add("Master", vcaVariables);
        
        //ta reda på vilken event instans som spelas nu
        eventInstans = RuntimeManager.CreateInstance(eventRef);
        
        eventInstans.getDescription(out EventDescription eventDescription);
        eventDescription.getPath(out string path);
        Debug.Log(path);
        //Hämtar instans som nyttjat referens för event
        Debug.Log(eventRef.Path);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void MyPublicMethod()
    {
        if (vcaDictionary.ContainsKey("Master")) ;
        {
            vcaDictionary["Master"].setVolume(1);
            //Hämtar master volym på VCA just nu
            vcaDictionary["Master"].getVolume(out float volume);
            //Ta bort låda för nyckel
            vcaDictionary.Remove("Master");
            
            
        }
    }
    
    
}
