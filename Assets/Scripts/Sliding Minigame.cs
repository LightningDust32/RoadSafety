using UnityEngine;

public class SlidingMinigame : Minigame
{
    float timer = 0;

    private void Start()
    {
        base.Initialise();
        base.StartMinigame();
    }

    protected override void OnInteract()
    {

    }

    public override void ResetMinigame()
    {
        base.ResetMinigame();

    }

    private void Update()
    {
        timer = timer + 1 * Time.deltaTime;
    }

    public override void CompleteMinigame()
    {
        base.CompleteMinigame();

        UIManager.instance.ShowEndScreen();
    }

    public float GetTime()
    {
        return timer;
    }
}
