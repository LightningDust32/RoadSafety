using UnityEngine;

public class CountingMinigame : Minigame
{
    private int count;
    float timer = 0;

    private void Start()
    {
        base.Initialise();
        base.StartMinigame();
    }

    protected override void OnInteract()
    {
        count = count + 1;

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

        if(timer >= duration)
        {
            CompleteMinigame();
        }
    }

    public override void CompleteMinigame()
    {
        base.CompleteMinigame();

        UIManager.instance.ShowEndScreen();
    }
}
