using UnityEngine;

public class Details : MonoBehaviour
{
    [SerializeField] GameObject distracton;
    [SerializeField] GameObject target;
    [SerializeField] GameObject colourObject;
    [SerializeField] GameObject otherObject;

    bool distractionActive = false;
    bool colourActive = false;
    bool otherActive = false;

    private void Update()
    {
        MoveDistraction();
        ColourShift();
        OtherChange();
    }

    private void MoveDistraction()
    {
        if(!distractionActive)
        {
            return;
        }

        // Move distraction towards target
    }

    private void ColourShift()
    {
        if (!colourActive)
        {
            return;
        }

        // Fade colour object from one to another
    }

    private void OtherChange()
    {
        if (!otherActive)
        {
            return;
        }

        // Space for another background change
    }

    public void ActivateDistraction()
    {
        distractionActive = true;
    }
    public void ActivateColour()
    {
        colourActive = true;
    }

    public void ActivateOther()
    {
        otherActive = true;
    }

    public bool GetDistractionActive()
    {
        return distractionActive;
    }

    public bool GetOtherActive()
    {
        return otherActive;
    }
}
