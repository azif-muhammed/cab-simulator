using NUnit.Framework.Interfaces;
using UnityEngine;

public class minimapdestnation : MonoBehaviour
{
    public Camera minimapCamera;
    public Transform destination;
    public RectTransform destinationIcon;
    public RectTransform border;
    public float dis;
    public Transform taxi;

    void Update()
    {
        if (destination == null)
        {
            destinationIcon.gameObject.SetActive(false);
            return;
        }
        else
        {
            destinationIcon.gameObject.SetActive (true);
        }
            Vector3 viewportPos = minimapCamera.WorldToViewportPoint(destination.position);
        /*Debug.Log(viewportPos);*/
        Vector2 pos = new Vector2(viewportPos.x - 0.5f, viewportPos.y - 0.5f);
       pos=new Vector2(pos.x*border.rect.width, pos.y*border.rect.height); 
        float radius=(border.rect.width-destinationIcon.rect.width)*0.5f+dis;
      /*  Debug.Log("Border Width: " + border.rect.width);
        Debug.Log("Icon Width: " + destinationIcon.rect.width);
        Debug.Log("Pos: " + pos);
        Debug.Log("Radius: " + radius);*/

        if (pos.magnitude > radius)
        {
            pos = pos.normalized * radius;

        }
        destinationIcon.anchoredPosition = pos;
        destinationIcon.localRotation = Quaternion.Euler(0, 0, -taxi.eulerAngles.y);
    }
}
