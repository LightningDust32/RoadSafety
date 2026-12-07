using UnityEngine;
using TMPro;

public class CountingMinigame : Minigame
{
    private int count;
    float timer = 0;

    [SerializeField] private TMP_Text countText;

    [SerializeField] Details gameExtras;

    private void Start()
    {
        base.Initialise();
        base.StartMinigame();
    }

    protected override void OnInteract()
    {
        count = count + 1;

        countText.text = "Clowns Counted: " + count;

        Debug.Log("Current count: " + count);

        
    }

    public override void ResetMinigame()
    {
        base.ResetMinigame();

        count = 0;
    }

    private void Update()
    {
        timer = timer + 1 * Time.deltaTime;

        if(timer > duration / 2 && gameExtras.GetDistractionActive() == false)
        {
            gameExtras.ActivateDistraction();
            gameExtras.ActivateColour();
        }

        if(timer > duration / 1.5 && gameExtras.GetOtherActive() == false)
        {
            gameExtras.ActivateOther();
        }

        if(timer >= duration)
        {
            CompleteMinigame();
        }
    }

    public override void CompleteMinigame()
    {
        base.CompleteMinigame();

        UIManager.instance.ShowEndScreen(count);
    }

    public float GetTime()
    {
        return timer;
    }
}
