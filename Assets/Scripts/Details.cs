using UnityEngine;

public class Details : MonoBehaviour
{
    [SerializeField] GameObject distraction;
    [SerializeField] GameObject target;
    [SerializeField] GameObject colourObject;
    [SerializeField] Material backgroundColour;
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

        // Fade colour object from one to another background blue down to zero, then green up to 100 fades between magenta to red to orange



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
