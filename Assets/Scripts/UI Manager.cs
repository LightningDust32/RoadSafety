using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] string fact;
    [SerializeField] TMP_Text textbox;
    [SerializeField] TMP_Text resultBox;
    [SerializeField] GameObject endScreen;

    public static UIManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowEndScreen()
    {
        Time.timeScale = 0f;

        textbox.text = fact;
        endScreen.SetActive(true);
    }

    public void ShowEndScreen(int results)
    {
        Time.timeScale = 0f;

        textbox.text = fact;
        endScreen.SetActive(true);

        resultBox.text = "You counted: " + results + " jumps.";
    }
}
