using UnityEngine;
using UnityEngine.Events;

public class BossTrigger : MonoBehaviour
{
/*    [Header("Trigger Events")]
    public UnityEvent OnTrigger;
    */
//används ej, triggrar boss låt via BossZonMusik object i unity istället

    [Header("FMOD Parameters")]
    public AudioParameter[] parameters;     //Skapar array "parameters"  för hämta olika fmod parametrars namn/värde
    
    public float AddedHitValue = 1f;       //Till för att byta Parameter VÄRDE. Parameter float värde vi vill senare
                                           //tillägga till currentIndex/vad parametern ligger på

    private int currentIndex = 0;       //Till för att byta Parameter. Låda för parameter värde, vi använder detta för
                                        //att skicka till Fmod. Som en telefonlista
    
    
    public void BossStage()     //Metoden för att kunna tillkalla parameter ökningar, OBS måste va Public
    {

        if (parameters != null && AudioManager.instance != null && currentIndex < parameters.Length)
            // Check1 : Kolla så parameters finns, att AudioManager finnss, tillsist får currentIndex aldrig bli mer än
            // - parameter listans float (antal parametrar, annars letar den efter float nummer som ej finns)
        {
            parameters[currentIndex].ParameterValue += AddedHitValue; // += ta värde å lägg på ""
            
            AudioManager.instance.ApplyParameter(
                parameters[currentIndex].ParameterName,
                parameters[currentIndex].ParameterValue); //Applicera parameter värde efter nya uppdateradee parameters
            



        }
        currentIndex++; //current index + på för att koden över inte ska kolla i samma "låda"/värde som förut, +as på 1f.
        
        //OnTrigger?.Invoke();
        
    }

    public void BossStageReset()
    {
        currentIndex = 0;   // Sätter index till 0
        
        if (parameters != null && AudioManager.instance != null)
        {
            for (int i = 0; i < parameters.Length; i++)//hämta varje item från AudioParameter, kalla dem "i"
            {

                parameters[i].ParameterValue = 0f;
              
                AudioManager.instance.ApplyParameter(parameters[i].ParameterName, parameters[i].ParameterValue);
            }
        }
        
    }
    
    
    
    
}



//Start bossmusik
        
//Stopp bossmusik när spelaren dör
        
//vill ha med olika stages
        
//vill att bosshealth och stages resetar efter spelaren dött
        
//Victory stinger
        
//BassBoosted version