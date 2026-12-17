using UnityEngine;

public class PreventCrash : MonoBehaviour
{

    private CarMove carMove;
    float originalSpeed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carMove = GetComponentInParent<CarMove>();
        originalSpeed = carMove.speed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "PreventCrash" && GetComponent<CarClick>().carType != "tailgating")
        {
            carMove.speed = other.gameObject.GetComponentInParent<CarMove>().speed;
        }
        else if (other.gameObject.tag == "PreventCrashTailgate" && GetComponent<CarClick>().carType == "tailgating")
        {
            carMove.speed = other.gameObject.GetComponentInParent<CarMove>().speed;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "PreventCrash")
        {
            carMove.speed = originalSpeed;
        }
    }


}
