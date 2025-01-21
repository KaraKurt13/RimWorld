using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain.Navigation
{
    public class Node
    {
        public Vector2 Position;

        public bool IsWalkable; // Later replace with some enum (for doors, portals, etc.)

        public float GCost;

        public float HCost;

        public float FCost => GCost + HCost;
        
        public Node Parent;

        public List<Node> Neighbors;

        public Node(Vector2 position, bool isWalkable)
        {
            Position = position;
            IsWalkable = isWalkable;
        }

        public void InitializeNeighbors(NavigationGrid grid, int x, int y)
        {
            Neighbors = new();
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    int checkX = x + dx;
                    int checkY = y + dy;

                    if (grid.GetNode(checkX, checkY) != null)
                    {
                        Neighbors.Add(grid.GetNode(checkX, checkY));
                    }
                }
            }
        }

    }
}