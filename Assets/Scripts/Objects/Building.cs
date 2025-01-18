using Assets.Scripts.Objects.Infrastructure;
using Assets.Scripts.Objects.Properties;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class Building : TypedThing<BuildingType>
    {
        public override ThingCategoryEnum ThingCategory => ThingCategoryEnum.Building;

        public GameObject CollidersContainer;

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
            if (SpecificType.PropertyType == PropertyEnum.None) return;

            dynamic parameters = new ExpandoObject();
            Property = (Property)Activator.CreateInstance(DataLibrary.PropertyTypes[SpecificType.PropertyType], new object[] { null, this });
            try
            {
                var paramet = (object)SpecificType.PropertyParameters;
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

        public override void Destroy()
        {
            foreach (var tile in Tiles)
            {
                tile.Building = null;
                if (ThingCategory == ThingCategoryEnum.Wall) Engine.CurrentWorld.DestroyWallObject(tile);
                if (Property is IPowerDevice)
                {
                    tile.Wire.Destroy();
                }
                if (SpecificType.IsRoomBoundary) tile.UpdateTileDueToObject();
            }

            if (Collider != null) Collider.enabled = false;
            if (TriggerCollider != null) TriggerCollider.enabled = false;
            if (IsSelected) Engine.InterfaceController.SelectionInterface.SelectionBox.gameObject.SetActive(false);
            Property?.OnDestroy();
            Engine.InterfaceController.NotifyChange();
            Destroy(this.gameObject);
        }
    }
}