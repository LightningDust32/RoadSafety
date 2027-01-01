using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject creditsScreen;
    [SerializeField] private GameObject levelScreen;

    [SerializeField] private string slidingLevelScene = "Stopping Level";
    [SerializeField] private GameObject customMenu;
    [SerializeField] private GameObject slidingScreen;

    public void SlidingLevel(int mode)
    {
        SlidingLevelSettings.SetMode(mode);

        if (mode == 2)
        {
            SlidingLevelSettings.ResetCustomSettings();

            customMenu.SetActive(true);
            return;
        }

        SceneManager.LoadScene(slidingLevelScene);
    }

    public void ToggleCustomPedestrian()
    {
        SlidingLevelSettings.TogglePedestrian();
    }

    public void ToggleCustomFog()
    {
        SlidingLevelSettings.ToggleFog();
    }

    public void ToggleCustomRain()
    {
        SlidingLevelSettings.ToggleRain();
    }

    public void ChangeCustomSpeed()
    {
        int speed = SlidingLevelSettings.CustomSpeed;

        speed += 10;

        if (speed > 60)
        { 
            speed = 20; 
        }

        Debug.Log("Speed: " + speed);
        SlidingLevelSettings.SetCustomSpeed(speed);
    }

    public void StartCustomLevel()
    {
        SceneManager.LoadScene(slidingLevelScene);
    }

    public void ShowSlideScreen()
    {
        slidingScreen.SetActive(true);
    }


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
        slidingScreen.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
