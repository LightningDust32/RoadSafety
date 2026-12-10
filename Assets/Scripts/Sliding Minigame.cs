using UnityEngine;

public class SlidingMinigame : Minigame
{
    [Header("Sliding Movement")]
    [SerializeField] private Transform slidingObject;
    [SerializeField] private Vector3 slideDirection = Vector3.forward;
    [SerializeField] private float startingSpeed = 10f;
    [SerializeField] private float stoppingSpeed = 0f;
    [SerializeField] private float momentum = 2f;

    [SerializeField] private GameObject targetZone;


    private float currentSpeed;
    private float timer = 0f;
    private bool isBraking = false;
    private bool isStopped = false;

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
        if (isBraking)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, stoppingSpeed, momentum * Time.deltaTime);
        }

        slidingObject.Translate(slideDirection.normalized * currentSpeed * Time.deltaTime, Space.World);

        if (isBraking && currentSpeed <= stoppingSpeed)
        {
            currentSpeed = stoppingSpeed;
            StopSliding();
        }
    }

    protected override void OnInteract()
    {
        if (isBraking)
            return;

        isBraking = true;
    }

    private void StopSliding()
    {
        isStopped = true;
        CompleteMinigame();
    }


    public override void Initialise()
    {
        base.Initialise();

        currentSpeed = startingSpeed;
        timer = 0f;
        isBraking = false;
        isStopped = false;
    }

    public override void ResetMinigame()
    {
        base.ResetMinigame();

        currentSpeed = startingSpeed;
        timer = 0f;
        isBraking = false;
        isStopped = false;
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

    public bool StoppedInTime()
    {
        return timer <= duration;
    }
}
