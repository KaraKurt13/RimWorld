using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Terrain.Navigation
{
    public class NavigationManager : MonoBehaviour
    {
        public static NavigationManager Instance;

        private NavigationGrid _grid;

        public void Initialize(NavigationGrid grid)
        {
            Instance = this;
            _grid = grid;
        }

        public void UpdateNode(int x, int y, bool isWalkable)
        {
            _grid.GetNode(x,y).IsWalkable = isWalkable;
        }

        public List<Vector2> FindPath(Vector2 startWorldPos, Vector2 targetWorldPos)
        {
            Node startNode = _grid.GetNodeAtWorldPosition(startWorldPos);
            Node targetNode = _grid.GetNodeAtWorldPosition(targetWorldPos);

            if (!targetNode.IsWalkable) return null;

            List<Node> openSet = new List<Node>();
            HashSet<Node> closedSet = new HashSet<Node>();

            openSet.Add(startNode);

            while (openSet.Count > 0)
            {
                Node currentNode = openSet[0];
                for (int i = 1; i < openSet.Count; i++)
                {
                    if (openSet[i].FCost < currentNode.FCost ||
                        (openSet[i].FCost == currentNode.FCost && openSet[i].HCost < currentNode.HCost))
                    {
                        currentNode = openSet[i];
                    }
                }

                openSet.Remove(currentNode);
                closedSet.Add(currentNode);

                if (currentNode == targetNode)
                {
                    return RetracePath(startNode, targetNode);
                }

                foreach (Node neighbor in currentNode.Neighbors)
                {
                    if (!neighbor.IsWalkable || closedSet.Contains(neighbor)) continue;

                    float newCostToNeighbor = currentNode.GCost + Vector2.Distance(currentNode.Position, neighbor.Position);
                    if (newCostToNeighbor < neighbor.GCost || !openSet.Contains(neighbor))
                    {
                        neighbor.GCost = newCostToNeighbor;
                        neighbor.HCost = Vector2.Distance(neighbor.Position, targetNode.Position);
                        neighbor.Parent = currentNode;

                        if (!openSet.Contains(neighbor))
                        {
                            openSet.Add(neighbor);
                        }
                    }
                }
            }

            return null; // ѕуть не найден
        }

        private List<Vector2> RetracePath(Node startNode, Node endNode)
        {
            List<Vector2> path = new List<Vector2>();
            Node currentNode = endNode;

            while (currentNode != startNode)
            {
                path.Add(currentNode.Position);
                currentNode = currentNode.Parent;
            }
            path.Reverse();
            return path;
        }
    }
}
