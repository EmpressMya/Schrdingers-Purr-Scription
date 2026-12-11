using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEditor.VersionControl.Message;
using static UnityEngine.UIElements.UxmlAttributeDescription;
public class tutorialtext : MonoBehaviour
{
    [SerializeField]private GameObject book;
    private bool isBookOpen = false;

    [SerializeField]private TextMeshProUGUI text;

    [TextArea(3, 10)]
    [SerializeField]private string[] pages =
    {
       "Page 1: Instructions: Press E to open or close the book. Move left with the Left Arrow or A, and right with the Right Arrow or D.",
       "Page 2: Materials: Each material treats a different condition. Check each cat’s medical history before mixing a potion. Some materials can harm certain patients.",
       "Page 3: Magenta: For Internal Wounds.Use magenta to treat injuries inside the cat’s body.",
       "Page 4: Red: For External Wounds. Use red to treat wounds on the outside of the cat’s body, such as cuts and scratches.",
       "Page 5: Yellow: For Infection. Use yellow when the patient’s notes list an infection.",
       "Page 6: Blue: For Mental Health. Use blue when the patient’s notes describe a mental health issue.",
       "Page 7: Green: For Disease. Use green when the patient’s notes list a disease.",
       "Page 8: Severity Scale: Find the condition’s severity in the patient’s notes. Match it to the Severity Scale to see how much of each material to add.",
    };

    private int PgNo = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowPg();
    }

    public void NxtPg()
    {
        if (PgNo < pages.Length - 1)
        {
            PgNo++;
            ShowPg();
        }
    }

    public void PrevPg()
    {
        if (PgNo > 0)
        {
            PgNo--;
            ShowPg();
        }
    }
    void ShowPg()
    {
        if (text != null && pages.Length > 0)
        {
            text.text = pages[PgNo];
        }
    }
    void ToggleBook()
    {
        isBookOpen = !isBookOpen;
        book.SetActive(isBookOpen);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleBook();
        }

        if (!isBookOpen)
            return;

        if (Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D))
        {
            NxtPg();
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))
        {
            PrevPg();
        }
    }
}
