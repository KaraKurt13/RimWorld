using System.Collections;
using System.Collections.Generic;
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
            MapTexture = new Texture2D(WorldSettings.MapWidth, WorldSettings.MapHeight);
            foreach (var tile in Engine.CurrentWorld.GetAllTiles())
            {
                var color = tile.Thing.ThingCategory == ThingCategoryEnum.Wall ? Color.black : Color.grey;
                MapTexture.SetPixel(tile.X, tile.Y, color);
            }
        }

        protected override void Draw()
        {
            throw new System.NotImplementedException();
        }

        protected override void Refresh()
        {
            throw new System.NotImplementedException();
        }

        protected override void Undraw()
        {
            throw new System.NotImplementedException();
        }
    }
}
