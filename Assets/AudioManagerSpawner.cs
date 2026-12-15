using UnityEngine;

public class AudioManagerSpawner : MonoBehaviour
{
    
    public GameObject audioManagerPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (AudioManager.instance == null)
        {
            GameObject audioManager = Instantiate(audioManagerPrefab);
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
