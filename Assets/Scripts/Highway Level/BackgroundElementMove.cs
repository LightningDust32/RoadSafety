using UnityEngine;

public class BackgroundElementMove : MonoBehaviour
{

    public float speed = 5f;
    public float direction = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * direction * speed * Time.deltaTime, Space.World);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "DeathBarrier")
        {
            Destroy(gameObject);
        }
    }
}
