using UnityEngine;

public class MeowSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip mancat;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            audioSource.PlayOneShot(mancat);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
}
