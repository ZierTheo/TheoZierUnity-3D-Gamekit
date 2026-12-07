using UnityEngine;
using UnityEngine.Events;

public class AudioTrigger : MonoBehaviour
{
    [Header("Trigger Events")]
    public UnityEvent OnTrigger;
    public UnityEvent OnExitTrigger;

    [Header("FMOD Parameters")]
    public AudioParameter[] parameters;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered trigger");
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
}

