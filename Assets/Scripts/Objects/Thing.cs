using Assets.Scripts.Objects.Properties;
using System;
using System.Collections;
using System.Dynamic;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Assets.Scripts.Objects
{
    public class Thing : MonoBehaviour, ISelectable
    {
        public Engine Engine;

        public ThingType Type;

        public Vector2 Center;

        public SpriteRenderer Renderer;

        public BoxCollider2D Collider, TriggerCollider;

        public Dictionary<string, Sprite> AltStateSprites = new();

        public ThingOrientation Orientation;

        public Property Property { get; set; }

        public List<Tile> Tiles = new List<Tile>();

        public string Name => Type.Name;

        public virtual ThingCategoryEnum ThingCategory => Type.ThingCategory;

        public int Width => Type.Width;

        public int Height => Type.Height;

        public bool IsSelected { get; set; }

        private void Start()
        {
            Renderer = GetComponentInChildren<SpriteRenderer>();
        }

        public void InitProperties()
        {
            if (Type.PropertyType == PropertyTypeEnum.None) return;

            dynamic parameters = new ExpandoObject();
            string par = JsonConvert.SerializeObject(Type.PropertyParameters);
            Property = (Property)Activator.CreateInstance(DataLibrary.PropertyTypes[Type.PropertyType], new object[] { null, this });
            if (Type.PropertyParameters != null)
            {
                parameters = JsonConvert.DeserializeObject<ExpandoObject>(par, new JsonGameConverter());
                JsonDataReader.InitObjectProperties(parameters, Property);
            }
                
            
        }

        public virtual void Destroy()
        {
            foreach (var tile in Tiles)
            {
                tile.Thing = null;
                if (ThingCategory == ThingCategoryEnum.Wall) Engine.CurrentWorld.DestroyWallObject(tile);
                if (Type.IsRoomBoundary) tile.UpdateTileDueToObject();
            }
            
            if (Collider != null) Collider.enabled = false;
            if (TriggerCollider != null) TriggerCollider.enabled = false;
            Destroy(this.gameObject);
        }

        public bool IsVisible()
        {
            return Tiles.Any(t => t.Visibility == TileVisibility.Visible);
        }    
    }
}