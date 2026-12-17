
using UnityEngine;
using System.Collections;

public class SpawnCars : MonoBehaviour
{
    [Header("Spawn Points")]
    [SerializeField] private GameObject leftSpawnPoint1;
    [SerializeField] private GameObject leftSpawnPoint2;
    [SerializeField] private GameObject rightSpawnPoint1;
    [SerializeField] private GameObject rightSpawnPoint2;

    [Header("Car Prefab")]
    [SerializeField] private GameObject car;

    public enum CarType
    {
        normal,
        speeding,
        tailgating,
    }

    [Header("Car Spawn Chances")]
    [SerializeField] private float normalChance = 70f;
    [SerializeField] private float speedingChance = 20f;
    [SerializeField] private float tailgatingChance = 10f;

    [Header("Spawn Delays")]
    [SerializeField] private float minSpawnDelay = 3f;
    [SerializeField] private float maxSpawnDelay = 7f;

    [Header("Car Speeds")]
    [SerializeField] private Vector2 normalSpeed = new Vector2(5f, 8f);
    [SerializeField] private Vector2 speedingSpeed = new Vector2(10f, 14f);
    [SerializeField] private Vector2 tailgatingSpeed = new Vector2(7f, 10f);

    void Start()
    {
        StartCoroutine(SpawnCarsAtPoint(leftSpawnPoint1, 1));
        StartCoroutine(SpawnCarsAtPoint(leftSpawnPoint2, 1));

        StartCoroutine(SpawnCarsAtPoint(rightSpawnPoint1, -1));
        StartCoroutine(SpawnCarsAtPoint(rightSpawnPoint2, -1));
    }

    IEnumerator SpawnCarsAtPoint(GameObject spawnPoint, int direction)
    {
        while (true)
        {
            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(delay);

            SpawnCar(spawnPoint, direction);
        }
    }

    void SpawnCar(GameObject spawnPoint, int direction)
    {
        float randomValue = Random.Range(0f, normalChance + speedingChance + tailgatingChance);

        CarType type;

        if (randomValue < normalChance)
        {
            type = CarType.normal;
        }
        else if (randomValue < normalChance + speedingChance)
        {
            type = CarType.speeding;
        }
        else
        {
            type = CarType.tailgating;
        }
        GameObject newCar = null;
      //  Quaternion rotation = Quaternion.Euler(0, direction == 1 ? 0 : 180, 0);
        if (direction == 1)
        {
            newCar = Instantiate(car, spawnPoint.transform.position, Quaternion.identity);
        }
        else if (direction == -1)
        {
            newCar = Instantiate(car, spawnPoint.transform.position, Quaternion.Euler(0f, 180f, 0f));
        }


        newCar.GetComponentInChildren<CarClick>().carType = type.ToString();

        CarMove movement = newCar.GetComponent<CarMove>();

 

        if (movement != null)
        {
            movement.direction = direction;

            switch (type)
            {
                case CarType.normal:
                    movement.speed = Random.Range(normalSpeed.x, normalSpeed.y);
                    break;

                case CarType.speeding:
                    movement.speed = Random.Range(speedingSpeed.x, speedingSpeed.y);
                    break;

                case CarType.tailgating:
                    movement.speed = Random.Range(tailgatingSpeed.x, tailgatingSpeed.y);
                    break;
            }
        }

      //  Debug.Log("Spawned " + type + " car at " + spawnPoint.name);
    }
}

