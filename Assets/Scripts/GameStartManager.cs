using UnityEngine;

public class GameStartManager : MonoBehaviour
{
    [SerializeField] private GameObject startScreen;

    private void Start()
    {
        Time.timeScale = 0f;

        startScreen.SetActive(true);
    }

    public void StartGame()
    {
        startScreen.SetActive(false);

        Time.timeScale = 1f;
    }
}
