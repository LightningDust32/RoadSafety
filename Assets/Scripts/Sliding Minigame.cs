
using UnityEngine;

public class SlidingMinigame : Minigame
{
    private float timer = 0f;
    private bool isStopped = false;

    private void Start()
    {
        base.Initialise();
        base.StartMinigame();
    }

    private void Update()
    {
        if (!IsActive || isStopped)
            return;

        timer += Time.deltaTime;
    }

    protected override void OnInteract()
    {
        // This will be filled when the design for this level is chosen
    }

    public void StopSliding()
    {
        if (!IsActive || isStopped)
            return;

        isStopped = true;
        CompleteMinigame();
    }

    public override void CompleteMinigame()
    {
        base.CompleteMinigame();

        UIManager.instance.ShowEndScreen();
    }

    public override void ResetMinigame()
    {
        base.ResetMinigame();

        timer = 0f;
        isStopped = false;
    }

    public float GetTime()
    {
        return timer;
    }

    public bool StoppedInTime()
    {
        return timer <= duration;
    }
}
