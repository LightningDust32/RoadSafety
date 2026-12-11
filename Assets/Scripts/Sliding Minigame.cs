
using UnityEngine;
using UnityEngine.InputSystem;

public class SlidingMinigame : Minigame
{
    [Header("Sliding Movement")]
    [SerializeField] private Transform slidingObject;
    [SerializeField] private Vector3 slideDirection = Vector3.forward;
    [SerializeField] private float startingSpeed = 10f;
    [SerializeField] private float brakingStrength = 2f;

    [Header("Stopping Zone")]
    [SerializeField] private Transform targetZone;
    [SerializeField] private float targetZoneLength = 2f;

    private float currentSpeed;
    private float timer = 0f;
    private bool isStopped = false;
    private bool isBreaking = false;
    private bool stoppedInZone = false;

    private void Start()
    {
        Initialise();
        StartMinigame();
    }

    private void Update()
    {
        if (!IsActive || isStopped)
        {
            return; 
        }

        timer += Time.deltaTime;

        MoveObject();
    }

    private void MoveObject()
    {
        if (isBreaking)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, brakingStrength * Time.deltaTime);
        }

        slidingObject.Translate(slideDirection.normalized * currentSpeed * Time.deltaTime, Space.World);

        // Check whether the vehicle has stopped.
        if (currentSpeed <= 0f)
        {
            currentSpeed = 0f;
            StopSliding();
        }
    }

    protected override void OnInteract()
    {
        isBreaking = true;
    }

    private void StopSliding()
    {
        isStopped = true;

        // Check whether the vehicle stopped inside the target zone.
        float distanceFromTarget = Mathf.Abs(slidingObject.position.z - targetZone.position.z);

        stoppedInZone = distanceFromTarget <= targetZoneLength / 2f;

        CompleteMinigame();
    }

    public override void Initialise()
    {
        base.Initialise();

        currentSpeed = startingSpeed;
        timer = 0f;
        isStopped = false;
        stoppedInZone = false;
    }

    public override void ResetMinigame()
    {
        base.ResetMinigame();

        currentSpeed = startingSpeed;
        timer = 0f;
        isStopped = false;
        stoppedInZone = false;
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

    public bool StoppedInZone()
    {
        return stoppedInZone;
    }

    public bool StoppedInTime()
    {
        return timer <= duration;
    }
}
