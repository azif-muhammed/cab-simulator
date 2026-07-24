using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    public List<waypoint> FindPath(waypoint start, waypoint end)
    {
        Queue<waypoint> queue = new Queue<waypoint>();
        Dictionary<waypoint, waypoint> parent = new Dictionary<waypoint , waypoint>();

        queue.Enqueue(start);
        parent[start] = null;

        while (queue.Count > 0)
        {
            waypoint current = queue.Dequeue();

            if (current == end)
                break;

            foreach (waypoint next in current.neighbours)
            {
                if (!parent.ContainsKey(next))
                {
                    parent[next] = current;
                    queue.Enqueue(next);
                }
            }
        }

        List<waypoint> path = new List<waypoint>();

        waypoint temp = end;

        while (temp != null)
        {
            path.Add(temp);
            temp = parent[temp];
        }

        path.Reverse();

        return path;
    }
}