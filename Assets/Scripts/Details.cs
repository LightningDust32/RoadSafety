using UnityEngine;

public class Details : MonoBehaviour
{
    [Header("Distraction")]
    [SerializeField] GameObject distraction;
    [SerializeField] GameObject target;
    [SerializeField] float distractionSpeed = 2f;

    [Header("Colour Change")]
    [SerializeField] Material backgroundColour;
    float colourSpeed = 0.1f;

    [Header("Other")]
    [SerializeField] GameObject otherObject;

    bool distractionActive = false;
    bool colourActive = false;
    bool otherActive = false;

    float colourProgress = 0f;

    Color baseColour;

    private void Awake()
    {
        baseColour = backgroundColour.color;
    }

    private void Update()
    {
        MoveDistraction();
        ColourShift();
        OtherChange();
    }

    private void OnDisable()
    {
        backgroundColour.color = baseColour;
    }

    private void MoveDistraction()
    {
        if(!distractionActive)
        {
            return;
        }

        // Move distraction towards target

        distraction.transform.position = Vector3.MoveTowards(distraction.transform.position, target.transform.position, distractionSpeed * Time.deltaTime);
    }

    private void ColourShift()
    {
        if (!colourActive)
        {
            return;
        }

        // Fade colour from magenta to red to orange

        colourProgress += colourSpeed * Time.deltaTime;
        colourProgress = Mathf.Clamp01(colourProgress);

        if (colourProgress >= 1)
        {
            return;
        }

        // Magenta to red (reducing the amount of blue)
        if (colourProgress <= 0.5f)
        {
            float blue = Mathf.Lerp(1f, 0f, colourProgress * 2);

            backgroundColour.color = new Color(1f, 0f, blue);
        }
        // Red to orange (increase the amount of green)
        else
        {
            float green = Mathf.Lerp(0f, 0.5f, (colourProgress - 0.5f) * 2);

            backgroundColour.color = new Color(1f, green, 0f);
        } 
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
        Debug.Log("colourActive");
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
