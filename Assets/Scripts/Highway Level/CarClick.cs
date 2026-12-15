using UnityEngine;

public class CarClick : MonoBehaviour
{
    public string carType;

    void OnMouseDown()
    {
        Debug.Log("Car Type: " + carType);
    }
}
