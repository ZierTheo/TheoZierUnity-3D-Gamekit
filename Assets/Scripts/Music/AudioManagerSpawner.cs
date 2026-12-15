using UnityEngine;

public class AudioManagerSpawner : MonoBehaviour
{
    public GameObject audioManagerPreFab;
    
    void Start()

    {
        
            if (AudioManager.instance == null)
            {
                GameObject audioManager = Instantiate(audioManagerPreFab);
                Destroy(this.gameObject); //förstör detta object med script efter audiomanagerprefab skapats
            }
    }
}
