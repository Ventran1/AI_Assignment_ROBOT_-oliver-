using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.RuleTile.TilingRuleOutput;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;
    BreadthFristSearchNode bfs;
    MapGrid map_grid;

    private bool aggro;
    [SerializeField] private float aggro_range = 10.0f;
   
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();
        aggro = false;

        // imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        List<Vector2Int> path = GetPath(new Vector3(14, 0, -14));

        if (path.Count > 0)
        {
            // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
            // The controller will walk automatically once you add a path to it's buffer.
            controller.SetMoveBuffer(path);
        }
    }
    private void Update()
    {
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();

        ShootPlayer();
    }

    private void ShootPlayer()
    {
        if (Vector3.Distance(transform.position, ThirdPersonMovement.playerPosition) <= aggro_range)
        {
            aggro = true;
        }
        else
        {
            aggro = false;
        }

        if (aggro == true)
        {
            if (controller.moveBuffer.Count > 0) { controller.moveBuffer.Clear(); }


            if (controller.shootBuffer.Count < 1)
            {
                controller.shootBuffer.Add(ThirdPersonMovement.playerPosition + new Vector3(0, -1, 0));
            }
        }
        else
        {
            if (controller.moveBuffer.Count == 0)
            {
                controller.SetMoveBuffer(GetPath(new Vector3(14, 0, -14)));
            }
        }
    }

   /* public void MoveNorth()  The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }*/


    public List<Vector2Int> GetPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        

        // In the beginning for your djikstra you might want a start and goal position in gridspace!
        // GetPosition will return a world pos converted to gridspace
        // (it will always return the closest tile to the position you gave)

        Vector2Int start = controller.GetPosition(transform.position);
        Vector2Int goal = controller.GetPosition(aGoal);

        // you can check if a point is even walkable
        if (!controller.IsWalkable(start) || !controller.IsWalkable(goal))
        {
            return path;
        }

        // you can get the 8 neighbors of a tile
        List<Vector2Int> neighbors = controller.GetNeighbors(start);

        // This current acts as a marker for where i currently am in the algorithm
        
        Vector2Int current = start;
        
        for (int i = 0; i < neighbors.Count; i++)
        {
            // can step will see if you can actually walk to this tile FROM x to y
            // if the tile you want to walk to is too far away it won't work
            // CanStep will also do a IsWalkable check for you.
            if (controller.CanStep(current, neighbors[i]))
            {
                current = neighbors[i];
                path.Add(current);
            }
        }

        // The following code is just filling the path with more tiles going positive in x.
        // if at any point i reach a tile that i can't step on, i break the for loop.
        for (int i = 0; i < 100; i++)
        {
            if (controller.CanStep(current, current + new Vector2Int(1, 0)))
            {
                current = current + new Vector2Int(1, 0);
                path.Add(current);
            }
            else
            {
                break;
            }
        }

        // You can also try to shoot at a position! like the player >:)
        // Adding multiple at the same time means that the enemy will
        // stop moving and shoot until it's shoot buffer is empty

        // Remember! The shoot buffer is not part of the grid positions,
        // It only lives in world position.

        BreadthFristSearchNode startt = new();
        BreadthFristSearchNode endd = new();

        startt.grid_pos = current;
        endd.player_pos = controller.GetPosition(ThirdPersonMovement.playerPosition);

        List<Vector3> pathh = bfs.BFS(startt, endd);

        controller.shootBuffer.Add(ThirdPersonMovement.playerPosition + new Vector3(0, -1, 0));
        controller.moveBuffer.Add(bfs.BFS(startt, endd);

        return path;
    }
}