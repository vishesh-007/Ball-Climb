using UnityEngine;
using System.Collections.Generic;

public class WoodSpawner : MonoBehaviour
{
    [Header("Wood Prefabs")]
    public GameObject[] woodPrefabs;

    [Header("Spawn Area (World Units)")]
    public float minX = -4f;
    public float maxX = 4f;

    [Header("Vertical Spacing")]
    public float verticalGap = 4.5f;
    public float randomExtraGap = 1.5f;
    public float minGap = 3.5f;

    [Header("Horizontal Spacing")]
    public float minHorizontalGap = 4f;

    [Header("Cleanup")]
    public float deleteOffset = 0.2f;

    [Header("Start Wood Settings")]
    public bool useCustomFirstPosition = true;
    public Vector2 firstWoodPosition = new Vector2(0f, -3f);
    

    private Camera cam;
    private float highestY;
    private float lastX;
    private readonly List<GameObject> activePlatforms = new List<GameObject>();


    void Start()
    {
        cam = Camera.main;

        
        SpawnFirstWood();

        
        GenerateInitialPlatforms();
    }


    void SpawnFirstWood()
    {

        int index = Random.Range(0, woodPrefabs.Length);

        float x = Random.Range(minX, maxX);
        float y = transform.position.y;


        GameObject wood = Instantiate(woodPrefabs[index]);
        wood.transform.position = new Vector3(x, y, 0f);
        wood.tag = "Wood";

        if (!wood.TryGetComponent<MovementManager>(out _))
            wood.AddComponent<MovementManager>();

        if (!wood.TryGetComponent<WoodState>(out _))
            wood.AddComponent<WoodState>();

        activePlatforms.Add(wood);

        highestY = y;
        lastX = x;

    }


    void Update()
    {
        float camTop = cam.transform.position.y + cam.orthographicSize;

        while (highestY < camTop + verticalGap * 3f)
        {
            SpawnWood();
        }

        CleanupPlatforms();
    }


    void GenerateInitialPlatforms()
    {
        for (int i = 0; i < 3; i++)
            SpawnWood();
    }


    void SpawnWood()
    {
        float gap = verticalGap + Random.Range(0f, randomExtraGap);
        gap = Mathf.Max(gap, minGap);
        highestY += gap;

        float x = Random.Range(minX, maxX);
        int safety = 0;

        while (Mathf.Abs(x - lastX) < minHorizontalGap && safety < 12)
        {
            x = Random.Range(minX, maxX);
            safety++;
        }

        lastX = x;

        int index = Random.Range(0, woodPrefabs.Length);
        GameObject wood = Instantiate(woodPrefabs[index]);
        wood.transform.position = new Vector3(x, highestY, 0f);
        wood.tag = "Wood";

        if (!wood.TryGetComponent<MovementManager>(out _))
            wood.AddComponent<MovementManager>();

        if (!wood.TryGetComponent<WoodState>(out _))
            wood.AddComponent<WoodState>();

        activePlatforms.Add(wood);
    }


    void CleanupPlatforms()
    {
        float camBottom = cam.transform.position.y - cam.orthographicSize - deleteOffset;

        for (int i = activePlatforms.Count - 1; i >= 0; i--)
        {
            if (activePlatforms[i] == null) { activePlatforms.RemoveAt(i); continue; }

            if (activePlatforms[i].transform.position.y < camBottom)
            {
                Destroy(activePlatforms[i]);
                activePlatforms.RemoveAt(i);
            }
        }
    }
}

