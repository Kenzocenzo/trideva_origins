using UnityEngine;
using UnityEngine.EventSystems;

public class OpenApp : MonoBehaviour, IPointerClickHandler
{
    public DesktopManager gm;

    private float lastClickTime;
    private float doubleClickDelay = 0.3f;

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("sex");
        if (Time.time - lastClickTime < doubleClickDelay)
        {
            gm.OpenApp();
        }

        lastClickTime = Time.time;
    }
}