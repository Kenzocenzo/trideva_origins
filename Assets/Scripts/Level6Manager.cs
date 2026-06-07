using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Level6Manager : MonoBehaviour
{
    public static Level6Manager Instance;
    public UnityEvent MichEnd;
    public GameObject pentagram;
    public GameObject sign1;
    public GameObject sign2;
    public GameObject shadow;
    public GameObject bodyParts;
    public GameObject walls;
    public UnityEvent mich;
    private int howManyPutted=0;
    private void Awake()
    {


        Instance = this;


    }

    public void activateRitual()
    {
       
        pentagram.SetActive(true);
        sign1.SetActive(true);
    }

    public void ritualQuest()
    {
        bodyParts.SetActive(true);
    }

    public void activateSign1()
    {
        shadow.SetActive(false);
        ritualQuest();
    }
    public void activateSign2()
    {
        walls.SetActive(false);
        mich.Invoke();
        sign2.SetActive(false);
    }

    public void onBodyPut()
    {
        howManyPutted++;
        if (howManyPutted == 5)
        {
            sign1.SetActive(false);
            sign2.SetActive(true);
        }
    
    }

    
}
