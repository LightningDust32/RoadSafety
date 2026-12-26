using UnityEngine;


public static class SlidingLevelSettings
{
    public static int Mode { get; private set; }

    public static int CustomSpeed { get; private set; } = 20;

    public static bool PedestrianEnabled { get; private set; }
    public static bool FogEnabled { get; private set; }
    public static bool RainEnabled { get; private set; }

    public static void SetMode(int mode)
    {
        Mode = mode;
    }

    public static void SetCustomSpeed(int speed)
    {
        CustomSpeed = speed;
    }

    public static void TogglePedestrian()
    {
        PedestrianEnabled = !PedestrianEnabled;
    }

    public static void ToggleFog()
    {
        FogEnabled = !FogEnabled;
    }

    public static void ToggleRain()
    {
        RainEnabled = !RainEnabled;
    }

    public static void ResetCustomSettings()
    {
        CustomSpeed = 20;
        PedestrianEnabled = false;
        FogEnabled = false;
        RainEnabled = false;
    }
}