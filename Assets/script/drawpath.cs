using System.Collections.Generic;
using UnityEngine;

public class drawpath : MonoBehaviour
{
    public LineRenderer line;
    public Transform taxi;
    public Transform destination;

    private List<waypoint> path;
    private int currentIndex;

    public void DrawRoute(List<waypoint> newPath)
    {
        path = newPath;
        currentIndex = 0;
    }

    void Update()
    {
        if (path == null || path.Count == 0)
            return;

        // Remove passed waypoints
        while (currentIndex < path.Count &&
               Vector3.Distance(taxi.position, path[currentIndex].transform.position) < 2f)
        {
            currentIndex++;
        }

        // Draw remaining route
        line.positionCount = (path.Count - currentIndex) + 2;

        // First point = Taxi
        line.SetPosition(0, taxi.position);

        int index = 1;

        // Remaining waypoints
        for (int i = currentIndex; i < path.Count; i++)
        {
            line.SetPosition(index, path[i].transform.position);
            index++;
        }

        // Last point = Destination
        line.SetPosition(index, destination.position);
    }

    public void ClearRoute()
    {
        line.positionCount = 0;
        path = null;
    }

}
