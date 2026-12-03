using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Minigame : MonoBehaviour
{
    private InputSystem_Actions inputActions;

    public bool IsActive { get; private set; }
    public bool IsComplete { get; private set; }

    [SerializeField] public float duration;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();

        if(inputActions == null )
        {
            Debug.LogWarning("Input actions not found");
        }
    }

    protected virtual void OnEnable()
    {
        if(inputActions  != null)
        {
            inputActions.Enable();
            inputActions.Player.Interact.performed += Interact;
        }

    }

    protected virtual void OnDisable()
    {
        if (inputActions != null)
        {
            inputActions.Disable();
            inputActions.Player.Interact.performed -= Interact;
        }
    }

    private void OnDestroy()
    {
        inputActions.Dispose();
    }

    // Shared input callback
    private void Interact(InputAction.CallbackContext context)
    {
        Debug.Log("Interact: entered the function");

        if (!context.performed)
        {
            Debug.Log("Interact: context not performed");
            return;
        }

        if (!IsActive || IsComplete)
        {
            Debug.Log("Interact: Either Not active, or already complete");
            return; 
        }

        Debug.Log("Interact: passed the return checks");

        OnInteract();
    }

    // Override in individual minigames
    protected virtual void OnInteract()
    {
    }

    // Minigame lifecycle
    public virtual void Initialise()
    {
        IsActive = false;
        IsComplete = false;
    }

    public virtual void StartMinigame()
    {
        IsActive = true;

        Debug.Log("Minigame Active");
    }

    public virtual void EndMinigame()
    {
        IsActive = false;
    }

    public virtual void CompleteMinigame()
    {
        IsActive = false;
        IsComplete = true;
    }

    public virtual void ResetMinigame()
    {
        IsActive = false;
        IsComplete = false;
    }

    public float GetDuration()
    {
        return duration;
    }
}
