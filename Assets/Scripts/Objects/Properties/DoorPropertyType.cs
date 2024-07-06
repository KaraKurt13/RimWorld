using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class DoorPropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.Door;

        public bool IsOxygenConductive { get; set; }

        public override void InitProperty(Thing building)
        {
            var buildingType = building.Type;
            var buildingOrientation = building.Orientation;
            var openedSprite = building.AltStateSprites["Opened"];
            var closedSprite = building.AltStateSprites["Closed"];
            var defaultDoor = new Door(building.Renderer, openedSprite, closedSprite, building.Collider);
            defaultDoor.IsOxygenConductive = IsOxygenConductive;
            building.Properties.Add(PropertyTypeEnum.Door, defaultDoor);
        }
    }
}