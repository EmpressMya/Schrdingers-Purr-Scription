using UnityEngine;

public class MeowSound : MonoBehaviour
{
    public AudioManager audioManager;
    public int randomMeow;

    public string[] meowSounds =
    {
        "SadMeow",
        "SmallMeow",
        "mancat3",
        "mancat4"
    };

    public void SetRandomMeow()
    {
        randomMeow = Random.Range(0, meowSounds.Length);
    }

    public void PlayMeow()
    {
        audioManager.Play(meowSounds[randomMeow]);
    }

}
