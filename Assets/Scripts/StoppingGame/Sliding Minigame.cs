
using UnityEngine;
using TMPro;

public class SlidingMinigame : Minigame
{
    public enum StoppingResult
    {
        BeforeZone,
        InZone,
        PastZone,
        TooEarly,
        TooLate,
        HitObstacle
    }

    [Header("Vehicle Movement")]
    [SerializeField] private Transform slidingObject;
    [SerializeField] private Vector3 slideDirection = Vector3.forward;
    [SerializeField] private float startingSpeedMPH = 60f;

    [Header("Braking")]
    [SerializeField] private float gentleDeceleration = 2.2f;
    [SerializeField] private float hardDeceleration = 6.7f;
    [SerializeField] private float holdThreshold = 0.2f;

    [Header("Stopping Zone")]
    [SerializeField] private Collider targetZone;
    [SerializeField] private float maxScoringDistance = 30f;
    [SerializeField] private float autoFailDistance = 50f;

    [Header("Starting Point")]
    private Vector3 originalStart;
    private bool storedStart;

    [Header("UI")]
    [SerializeField] private TMP_Text speedText;

    [Header("Repeating Level")]
    [SerializeField] private bool isRepeating = false;

    [Header("Repeat Events")]
    [SerializeField] private int pedestrianTriggerRun = 3;
    [SerializeField, TextArea] private string pedestrianLesson;

    [Header("Unexpected Obstacle")]
    [SerializeField] private GameObject obstacle;
    [SerializeField] private float obstacleStartOffset = 5f;
    [SerializeField] private float obstacleSpeed = 3f;
    [SerializeField, Range(0.1f, 0.9f)]
    private float obstaclePosition = 0.5f;

    private Vector3 obstacleEndPosition;
    private bool obstacleActive = false;

    [Header("Fog Event")]
    [SerializeField] private int fogTriggerRun = 2;
    [SerializeField, Range(0f, 0.2f)] private float fogIntensity = 0.05f;
    [SerializeField, TextArea] private string fogLesson;

    [Header("Rain Event")]
    [SerializeField] private int rainTriggerRun = 3;
    [SerializeField, Range(0.1f, 1f)]
    private float rainGripMultiplier = 0.6f;
    [SerializeField, TextArea] private string rainLesson;
    [SerializeField] private GameObject rainEffect;

    private const float MPH_TO_METRES_PER_SECOND = 0.44704f;

    private float currentSpeed;
    private float timer;
    private float holdTimer;
    private float score;

    private bool isBraking;
    private bool isStopped;

    private StoppingResult stoppingResult;

    public float GetTime() => timer;
    public float GetScore() => score;
    public StoppingResult GetStoppingResult() => stoppingResult;

    // Custom level settings
    private bool pedestrianEnabled;
    private bool fogEnabled;
    private bool rainEnabled;

    private void Start()
    {
        LoadLevelSettings();

        originalStart = slidingObject.position;
        storedStart = true;

        Initialise();
        StartMinigame();

        CheckForRepeatEvents();
    }

    private void Update()
    {
        if (!IsActive || isStopped)
        {
            return;
        }

        timer += Time.deltaTime;

        UpdateBraking();
        MoveVehicle();
        MoveObstacle();
        UpdateSpeedDisplay();

        if (currentSpeed <= 0f)
        {
            currentSpeed = 0f;
            StopSliding();
        }
    }

    protected override void OnInteract()
    {
        if (isBraking || isStopped)
        {
            return;
        }

        isBraking = true;
        holdTimer = 0f;
    }

    private void UpdateBraking()
    {
        if (!isBraking)
            return;

        float deceleration = gentleDeceleration;

        if (IsInteractPressed)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdThreshold)
                deceleration = hardDeceleration;
        }
        else
        {
            holdTimer = 0f;
        }

        currentSpeed -= deceleration * Time.deltaTime;
        currentSpeed = Mathf.Max(currentSpeed, 0f);
    }

    private void MoveVehicle()
    {
        if (slidingObject == null)
        {
            return;
        }

        slidingObject.Translate(slideDirection.normalized * currentSpeed * Time.deltaTime, Space.World);
    }

    private void UpdateSpeedDisplay()
    {
        if (speedText == null)
        {
            return;
        }

        float speedMPH = currentSpeed / MPH_TO_METRES_PER_SECOND;
        speedText.text = $"{speedMPH:0} MPH";
    }

    private void StopSliding()
    {
        if (isStopped)
        {
            return;
        }

        isStopped = true;

        CalculateStoppingResult();
        CompleteMinigame();
    }

    private void CalculateStoppingResult()
    {
        if (targetZone == null || slidingObject == null)
        {
            stoppingResult = StoppingResult.TooLate;
            score = 0f;
            return;
        }

        Bounds zoneBounds = targetZone.bounds;
        Vector3 vehiclePosition = slidingObject.position;

        if (zoneBounds.Contains(vehiclePosition))
        {
            stoppingResult = StoppingResult.InZone;
            score = 100f;
            return;
        }

        Vector3 direction = slideDirection.normalized;
        Vector3 offset = vehiclePosition - zoneBounds.center;

        float distanceFromCentre = Vector3.Dot(offset, direction);

        float distanceOutsideZone = Vector3.Distance(vehiclePosition, zoneBounds.ClosestPoint(vehiclePosition));

        if (distanceOutsideZone >= autoFailDistance)
        {
            stoppingResult = distanceFromCentre < 0f ? StoppingResult.TooEarly : StoppingResult.TooLate;
            score = 0f;
        }
        else
        {
            stoppingResult = distanceFromCentre < 0f ? StoppingResult.BeforeZone : StoppingResult.PastZone;
            score = Mathf.Clamp01(1f - distanceOutsideZone / maxScoringDistance) * 100f;
        }
    }

    public override void Initialise()
    {
        base.Initialise();

        float startingSpeed = GetStartingSpeed();

        currentSpeed = startingSpeed * MPH_TO_METRES_PER_SECOND;

        SetStartPoint(startingSpeed);

        timer = 0f;
        holdTimer = 0f;
        score = 0f;

        isBraking = false;
        isStopped = false;

        stoppingResult = StoppingResult.InZone;
    }

    public override void ResetMinigame()
    {
        base.ResetMinigame();

        currentSpeed = GetStartingSpeed() * MPH_TO_METRES_PER_SECOND;
        timer = 0f;
        holdTimer = 0f;
        score = 0f;

        isBraking = false;
        isStopped = false;

        stoppingResult = StoppingResult.InZone;
    }

    public override void CompleteMinigame()
    {
        base.CompleteMinigame();

        UIManager.instance.ShowSlidingResults(score, stoppingResult);
    }

    public bool StoppedInTime()
    {
        return timer <= duration;
    }

    private float GetStartingSpeed()
    {
        if (!isRepeating)
        {
            return startingSpeedMPH;
        }


        int repeatCount = StoppingSceneTracker.GetRepeatCount();

        return Mathf.Min(SlidingLevelSettings.CustomSpeed + (repeatCount * 10f), 60f);
    }

    public void ActivateObstacle()
    {
        // Direction from the vehicle to the original stopping point.
        Vector3 direction = (targetZone.transform.position - slidingObject.position).normalized;

        // Calculate a direction perpendicular to the road.
        Vector3 sideDirection = Vector3.Cross(Vector3.up, direction).normalized;

        // Set the obstacle's starting and ending position dynamically.
        Vector3 centrePosition = Vector3.Lerp(slidingObject.position, targetZone.transform.position, obstaclePosition);

        obstacle.transform.position = centrePosition + sideDirection * obstacleStartOffset;
        obstacleEndPosition = centrePosition - sideDirection * obstacleStartOffset;

        // The obstacle becomes the new stopping target.
        targetZone = obstacle.GetComponent<Collider>();

        obstacleActive = true;
    }

    private void MoveObstacle()
    {
        if (!obstacleActive)
        {
            return;
        }

        obstacle.transform.position = Vector3.MoveTowards(obstacle.transform.position, obstacleEndPosition, obstacleSpeed * Time.deltaTime);

        if (obstacle.transform.position == obstacleEndPosition)
        {
            obstacleActive = false;
        }
    }

    private void ActivateFog()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = fogIntensity;

        UIManager.instance.SetLesson(fogLesson);
    }

    private void CheckForRepeatEvents()
    {
        if (!isRepeating)
            return;

        int repeatCount = StoppingSceneTracker.GetRepeatCount();

        if (pedestrianEnabled && repeatCount == pedestrianTriggerRun)
        {
            ActivateObstacle();
            UIManager.instance.SetLesson(pedestrianLesson);
        }
        else if (fogEnabled && repeatCount == fogTriggerRun)
        {
            ActivateFog();
        }
        else if (rainEnabled && repeatCount == rainTriggerRun)
        {
            ActivateRain();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        CheckObstacleCollision(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        CheckObstacleCollision(collision.collider);
    }

    private void CheckObstacleCollision(Collider other)
    {
        if (!IsActive || isStopped || !obstacleActive)
        { 
            return; 
        }

        if (other.transform == obstacle.transform || other.transform.IsChildOf(obstacle.transform))
        {
            HitObstacle();
        }
    }

    private void HitObstacle()
    {
        if (isStopped)
            return;

        isStopped = true;
        currentSpeed = 0f;
        score = 0f;
        stoppingResult = StoppingResult.HitObstacle;

        CompleteMinigame();
    }

    private void SetStartPoint(float startingSpeed)
    {
        if(!isRepeating || !storedStart)
        {
            return;
        }

        float positionRatio = startingSpeed / 60f;

        slidingObject.position = Vector3.Lerp(targetZone.transform.position, originalStart, positionRatio);
    }

    private void ActivateRain()
    {
        gentleDeceleration *= rainGripMultiplier;
        hardDeceleration *= rainGripMultiplier;

        if (rainEffect != null)
            rainEffect.SetActive(true);

        UIManager.instance.SetLesson(rainLesson);
    }

    private void LoadLevelSettings()
    {
        int mode = SlidingLevelSettings.Mode;

        isRepeating = mode != 0;

        pedestrianEnabled = false;
        fogEnabled = false;
        rainEnabled = false;

        if (mode == 1)
        {
            pedestrianEnabled = true;
            fogEnabled = true;
            rainEnabled = true;
        }
        else if (mode == 2)
        {
            pedestrianEnabled = SlidingLevelSettings.PedestrianEnabled;
            fogEnabled = SlidingLevelSettings.FogEnabled;
            rainEnabled = SlidingLevelSettings.RainEnabled;
        }
    }
}
