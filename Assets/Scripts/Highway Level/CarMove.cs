
using UnityEngine;

public class CarMove : MonoBehaviour
{
    public float speed = 5f;
    public float direction = 1f;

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
