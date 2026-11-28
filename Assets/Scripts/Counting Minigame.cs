
using UnityEngine;

public class CountingMinigame : Minigame
{
    private int count;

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
}
