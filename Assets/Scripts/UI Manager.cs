using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] string fact;
    [SerializeField] TMP_Text textbox;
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
}
