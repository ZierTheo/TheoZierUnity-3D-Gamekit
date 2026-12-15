using UnityEngine;
using UnityEngine.Events;

public class BossTrigger : MonoBehaviour
{
    [Header("Trigger Events")]
    public UnityEvent OnTrigger;
    

    [Header("FMOD Parameters")]
    public AudioParameter[] parameters;
    
    public float addedValue = 1f;

    private int currentIndex = 0;
    
    
    
    
    public void BossStage()
    {
        if (parameters != null && AudioManager.instance != null)
        {
            foreach (AudioParameter parameter in parameters)
            {
                AudioManager.instance.ApplyParameter(parameter.ParameterName, parameter.ParameterValue);
            }
        }
        
        {
            if (parameters != null && AudioManager.instance != null && currentIndex < parameters.Length)
            {
                parameters[currentIndex].ParameterValue += addedValue;

                AudioManager.instance.ApplyParameter(
                    parameters[currentIndex].ParameterName,
                    parameters[currentIndex].ParameterValue);
            }

            currentIndex++;

        }
        OnTrigger?.Invoke();
        
    }
}



//Start bossmusik
        
//Stopp bossmusik när spelaren dör
        
//vill ha med olika stages
        
//vill att bosshealth och stages resetar efter spelaren dött
        
//Victory stinger
        
//BassBoosted version