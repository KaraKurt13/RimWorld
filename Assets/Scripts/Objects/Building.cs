using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Building : Object, ISelectable
{
    public BuildingType BuildingType;

    public bool IsSelected { get; set; }

    public Dictionary<PropertyTypeEnum, Property> Properties { get; set; } = new();

    public Dictionary<string, Sprite> AltStateSprites = new();

    public BoxCollider2D Collider, TriggerCollider;

    public override string Name => BuildingType.Name;

    public override int Width => BuildingType.Width;

    public override int Height => BuildingType.Height;

    public override ObjectTypeEnum ObjectType => ObjectTypeEnum.Building;

    private void Start()
    {
        BuildingType.Property?.InitProperty(this);
    }

    public override void Destroy()
    {
        foreach (var tile in Tiles)
        {
            tile.Object = null;
            if (ObjectType == ObjectTypeEnum.Wall) Engine.CurrentWorld.DestroyWallObject(tile);
            if (BuildingType.IsRoomBoundary) tile.UpdateTileDueToObject();
        }
        Destroy(this.gameObject);
    }
}

