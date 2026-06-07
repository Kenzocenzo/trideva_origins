using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class Level5Manager : MonoBehaviour
{
    public static Level5Manager Instance;
    public UnityEvent MichEnd;
    public GameObject wall;
    public GameObject bush;
    public GameObject river1;
    public GameObject river2;
    public GameObject grass;
    public TextMeshProUGUI flowerText;
    public Image ghost;
    private int flowersNormal=0;
    [Header("Prefab / Obiekt do klonowania")]
    public GameObject objectToDuplicate;

    [Header("Rozmiar siatki")]
    public int countX = 5;
    public int countY = 5;

    [Header("Odstępy")]
    public float spacingX = 1f;
    public float spacingY = 2f;

    private List<GameObject> spawnedObjects = new List<GameObject>();

    private string[] glitchedTabValues = { "5/6", "13/47", "67/69", "1/2","1236/3546", "0/666", "6/7", "4/5", "9/11", "1232131/4234231", "-5/12", "NaN/37", "∞/∞",  "-999/3", "3/-7", "INF/42", "42/NaN", "///","5/5" };
    private int glitchedIndex = 0;
    private void Awake()
    {
        

        Instance = this;

       
    }
    void Start()
    {
        GenerateGrid();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void getFlower()
    {
        flowersNormal++;
        if (flowersNormal == 4)
        {
            wall.SetActive(false);
            bush.SetActive(true);
        }

    }

    public void glitchedCatching()
    {
        Debug.Log("Sigma" + glitchedIndex);
        if (glitchedIndex == 19) return;
        flowerText.text = glitchedTabValues[glitchedIndex];
        glitchedIndex++;
        Color c = ghost.color;
        c.a = glitchedIndex*1f / 19f * 0.5f;
        ghost.color = c;
        if (glitchedIndex == 19)
        {
            c.a = 0;
            ghost.color = c;
             MichEnd.Invoke();
            ClearGrid();
            river1.GetComponent<SpriteRenderer>().enabled = true;
            river2.GetComponent<SpriteRenderer>().enabled = true;
            grass.GetComponent<Animator>().enabled = false;
        }
       
    }

  

    public void GenerateGrid()
    {
        if (objectToDuplicate == null)
        {
            Debug.LogWarning("Brak obiektu do kopiowania!");
            return;
        }

        ClearGrid();

        Vector3 startPos = transform.position;

        for (int x = 0; x < countX; x++)
        {
            for (int y = 0; y < countY; y++)
            {
                Vector3 pos = startPos + new Vector3(x * spacingX, y * spacingY, 0f);

                GameObject obj = Instantiate(objectToDuplicate, pos, Quaternion.identity);
                obj.transform.parent = transform;

                spawnedObjects.Add(obj);
            }
        }
    }

    public void ClearGrid()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            if (spawnedObjects[i] != null)
            {
                Destroy(spawnedObjects[i]);
            }
        }

        spawnedObjects.Clear();
    }
}
