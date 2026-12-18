using UnityEngine;
using System.Collections.Generic;

class BreadthFristSearchNode
{
    MapGrid map_grid;

    public Vector2Int pos;
    BreadthFristSearchNode parent;
    private int x, y;

    public List<BreadthFristSearchNode> BFS(BreadthFristSearchNode start, BreadthFristSearchNode end, BreadthFristSearchNode[,] map)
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

            if (map_grid.GetTiles().ContainsKey(current.pos + new Vector2Int(0, 1)))
            {
                bool exist_in_vistied = false;
                foreach (BreadthFristSearchNode curr in visisted)
                {
                    if(curr.pos == current.pos + new Vector2Int(0, 1))
                    {
                        exist_in_vistied = true;
                    }
                }
                if (!exist_in_vistied)
                {
                    BreadthFristSearchNode f = new();
                    f.pos = current.pos + new Vector2Int(0, 1);
                    unvisited.Enqueue(f);
                }
            }
            else if (map_grid.GetTiles().ContainsKey(current.pos + new Vector2Int(0, -1)))
            {
                bool exist_in_vistied = false;
                foreach (BreadthFristSearchNode curr in visisted)
                {
                    if (curr.pos == current.pos + new Vector2Int(0, -1))
                    {
                        exist_in_vistied = true;
                    }
                }
                if (!exist_in_vistied)
                {
                    BreadthFristSearchNode f = new();
                    f.pos = current.pos + new Vector2Int(0, -1);
                    unvisited.Enqueue(f);
                }
            }
            else if (map_grid.GetTiles().ContainsKey(current.pos + new Vector2Int(1, 0)))
            {
                bool exist_in_vistied = false;
                foreach (BreadthFristSearchNode curr in visisted)
                {
                    if (curr.pos == current.pos + new Vector2Int(1, 0))
                    {
                        exist_in_vistied = true;
                    }
                }
                if (!exist_in_vistied)
                {
                    BreadthFristSearchNode f = new();
                    f.pos = current.pos + new Vector2Int(1, 0);
                    unvisited.Enqueue(f);
                }
            }
            else if (map_grid.GetTiles().ContainsKey(current.pos + new Vector2Int(-1, 0)))
            {
                bool exist_in_vistied = false;
                foreach (BreadthFristSearchNode curr in visisted)
                {
                    if (curr.pos == current.pos + new Vector2Int(-1, 0))
                    {
                        exist_in_vistied = true;
                    }
                }
                if (!exist_in_vistied)
                {
                    BreadthFristSearchNode f = new();
                    f.pos = current.pos + new Vector2Int(-1, 0);
                    unvisited.Enqueue(f);
                }
            }

            if (current.y + 1 < map_grid.CellSize) { neighbors.Add(map[current.x, current.y + 1]); }
            if (current.y - 1 > 0) { neighbors.Add(map[current.x, current.y - 1]); }
            if (current.x + 1 < map_grid.CellSize) { neighbors.Add(map[current.x + 1, current.y]); }
            if (current.x - 1 > 0) { neighbors.Add(map[current.x - 1, current.y]); }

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

    public void Node()
    {
        BreadthFristSearchNode[,] map = new BreadthFristSearchNode[map_grid.CellSize, map_grid.CellSize];

        for (int x = 0; x < map_grid.CellSize; x++)
        {
            for (int y = 0; y < map_grid.CellSize; y++)
            {
                map[x, y] = new();
            }
        }

        BreadthFristSearchNode start = map[x, y];
        BreadthFristSearchNode end = map[x, y];

        List<BreadthFristSearchNode> path = BFS(start, end, map);
    }

}