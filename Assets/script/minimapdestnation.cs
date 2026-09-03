using NUnit.Framework.Interfaces;
using UnityEngine;

public class minimapdestnation : MonoBehaviour
{
    public Camera minimapCamera;
    public Transform destination,fuelpumb;
    public RectTransform destinationIcon,fuelpumbicon;
    public RectTransform border;
    public float dis;
    public Transform taxi;

     void Start()
    {
       
    }
    void Update()
    {
        if (gamemaanager.instance.isTrip)
        {
            fuelpumbicon.gameObject.SetActive(false);
        }
        else
        {
            fuelpumbicon.gameObject.SetActive(true);
        }

        if (taxi == null)
        {
            taxi = gamemaanager.instance.currennttaxi.transform;
        }
        if (destination == null)
        {
            destinationIcon.gameObject.SetActive(false);
            
            
        }
        else
        {
            destinationIcon.gameObject.SetActive (true);
            Vector3 viewportPos = minimapCamera.WorldToViewportPoint(destination.position);

            Vector2 pos = new Vector2(viewportPos.x - 0.5f, viewportPos.y - 0.5f);
            pos = new Vector2(pos.x * border.rect.width, pos.y * border.rect.height);

            float radius = (border.rect.width - destinationIcon.rect.width) * 0.5f + dis;
        //    Debug.Log("radius :" + radius);

            if (pos.magnitude > radius)
            {
                pos = pos.normalized * radius;
            }

            destinationIcon.anchoredPosition = pos;
            destinationIcon.localRotation = Quaternion.Euler(0, 0, -taxi.eulerAngles.y);
        }
       
/*            Vector3 viewportPos = minimapCamera.WorldToViewportPoint(destination.position);
        *//*Debug.Log(viewportPos);*//*
        Vector2 pos = new Vector2(viewportPos.x - 0.5f, viewportPos.y - 0.5f);
       pos=new Vector2(pos.x*border.rect.width, pos.y*border.rect.height); 
        float radius=(border.rect.width-destinationIcon.rect.width)*0.5f+dis;
      *//*  Debug.Log("Border Width: " + border.rect.width);
        Debug.Log("Icon Width: " + destinationIcon.rect.width);
        Debug.Log("Pos: " + pos);
        Debug.Log("Radius: " + radius);*//*

        if (pos.magnitude > radius)
        {
            pos = pos.normalized * radius;

        }
        destinationIcon.anchoredPosition = pos;
        destinationIcon.localRotation = Quaternion.Euler(0, 0, -taxi.eulerAngles.y);
*/
        if (fuelpumb != null)
        {
            Vector3 fuelViewportPos = minimapCamera.WorldToViewportPoint(fuelpumb.position);
          /*  Debug.Log("Fuel World Position: " + fuelpumb.position);
            Debug.Log("Fuel Viewport Position: " + fuelViewportPos);*/

            Vector2 fuelPos = new Vector2(
                fuelViewportPos.x - 0.5f,
                fuelViewportPos.y - 0.5f
            );

            fuelPos = new Vector2(
                fuelPos.x * border.rect.width,
                fuelPos.y * border.rect.height
            );

            float fuelRadius = (border.rect.width - fuelpumbicon.rect.width) * 0.5f + dis;
          /*  Debug.Log("Border Width = " + border.rect.width);
            Debug.Log("Border Height = " + border.rect.height);
            Debug.Log("Fuel Radius = " + fuelRadius);*/

            if (fuelPos.magnitude > fuelRadius)
            {
                fuelPos = fuelPos.normalized * fuelRadius;
            }
         //   Debug.Log("Fuel UI Position = " + fuelPos);
            fuelpumbicon.anchoredPosition = fuelPos;
            fuelpumbicon.localRotation = Quaternion.Euler(0, 0, -taxi.eulerAngles.y);



         

        }
    }
}
