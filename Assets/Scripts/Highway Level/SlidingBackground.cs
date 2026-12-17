using UnityEngine;
using System.Collections;

public class SlidingBackground : MonoBehaviour
{


    [Header("Spawn Points")]
    [SerializeField] private GameObject spawnPoint;

    public enum BackgroundElements
    {
        buildings,
        trees,
        none,
    }

    [Header("Background Elements Spawn Chances")]
    [SerializeField] private float buildingChance = 70f;
    [SerializeField] private float treesChance = 30f;

    [Header("Spawn Background Element Delays")]
    [SerializeField] private float minSpawnDelay = 1f;
    [SerializeField] private float maxSpawnDelay = 3f;

    [Header("Background Element Prefabs")]
    [SerializeField] private GameObject building;
    [SerializeField] private GameObject trees;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnBackgroundElementAtPoint(spawnPoint));
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    IEnumerator SpawnBackgroundElementAtPoint(GameObject spawnPoint)
    {
        while (true)
        {
            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);

            yield return new WaitForSeconds(delay);

            SpawnBackgroundElement(spawnPoint);
        }
    }

    void SpawnBackgroundElement(GameObject spawnPoint)
    {
        float randomBackgroundElementValue = Random.Range(0f, buildingChance + treesChance);

        BackgroundElements element = BackgroundElements.none;

        // pick type
        if (randomBackgroundElementValue < buildingChance)
        {
            element = BackgroundElements.buildings;
        }
        else if (randomBackgroundElementValue < buildingChance + treesChance)
        {
            element = BackgroundElements.trees;
        }

        GameObject newBackgroundElement = null;

        if (element == BackgroundElements.buildings)
        {
            newBackgroundElement = Instantiate(building, spawnPoint.transform.position, Quaternion.identity);
        }
        else if (element == BackgroundElements.trees)
        {
            newBackgroundElement = Instantiate(trees, spawnPoint.transform.position, Quaternion.identity);
        }
    }
}
