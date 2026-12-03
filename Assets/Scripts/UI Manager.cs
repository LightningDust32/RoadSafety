using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] string fact;
    [SerializeField] TMP_Text textbox;
    [SerializeField] TMP_Text resultBox;
    [SerializeField] GameObject endScreen;
    [SerializeField] GameObject lessonScreen;
    [SerializeField] float delay = 5f;

    public static UIManager instance;

    private float timer;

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
    private void Update()
    {
        if(endScreen.activeInHierarchy)
        {
            timer += 1 * Time.deltaTime;

            if(timer >= delay && lessonScreen.activeInHierarchy == false)
            {
                lessonScreen.SetActive(true);
            }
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
        //Time.timeScale = 0f;

        textbox.text = fact;
        endScreen.SetActive(true);

        resultBox.text = "You counted: " + results + " jumps.";
    }

    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
