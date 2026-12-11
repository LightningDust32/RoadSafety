
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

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

    [Header("UI")]
    [SerializeField] private TMP_Text speedText;

    public enum StoppingResult
    {
        BeforeZone,
        InZone,
        PastZone
    }

    private StoppingResult stoppingResult;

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
        UpdateSpeedDisplay();
    }

    private void UpdateSpeedDisplay()
    {
        speedText.text = $"{currentSpeed:0} M/S";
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

        float vehiclePosition = slidingObject.position.z;
        float zonePosition = targetZone.position.z;
        float halfZoneLength = targetZoneLength / 2f;

        if (vehiclePosition < zonePosition - halfZoneLength)
        {
            stoppingResult = StoppingResult.BeforeZone;
        }
        else if (vehiclePosition > zonePosition + halfZoneLength)
        {
            stoppingResult = StoppingResult.PastZone;
        }
        else
        {
            stoppingResult = StoppingResult.InZone;
        }

        CompleteMinigame();
    }

    public override void Initialise()
    {
        base.Initialise();

        currentSpeed = startingSpeed + StoppingSceneTracker.GetRepeatCount() * 10f;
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
        Debug.Log("Stopped in Zone: " + stoppingResult);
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

    public StoppingResult GetStoppingResult()
    {
        return stoppingResult;
    }
}
