using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject creditsScreen;
    [SerializeField] private GameObject levelScreen;

    public void LoadScene(int sceneId)
    {
        SceneManager.LoadScene(sceneId);
    }

    public void Credits()
    {
        creditsScreen.SetActive(true);
    }

    public void LevelSelect()
    {
        levelScreen.SetActive(true);
    }

    public void Back()
    {
        creditsScreen.SetActive(false);
        levelScreen.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
