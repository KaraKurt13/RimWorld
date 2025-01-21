using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Terrain.Navigation
{
    public class NavigationGrid
    {
        private Node[,] _nodes;

        private int _width, _height;

        private float _cellSize;

        public NavigationGrid(int width, int height, float cellSize)
        {
            _width = width;
            _height = height;
            _cellSize = cellSize;
            _nodes = new Node[width, height];
            var map = Find.CurrentWorld;
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var pos = map.GetTile(x, y).Center;
                    _nodes[x, y] = new Node(pos, true);
                }
            }

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    _nodes[x, y].InitializeNeighbors(this, x, y);
                }
            }
        }

        public Node GetNode(int x, int y)
        {
            if (x >= _width || x < 0 || y >= _height || y < 0) return null;
            return _nodes[x, y];
        }

        public Node GetNodeAtWorldPosition(Vector2 worldPosition)
        {
            int x = Mathf.FloorToInt(worldPosition.x / _cellSize);
            int y = Mathf.FloorToInt(worldPosition.y / _cellSize);
            return _nodes[x, y];
        }
    }
}