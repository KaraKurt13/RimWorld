using Assets.Scripts.Objects.Properties;
using System;
using System.Collections;
using System.Dynamic;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Newtonsoft.Json;
using Assets.Scripts.Objects.Infrastructure;

namespace Assets.Scripts.Objects
{
    public abstract class Thing: MonoBehaviour
    {
        public Engine Engine;

        public int Width { get; set; }

        public int Height { get; set; }

        public Vector2 Center;

        public string Name;

        //public abstract IThingType Type { get; }

        public Property Property { get; set; }

        public Dictionary<string, Sprite> AltStateSprites { get; set; } = new();

        public ThingOrientation Orientation { get; set; }

        public List<Tile> Tiles { get; set; } = new();

        public float Durability { get; set; }

        public SpriteRenderer Renderer;

        public BoxCollider2D Collider, TriggerCollider;

        public bool IsSelected { get; set; } = false;

        public abstract ThingCategoryEnum ThingCategory { get; }

        public virtual void Destroy()
        {
            foreach (var tile in Tiles)
            {
                tile.Building = null;
                if (ThingCategory == ThingCategoryEnum.Wall) Engine.CurrentWorld.DestroyWallObject(tile);
            }

            if (Collider != null) Collider.enabled = false;
            if (TriggerCollider != null) TriggerCollider.enabled = false;
            Engine.InterfaceController.NotifyChange();
            Destroy(this.gameObject);
        }

        public bool IsVisible()
        {
            return Tiles.Any(t => t.Visibility == TileVisibility.Visible);
        }

        public PowerNetwork GetConnectedNetwork()
        {
            return Tiles.Select(t => t?.Wire.RelatedNetwork).Distinct().SingleOrDefault();
        }
    }
    /*
    public class Thing : MonoBehaviour
    {
        public Engine Engine;

        public BuildingType Type;

        public Vector2 Center;

        public SpriteRenderer Renderer;

        public BoxCollider2D Collider, TriggerCollider;

        public Dictionary<string, Sprite> AltStateSprites = new();

        public ThingOrientation Orientation;

        public Property Property { get; set; }

        public List<Tile> Tiles = new List<Tile>();

        public string Name { get; set; }

        public virtual ThingCategoryEnum ThingCategory => Type.ThingCategory;

        public virtual int Width => Type.Width;

        public virtual int Height => Type.Height;

        public float Durability { get; protected set; }

        public GameObject CollidersContainer;

        public bool IsSelected { get; set; }

        private void Start()
        {
            Renderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            Property?.Tick();
        }

        public void InitProperties()
        {
            if (Type.PropertyType == PropertyEnum.None) return;

            dynamic parameters = new ExpandoObject();
            Property = (Property)Activator.CreateInstance(DataLibrary.PropertyTypes[Type.PropertyType], new object[] { null, this });
            try
            {
                var paramet = (object)Type.PropertyParameters;
                if (paramet != null)
                {
                    string par = JsonConvert.SerializeObject(paramet);
                    parameters = JsonConvert.DeserializeObject<ExpandoObject>(par);
                    JsonDataReader.InitObjectProperties(parameters as ExpandoObject, Property);
                }
                else
                {
                    Debug.LogWarning("Type.PropertyParameters is null.");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Exception occurred: {ex.Message}\nStackTrace: {ex.StackTrace}");
            }
            Property.Init();

            if (Property is IPowerDevice)
            {
                foreach (var tile in Tiles)
                {
                    if (tile.Wire != null)
                    {
                        tile.Wire.IsDestructible = false;
                        continue;
                    }
                    Engine.CreateWire(tile, false);
                }
            }
        }

        public virtual void Destroy()
        {
            foreach (var tile in Tiles)
            {
                tile.Thing = null;
                if (ThingCategory == ThingCategoryEnum.Wall) Engine.CurrentWorld.DestroyWallObject(tile);
                if (Property is IPowerDevice)
                {
                    tile.Wire.Destroy();
                }
                if (Type.IsRoomBoundary) tile.UpdateTileDueToObject();
            }
            
            if (Collider != null) Collider.enabled = false;
            if (TriggerCollider != null) TriggerCollider.enabled = false;
            if (IsSelected) Engine.InterfaceController.SelectionInterface.SelectionBox.gameObject.SetActive(false);
            Property?.OnDestroy();
            Engine.InterfaceController.NotifyChange();
            Destroy(this.gameObject);
        }

        public bool IsVisible()
        {
            return Tiles.Any(t => t.Visibility == TileVisibility.Visible);
        }

        public PowerNetwork GetConnectedNetwork()
        {
            return Tiles.Select(t => t?.Wire.RelatedNetwork).Distinct().SingleOrDefault();
        }
    }*/
}