
using UnityEngine;
using System.Collections;

public class SpawnCars : MonoBehaviour
{
    [Header("Spawn Points")]
    [SerializeField] private GameObject leftSpawnPoint1;
    [SerializeField] private GameObject leftSpawnPoint2;
    [SerializeField] private GameObject rightSpawnPoint1;
    [SerializeField] private GameObject rightSpawnPoint2;

    [Header("Vehicle Prefabs")]
    [SerializeField] private GameObject car;
    [SerializeField] private GameObject truck;

    public enum CarType
    {
        normal,
        speeding,
        tailgating,
    }

    public enum CarModel
    {
        car,
        truck,
        none,
    }
    CarModel previousSpawnedLeft1 = CarModel.none;
    CarModel previousSpawnedLeft2 = CarModel.none;
    CarModel previousSpawnedRight1 = CarModel.none;
    CarModel previousSpawnedRight2 = CarModel.none;

    [Header("Car Spawn Chances")]
    [SerializeField] private float normalChance = 70f;
    [SerializeField] private float speedingChance = 20f;
    [SerializeField] private float tailgatingChance = 10f;

    [Header("Model Spawn Chances")]
    [SerializeField] private float carChance = 90f;
    [SerializeField] private float truckChance = 10f;

    [Header("Spawn Car Delays")]
    [SerializeField] private float minCarSpawnDelay = 3f;
    [SerializeField] private float maxCarSpawnDelay = 7f;

    [Header("Spawn Truck Delays")]
    [SerializeField] private float minTruckSpawnDelay = 3f;
    [SerializeField] private float maxTruckSpawnDelay = 7f;

    [Header("Car Speeds")]
    [SerializeField] private Vector2 normalSpeed = new Vector2(5f, 8f);
    [SerializeField] private Vector2 speedingSpeed = new Vector2(10f, 14f);
    [SerializeField] private Vector2 tailgatingSpeed = new Vector2(7f, 10f);

    

    void Start()
    {
        StartCoroutine(SpawnVehiclesAtPoint(leftSpawnPoint1, 1, 1));
        StartCoroutine(SpawnVehiclesAtPoint(leftSpawnPoint2, 1, 2));

        StartCoroutine(SpawnVehiclesAtPoint(rightSpawnPoint1, -1, 3));
        StartCoroutine(SpawnVehiclesAtPoint(rightSpawnPoint2, -1, 4));
    }

    IEnumerator SpawnVehiclesAtPoint(GameObject spawnPoint, int direction, int lane)
    {
        while (true)
        {
            float delay = 1;
            switch (lane)
            {
                case 1:
                    if (previousSpawnedLeft1 != CarModel.none)
                    {
                        if (previousSpawnedLeft1 == CarModel.car)
                        {
                            delay = Random.Range(minCarSpawnDelay, maxCarSpawnDelay);
                        }
                        else if (previousSpawnedLeft1 == CarModel.truck)
                        {
                            delay = Random.Range(minTruckSpawnDelay, maxTruckSpawnDelay);
                        }
                    }
                    break;
                case 2:
                    if (previousSpawnedLeft2 != CarModel.none)
                    {
                        if (previousSpawnedLeft2 == CarModel.car)
                        {
                            delay = Random.Range(minCarSpawnDelay, maxCarSpawnDelay);
                        }
                        else if (previousSpawnedLeft2 == CarModel.truck)
                        {
                            delay = Random.Range(minTruckSpawnDelay, maxTruckSpawnDelay);
                        }
                    }
                    break;
                case 3:
                    if (previousSpawnedRight1 != CarModel.none)
                    {
                        if (previousSpawnedRight1 == CarModel.car)
                        {
                            delay = Random.Range(minCarSpawnDelay, maxCarSpawnDelay);
                        }
                        else if (previousSpawnedRight1 == CarModel.truck)
                        {
                            delay = Random.Range(minTruckSpawnDelay, maxTruckSpawnDelay);
                        }
                    }
                    break;
                case 4:
                    if (previousSpawnedRight2 != CarModel.none)
                    {
                        if (previousSpawnedRight2 == CarModel.car)
                        {
                            delay = Random.Range(minCarSpawnDelay, maxCarSpawnDelay);
                        }
                        else if (previousSpawnedRight2 == CarModel.truck)
                        {
                            delay = Random.Range(minTruckSpawnDelay, maxTruckSpawnDelay);
                        }
                    }
                    break;
            }

            yield return new WaitForSeconds(delay);

            SpawnVehicle(spawnPoint, direction, lane);
        }
    }

    void SpawnVehicle(GameObject spawnPoint, int direction, int lane)
    {
        float randomTypeValue = Random.Range(0f, normalChance + speedingChance + tailgatingChance);
        float randomModelValue = Random.Range(0f, carChance + truckChance);

        CarType type;

        // pick type
        if (randomTypeValue < normalChance)
        {
            type = CarType.normal;
        }
        else if (randomTypeValue < normalChance + speedingChance)
        {
            type = CarType.speeding;
        }
        else
        {
            type = CarType.tailgating;
        }



        // pick model


        CarModel model = CarModel.none;
        if (randomModelValue < carChance)
        {
            model = CarModel.car;
        }
        else if (randomModelValue < carChance + truckChance)
        {
            model = CarModel.truck;
        }

        switch (lane)
        {
            case 1:
                previousSpawnedLeft1 = model;
                break;
            case 2:
                previousSpawnedLeft2 = model;
                break;
            case 3:
                previousSpawnedRight1 = model;
                break;
            case 4:
                previousSpawnedRight2 = model;
                break;
        }


    GameObject newCar = null;

        if (direction == 1)
        {
            if (model == CarModel.car)
            {
                newCar = Instantiate(car, spawnPoint.transform.position, Quaternion.identity);
            }
            else if (model == CarModel.truck)
            {
                newCar = Instantiate(truck, spawnPoint.transform.position, Quaternion.identity);
            }

        }
        else if (direction == -1)
        {
            if (model == CarModel.car)
            {
                newCar = Instantiate(car, spawnPoint.transform.position, Quaternion.Euler(0f, 180f, 0f));
            }
            else if (model == CarModel.truck)
            {
                newCar = Instantiate(truck, spawnPoint.transform.position, Quaternion.Euler(0f, 180f, 0f));
            }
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

