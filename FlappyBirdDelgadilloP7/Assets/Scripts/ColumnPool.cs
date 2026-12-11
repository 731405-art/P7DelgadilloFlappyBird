using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColumnPool : MonoBehaviour
{
    public int collumnPoolSize = 5;

    public GameObject columnPrefab;

    public float spawnRate = 4f;

    public float columnMin = -1f;

    public float columnMax = 3.5f;


    private GaneObject[] columns;

    private Vector2 objectPoolPosition = new Vector2(-15f, -25f);

    private float timeSinceLastSpawned;

    private float spawnXPosition = 10f;

    private int currentColumn = 0;


    // Start is called before the first frame update
    void Start()
    {
        columns = new GameObject[collumnPoolSize];
            for (int i = 0; i < collumnPoolSize; i++
        { 
            columns[i] = Instantiate(columnPrefab, objectPoolPosition, Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
