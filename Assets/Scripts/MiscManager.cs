using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MiscManager : MonoBehaviour
{
    public GameObject potionPanel;
    public GameObject NotePanel1;
    public GameObject NotePanel2;
    public GameObject NotePanel3;
    public Animator XAnimator;
    public Animator CheckAnimator;
    public AudioManager audioManager;
    public GameObject potionNotes;

    public CatSlot catSlot1;
    public CatSlot catSlot2;
    public CatSlot catSlot3;

    public string sceneName;

    public Button notesButton;
    public Button blueButton;
    public Button yellowButton;
    public Button greenButton;
    public Button magentaButton;
    public Button redButton;

    private void Start()
    {
        potionPanel.SetActive(false);
        audioManager.Play("Background2");
    }

    public void OpenPotionPanel()
    {
        DeactivateCatCol();
        potionPanel.SetActive(true);
    }

    public void ClosePotionPanel()
    {
        ActivateCatCol();
        potionPanel.SetActive(false);
    }

    public void showNotes()
    {
        DeactivateCatCol();
        potionNotes.SetActive(true);
    }

    public void closeNotes()
    {
        ActivateCatCol();
        potionNotes.SetActive(false);
    }

    public void CloseAllPanels()
    {
        potionPanel.SetActive(false);
        NotePanel1.SetActive(false);
        NotePanel2.SetActive(false);
        NotePanel3.SetActive(false);
    }

    public void CloseAllNotes()
    {
        NotePanel1.SetActive(false);
        NotePanel2.SetActive(false);
        NotePanel3.SetActive(false);
    }

    public void XSymbolShow()
    {
        audioManager.Play("Wrong");
        XAnimator.SetTrigger("Restart");
    }

    public void CheckSymbolShow()
    {
        audioManager.Play("Correct");
        CheckAnimator.SetTrigger("Restart");
    }

    public void DeactivateCatCol()
    {
        catSlot1.deactivateCol();
        catSlot2.deactivateCol();
        catSlot3.deactivateCol();
    }

    public void ActivateCatCol()
    {
        catSlot1.activateCol();
        catSlot2.activateCol();
        catSlot3.activateCol();
    }

    public void MenuScene()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void buttonColDeactivate()
    {
        notesButton.interactable = false;
        redButton.interactable = false;
        yellowButton.interactable = false;
        blueButton.interactable = false;
        magentaButton.interactable = false;
        greenButton.interactable = false;
    }

    public void buttonColActivate()
    {
        notesButton.interactable = true;
        redButton.interactable = true;
        yellowButton.interactable = true;
        blueButton.interactable = true;
        magentaButton.interactable = true;
        greenButton.interactable = true;
    }

}
