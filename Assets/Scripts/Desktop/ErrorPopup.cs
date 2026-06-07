using UnityEngine;

public class ErrorPopup : MonoBehaviour
{
    public DesktopManager gm;

    public void Close()
    {
     
        gm.CloseError();
    }
}