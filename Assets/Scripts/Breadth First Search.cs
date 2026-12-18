using UnityEngine;
using System.Collections.Generic;

class BreadthFristSearchNode
{
    MapGrid map_grid;

    BreadthFristSearchNode parent;

    public Vector2Int grid_pos;
    public Vector2Int player_pos;

    public List<BreadthFristSearchNode> BFS(BreadthFristSearchNode start, BreadthFristSearchNode end)
    {
        List<BreadthFristSearchNode> path = new List<BreadthFristSearchNode>();
        Queue<BreadthFristSearchNode> unvisited = new Queue<BreadthFristSearchNode>();
        List<BreadthFristSearchNode> visisted = new List<BreadthFristSearchNode>();

        unvisited.Enqueue(start);

        while (unvisited.Count > 0)
        {
            BreadthFristSearchNode current = unvisited.Dequeue();
            visisted.Add(current);

            List<BreadthFristSearchNode> neighbors = new List<BreadthFristSearchNode>();

            if (map_grid.GetTiles().ContainsKey(current.grid_pos + new Vector2Int(0, 1)))
            {
                bool exist_in_vistied = false;
                foreach (BreadthFristSearchNode curr in visisted)
                {
                    if(curr.grid_pos == current.grid_pos + new Vector2Int(0, 1))
                    {
                        exist_in_vistied = true;
                    }
                }
                if (!exist_in_vistied)
                {
                    BreadthFristSearchNode f = new();
                    f.grid_pos = current.grid_pos + new Vector2Int(0, 1);
                    unvisited.Enqueue(f);
                }
            }
            else if (map_grid.GetTiles().ContainsKey(current.grid_pos + new Vector2Int(0, -1)))
            {
                bool exist_in_vistied = false;
                foreach (BreadthFristSearchNode curr in visisted)
                {
                    if (curr.grid_pos == current.grid_pos + new Vector2Int(0, -1))
                    {
                        exist_in_vistied = true;
                    }
                }
                if (!exist_in_vistied)
                {
                    BreadthFristSearchNode f = new();
                    f.grid_pos = current.grid_pos + new Vector2Int(0, -1);
                    unvisited.Enqueue(f);
                }
            }
            else if (map_grid.GetTiles().ContainsKey(current.grid_pos + new Vector2Int(1, 0)))
            {
                bool exist_in_vistied = false;
                foreach (BreadthFristSearchNode curr in visisted)
                {
                    if (curr.grid_pos == current.grid_pos + new Vector2Int(1, 0))
                    {
                        exist_in_vistied = true;
                    }
                }
                if (!exist_in_vistied)
                {
                    BreadthFristSearchNode f = new();
                    f.grid_pos = current.grid_pos + new Vector2Int(1, 0);
                    unvisited.Enqueue(f);
                }
            }
            else if (map_grid.GetTiles().ContainsKey(current.grid_pos + new Vector2Int(-1, 0)))
            {
                bool exist_in_vistied = false;
                foreach (BreadthFristSearchNode curr in visisted)
                {
                    if (curr.grid_pos == current.grid_pos + new Vector2Int(-1, 0))
                    {
                        exist_in_vistied = true;
                    }
                }
                if (!exist_in_vistied)
                {
                    BreadthFristSearchNode f = new();
                    f.grid_pos = current.grid_pos + new Vector2Int(-1, 0);
                    unvisited.Enqueue(f);
                }
            }

            foreach (BreadthFristSearchNode node in neighbors)
            {
                if (!visisted.Contains(node))
                {
                    node.parent = current;
                    unvisited.Enqueue(node);
                }
            }
        }
        return path;
    }
}