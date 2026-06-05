using UnityEngine;

public class Level4Manager : MonoBehaviour
{
    public static Level4Manager Instance;
    public GameObject item1;
    public GameObject item2;
    public GameObject item3;
    public GameObject item4;
    public GameObject flower;
    public int hold=0;
    private void Awake()
    {
        

        Instance = this;

        
    }
    public void changeMap()
    {
        hold++;
        switch (hold)
        {
            case 1:
                item1.SetActive(false); 
                item2.SetActive(true);
                break;
            case 2:
                item2.SetActive(false);
                item3.SetActive(true);
                break;
            case 3:
                item3.SetActive(false);
                item4.SetActive(true);
                flower.SetActive(true);
                break;
        }

    }
}
