using UnityEngine;

//Skapa empty object för ws3 och ws32 referensera ws32 i ws3

public class WS32 : MonoBehaviour
{
    public GameObject ws3;
    public string message;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    //Tillgång till alla public variabler i WS3
    void Start()
    {
        //ws3.GetComponent<WS3>().PrintDebugMessage(message);
        //AudioManager.instance.PlaySound("Ljudnamn");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
