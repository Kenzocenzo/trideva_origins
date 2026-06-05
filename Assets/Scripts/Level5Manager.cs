using UnityEngine;
using UnityEngine.Events;

public class Level5Manager : MonoBehaviour
{
    public static Level5Manager Instance;
    public UnityEvent MichEnd;
    public GameObject wall;
    public GameObject bush;
    private int flowersNormal=0;
    private void Awake()
    {
        

        Instance = this;

       
    }
    void Start()
    {
        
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
        MichEnd.Invoke();
    }
}
