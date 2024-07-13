using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets.Scripts.Main
{
    public class VisionController : MonoBehaviour
    {
        public Engine Engine;

        public TileBase Fog, Undiscovered;

        public Tilemap FogTilemap;

        private int _visionBlockLayer;

        private WorldTile _worldTile;

        private List<Tile> _currentVisibleTiles = new();

        public void Init()
        {
            _worldTile = Engine.CurrentWorld;
            _visionBlockLayer = LayerMask.GetMask("VisionBlock");

            for (int x = 0; x < WorldSettings.MapWidth; x++)
            {
                for (int y = 0; y < WorldSettings.MapHeight; y++)
                {
                    var tilePos = new Vector3Int(x, y, 0);
                    FogTilemap.SetTile(tilePos, Undiscovered);
                    _worldTile.GetTile(x, y).SetVisibility(TileVisibility.Undiscovered);
                }
            }

            UpdatePlayerVision();
        }

        public void UpdatePlayerVision()
        {
            var player = Engine.Player;
            var visionRange = player.VisionRange;
            var currentTile = player.CurrentTile;
            var pos = currentTile.Center;
            var tilesInVisionRadius = _worldTile.GetTilesCircle(currentTile, visionRange).Where(t => t != null);
            var visibleTiles = new List<Tile>();

            foreach (var tile in tilesInVisionRadius)
            {
                var hit = Physics2D.Linecast(pos, tile.Center, _visionBlockLayer);

                if (hit.collider != null)
                {
                    //Debug.DrawLine(pos, tile.Center, Color.red, 3f);
                    if (tile.Visibility == TileVisibility.Visible)
                    {
                        tile.SetVisibility(TileVisibility.Fog);
                        FogTilemap.SetTile(new Vector3Int(tile.X, tile.Y), Fog);
                    }

                    var hitTile = _worldTile.GetTile(Vector2.MoveTowards(hit.point, pos, -0.01f));
                    if (hitTile.Visibility != TileVisibility.Visible)
                    {
                        hitTile.SetVisibility(TileVisibility.Visible);
                        visibleTiles.Add(hitTile);
                        FogTilemap.SetTile(new Vector3Int(hitTile.X, hitTile.Y), null);
                    }
                    continue;
                }
                Debug.DrawLine(pos, tile.Center, Color.green, 3f);
                tile.SetVisibility(TileVisibility.Visible);
                visibleTiles.Add(tile);
                FogTilemap.SetTile(new Vector3Int(tile.X, tile.Y), null);
            }

            foreach (var fogTile in _currentVisibleTiles.Except(visibleTiles))
            {
                fogTile.SetVisibility(TileVisibility.Fog);
                FogTilemap.SetTile(new Vector3Int(fogTile.X, fogTile.Y), Fog);
            }
            _currentVisibleTiles = visibleTiles;
        }

    }
}