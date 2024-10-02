using Assets.Scripts.Objects.Properties;
using System;
using System.Collections;
using System.Dynamic;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Newtonsoft.Json;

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
            string par = JsonConvert.SerializeObject(Type.PropertyParameters);
            Property = (Property)Activator.CreateInstance(DataLibrary.PropertyTypes[Type.PropertyType], new object[] { null, this });
            if (Type.PropertyParameters != null)
            {
                parameters = JsonConvert.DeserializeObject<ExpandoObject>(par, new JsonGameConverter());
                JsonDataReader.InitObjectProperties(parameters, Property);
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
            if (Property?.Type == PropertyEnum.OxygenProducer) Engine.OxygenSystem.OxygenProducers.Remove(this);
            if (IsSelected) Engine.InterfaceController.SelectionInterface.SelectionBox.gameObject.SetActive(false);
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
}