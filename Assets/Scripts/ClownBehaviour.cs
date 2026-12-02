using System.Collections;
using UnityEngine;

public class ClownBehaviour : MonoBehaviour
{


    private enum State
    {
        Wandering,
        Jumping
    }

    private State currentState = State.Wandering;

    private Wander wander;

    [SerializeField] private int minWanderTime;
    [SerializeField] private int maxWanderTime;

    [SerializeField] private float jumpHeight;
    [SerializeField] private float jumpTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wander = GetComponent<Wander>();

        StartCoroutine(Behaviour());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Behaviour()
    {
        yield return new WaitForSeconds(Random.Range(minWanderTime, maxWanderTime));

        if (currentState == State.Wandering)
        {
            currentState = State.Jumping;

            wander.StopMoving();

            yield return StartCoroutine(Jump());

            wander.ResumeMoving();

            currentState = State.Wandering;
        }
        StartCoroutine(Behaviour());
    }


    IEnumerator Jump()
    {
        Vector3 start = transform.position;
        Vector3 end = start + Vector3.up * jumpHeight;

        float time = 0f;

        while (time < jumpTime)
        {
            transform.position = Vector3.Lerp(start, end, time / jumpTime);

            time += Time.deltaTime;
            yield return null;
        }

        transform.position = end;

        time = 0f;



        while (time < jumpTime)
        {
            transform.position = Vector3.Lerp(end, start, time / jumpTime);

            time += Time.deltaTime;
            yield return null;
        }
        transform.position = start;
    }
}
