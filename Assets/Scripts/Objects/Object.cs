using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Object : MonoBehaviour
{
    public Engine Engine;

    public Vector2 Center;

    public SpriteRenderer Renderer;

    public ObjectOrientationEnum Orientation;

    public List<Tile> Tiles = new List<Tile>();

    public abstract string Name { get; }

    public abstract ObjectTypeEnum ObjectType { get; }

    public abstract int Width { get; }

    public abstract int Height { get; }

    private void Start()
    {
        Renderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Destroy()
    {
        Debug.Log(Tiles.Count);
        foreach (var tile in Tiles)
        {
            tile.Object = null;
            if (ObjectType == ObjectTypeEnum.Wall) Engine.CurrentWorld.DestroyWallObject(tile);
            var rooms = tile.RelatedRooms.ToList();
            foreach (var room in rooms)
            {
                room.UpdateDueToTileChange(tile);
            }
        }
        Destroy(this.gameObject);
    }
}
