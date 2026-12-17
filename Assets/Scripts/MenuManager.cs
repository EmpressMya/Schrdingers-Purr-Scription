using UnityEngine.Animations;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private string SceneName;
    public Animator startMenuAnimator;
    public bool quitGame = false;
    public GameObject mainMenu;
    public GameObject creditsMenu;
    public AudioManager audioManager;

    private void Start()
    {
        audioManager.Play("Background");
    }
    public void StartGame()
    {
        startMenuAnimator.SetBool("Leaving", true);
        StartCoroutine(WaitForFadeOut());
    }

    public void QuitGame()
    {
        quitGame = true;
        startMenuAnimator.SetBool("Leaving", true);
        StartCoroutine(WaitForFadeOut());
    }

    public void hideCredits()
    {
        creditsMenu.SetActive(false);
    }

    public void showCredits()
    {
        creditsMenu.SetActive(true);
    }

    public void hideMenu()
    {
        mainMenu.SetActive(false);
    }

    public void showMenu()
    {
        mainMenu.SetActive(true);
    }

    private IEnumerator WaitForFadeOut()
    {
        Time.timeScale = 1f;

        yield return new WaitUntil(() =>
            startMenuAnimator.GetCurrentAnimatorStateInfo(0).IsName("BGFadeOut")
        );

        yield return new WaitUntil(() =>
            startMenuAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f
        );

        if (quitGame == true)
        {
            Debug.Log("Quitting Game!");
            Application.Quit();
            yield break;
        }
        else
        {
            SceneManager.LoadScene(SceneName);
        }

    }

}
