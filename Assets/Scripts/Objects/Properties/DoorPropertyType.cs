using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class DoorPropertyType : PropertyType
    {
        public override PropertyTypeEnum Type => PropertyTypeEnum.Door;

        public override void InitProperty(Building building)
        {
            var buildingType = building.BuildingType.Type;
            var buildingOrientation = building.Orientation;
            var openedSprite = DataLibrary.BuildingSprites.GetSprite(buildingType.ToString() + "_" + buildingOrientation.ToString() + "_Opened");
            var closedSprite = DataLibrary.BuildingSprites.GetSprite(buildingType.ToString() + "_" + buildingOrientation.ToString() + "_Closed");
            var defaultDoor = new Door(building.Renderer, openedSprite, closedSprite);
        }
    }
}