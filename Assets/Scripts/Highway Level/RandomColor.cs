using UnityEngine;

public class RandomColor : MonoBehaviour
{
    public GameObject[] carParts;
    public Color[] colors;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Color color = colors[Random.Range(0, colors.Length)];

        for (int i = 0; i < carParts.Length; i++)
        {
            Renderer renderer = carParts[i].GetComponent<Renderer>();
            renderer.material.color = color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
