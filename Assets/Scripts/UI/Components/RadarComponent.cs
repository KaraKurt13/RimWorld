using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class RadarComponent : ComponentBase
    {
        public RawImage Map;

        public Texture2D MapTexture;

        private List<Tile> _lastScannedTiles = new();

        public void InitRadarMap()
        {
            return;
            MapTexture = new Texture2D(WorldSettings.MapWidth, WorldSettings.MapHeight);
            foreach (var tile in Engine.CurrentWorld.GetAllTiles())
            {
                if (tile.Thing == null) continue;
                var color = tile.Thing.ThingCategory == ThingCategoryEnum.Wall ? Color.black : Color.grey;
                MapTexture.SetPixel(tile.X, tile.Y, color);
            }
            MapTexture.Apply();
            Map.texture = MapTexture;
        }

        private Coroutine _scanningCoroutine;

        public void StartScanning()
        {
            if (_scanningCoroutine != null) return;
            _scanningCoroutine = StartCoroutine(Scanning());
        }

        private IEnumerator Scanning()
        {
            var radius = 0;
            var center = Engine.CurrentWorld.GetTile(125,125);
            MapTexture = new Texture2D(WorldSettings.MapWidth, WorldSettings.MapHeight);
            while (radius <= WorldSettings.MapHeight)
            {
                var tiles = Engine.CurrentWorld.GetTilesCircle(center, radius);
                if (tiles.Count() == 0) break;
                foreach (var tile in tiles)
                {
                    var color = tile.Thing?.ThingCategory == ThingCategoryEnum.Wall ? Color.black : Color.grey;
                    MapTexture.SetPixel(tile.X, tile.Y, color);
                }

                MapTexture.Apply();
                Map.texture = MapTexture;
                yield return new WaitForSeconds(0.15f);
                radius++;
            }
            _scanningCoroutine = null;
        }

        protected override void Draw()
        {
            Map.texture = MapTexture;
        }

        protected override void Refresh()
        {
            
        }

        protected override void Undraw()
        {
            if (_scanningCoroutine == null) return;
            StopCoroutine(_scanningCoroutine);
            _scanningCoroutine = null;
        }
    }
}
