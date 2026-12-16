using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] string question;
    [SerializeField] string lesson;

    [SerializeField] TMP_Text textbox;
    [SerializeField] TMP_Text resultBox;
    [SerializeField] TMP_Text lessonBox;
    [SerializeField] GameObject startScreen;
    [SerializeField] GameObject endScreen;
    [SerializeField] GameObject questionScreen;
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

    public void StartGame()
    {
        startScreen.SetActive(false);

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (endScreen.activeInHierarchy)
        {
            timer += 1 * Time.deltaTime;

            if (timer >= delay && questionScreen.activeInHierarchy == false)
            {
                questionScreen.SetActive(true);
            }
        }
    }

    public void ShowEndScreen()
    {
        Time.timeScale = 0f;

        textbox.text = question;
        endScreen.SetActive(true);
    }

    public void ShowEndScreen(int results)
    {
        textbox.text = question;
        endScreen.SetActive(true);

        resultBox.text = "You counted: " + results + " jumps.";
    }

    public void ShowLearningScreen()
    {
        endScreen.SetActive(false);
        lessonScreen.SetActive(true);

        lessonBox.text = lesson;
    }

    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ShowSlidingResults(float score, SlidingMinigame.StoppingResult result)
    {
        Time.timeScale = 0f;

        textbox.text = question;

        switch (result)
        {
            case SlidingMinigame.StoppingResult.InZone:
                resultBox.text = $"Perfect stop!\nYou stopped inside the target zone.\nScore: {score:0}/100";
                break;

            case SlidingMinigame.StoppingResult.BeforeZone:
                resultBox.text = $"You stopped before the target zone.\nScore: {score:0}/100";
                break;

            case SlidingMinigame.StoppingResult.PastZone:
                resultBox.text = $"You stopped past the target zone.\nScore: {score:0}/100";
                break;

            case SlidingMinigame.StoppingResult.TooEarly:
                resultBox.text = "You stopped too early!\nScore: 0/100";
                break;

            case SlidingMinigame.StoppingResult.TooLate:
                resultBox.text = "You stopped too late!\nScore: 0/100";
                break;

            case SlidingMinigame.StoppingResult.HitObstacle:
                resultBox.text = "Collision!\nYou hit a pedestrian or road hazard.\nScore: 0/100";
                break;
        }

        endScreen.SetActive(true);
        timer = 0f;
    }

    public void SetLesson(string newLesson)
    {
        lesson = newLesson;
    }
}
