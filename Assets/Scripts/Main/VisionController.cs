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

        public Tilemap FogTilemap, UndiscoveredTilemap;

        private int _visionBlockLayer;

        private WorldTile _worldTile;

        public void Init()
        {
            _worldTile = Engine.CurrentWorld;
            _visionBlockLayer = LayerMask.GetMask("VisionBlock");
            for (int i = 0; i < WorldSettings.MapWidth; i++)
            {
                for (int j = 0; j < WorldSettings.MapHeight; j++)
                {
                    var x = i;
                    var y = j;
                    var tilePos = new Vector3Int(x, y, 0);

                    FogTilemap.SetTile(tilePos, Fog);
                }
            }

            foreach (var tile in _worldTile.GetAllTiles())
            {

            }
        }

        public void UpdatePlayerVision()
        {
            var player = Engine.Player;
            var visionRange = player.VisionRange;

            foreach (var tile in Engine.CurrentWorld.GetAllTiles().Where(x => x.Visibility == TileVisibility.Visible))
            {
                tile.Visibility = TileVisibility.Fog;
                tile.UpdateVisibility();
                FogTilemap.SetTile(new Vector3Int(tile.X, tile.Y), Fog);
            }
            var currentTile = player.CurrentTile;
            var pos = currentTile.Center;
            var visionTiles = _worldTile.GetTilesCircle(currentTile, visionRange).Where(t => t != null);

            foreach (var tile in visionTiles)
            {
                var hit = Physics2D.Linecast(pos, tile.Center, _visionBlockLayer);

                if (hit.collider != null)
                {
                    tile.Visibility = TileVisibility.Fog;
                    tile.UpdateVisibility();
                    FogTilemap.SetTile(new Vector3Int(tile.X, tile.Y), Fog);

                    var hitTile = _worldTile.GetTile(Vector2.MoveTowards(hit.point, pos, -0.01f));
                    if (hitTile.Visibility != TileVisibility.Visible)
                    {
                        hitTile.Visibility = TileVisibility.Visible;
                        FogTilemap.SetTile(new Vector3Int(hitTile.X, hitTile.Y), null);
                        hitTile.UpdateVisibility();
                    }
                    continue;
                }

                tile.Visibility = TileVisibility.Visible;
                FogTilemap.SetTile(new Vector3Int(tile.X, tile.Y), null);
                tile.UpdateVisibility();
            }
        }

    }
}