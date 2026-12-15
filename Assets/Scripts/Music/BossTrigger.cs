using UnityEngine;
using UnityEngine.Events;

public class BossTrigger : MonoBehaviour
{
    [Header("Trigger Events")]
    public UnityEvent OnTrigger;
    public UnityEvent OnExitTrigger;

    [Header("FMOD Parameters")]
    public AudioParameter[] parameters;

    private void BossSignal (Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player trigger");
            OnTrigger.Invoke();

            if (parameters != null && AudioManager.instance != null)
            {
                foreach (AudioParameter parameter in parameters)
                {
                    AudioManager.instance.ApplyParameter(parameter.ParameterName, parameter.ParameterValue);
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnExitTrigger.Invoke();
        }
    }

    public void MyCoolMethod()
    {
        Debug.Log("MyCoolMethod");
        //ha tom variabel låda med parameter som uppdateras
    }
}



//Start bossmusik
        
//Stopp bossmusik när spelaren dör
        
//vill ha med olika stages
        
//vill att bosshealth och stages resetar efter spelaren dött
        
//Victory stinger
        
//BassBoosted version