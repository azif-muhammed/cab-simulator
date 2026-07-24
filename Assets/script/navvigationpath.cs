using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(LineRenderer))]
public class navvigationpath : MonoBehaviour
{
    public Transform taxi;
    public Transform destination;

    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if (taxi == null || destination == null)
            return;

        NavMeshPath path = new NavMeshPath();

        if (NavMesh.CalculatePath(taxi.position, destination.position, NavMesh.AllAreas, path))
        {
            line.positionCount = path.corners.Length;

            for (int i = 0; i < path.corners.Length; i++)
            {
                // Raise the line slightly above the road
                line.SetPosition(i, path.corners[i] + Vector3.up * 0.5f);
            }
        }
        else
        {
            line.positionCount = 0;
        }
    }
}
