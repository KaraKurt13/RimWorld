using Assets.Scripts.Objects.Properties;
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

    public Dictionary<PropertyTypeEnum, Property> Properties { get; set; } = new();

    public List<Tile> Tiles = new List<Tile>();

    public abstract string Name { get; }

    public abstract ObjectTypeEnum ObjectType { get; }

    public abstract int Width { get; }

    public abstract int Height { get; }

    private void Start()
    {
        Renderer = GetComponentInChildren<SpriteRenderer>();
    }

    public virtual void Destroy()
    {
        foreach (var tile in Tiles)
        {
            tile.Object = null;
        }
        Destroy(this.gameObject);
    }
}
