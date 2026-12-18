using System.Collections.Generic;
using System.IO;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();
        controller.SetMoveBuffer(GetPath(ThirdPersonMovement.playerPosition));
    }

    private void Update()
    {
        controller.UpdateController();

        if (controller.moveBuffer.Count == 0 && controller.shootBuffer.Count == 0)
        {
            controller.AddShootBuffer(ThirdPersonMovement.playerPosition + new Vector3(0, -1, 0));
            controller.SetMoveBuffer(GetPath(ThirdPersonMovement.playerPosition));
        }
    }

    public List<Vector2Int> GetPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new();

        Vector2Int start = controller.GetPosition(transform.position);
        Vector2Int goal = controller.GetPosition(aGoal);

        if (!controller.IsWalkable(start) || !controller.IsWalkable(goal) || start == goal)
            return path;

        Queue<Vector2Int> unvisited = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> parents = new();

        unvisited.Enqueue(start);
        parents[start] = start;

        while (unvisited.Count > 0)
        {
            Vector2Int current = unvisited.Dequeue();
            if (current == goal) break;

            foreach (Vector2Int neighbor in controller.GetNeighbors(current)) //get 8 direction neighbors
            {
                if (parents.ContainsKey(neighbor)) continue; // already visited

                parents[neighbor] = current;
                unvisited.Enqueue(neighbor);
            }
        }

        // goal never reached
        if (!parents.ContainsKey(goal)) return path;

        // backtracking
        Vector2Int step = goal;
        while (step != start)
        {
            path.Add(step);
            step = parents[step];
        }
        path.Reverse();

        return path;
    }
}
