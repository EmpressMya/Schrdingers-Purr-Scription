using UnityEngine;

public class MeowSound : MonoBehaviour
{
    public AudioManager audioManager;

    public string[] meowSounds =
    {
        "mancat",
        "mancat2",
        "SadMeow",
        "SmallMeow",
        "mancat3",
        "mancat4"
    };

    private void OnEnable()
    {
        int randomMeow = Random.Range(0, meowSounds.Length);
        audioManager.Play(meowSounds[randomMeow]);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
}
