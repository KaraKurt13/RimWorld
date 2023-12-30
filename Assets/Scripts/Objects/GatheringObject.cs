using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class GatheringObject : Object, ISelectable
{
    public override string Name => Type.Name;

    public override int Width => Type.Width;

    public override int Height => Type.Height;

    public override ObjectTypeEnum ObjectType => ObjectTypeEnum.GatheringObject;

    public GatheringObjectType Type;

    public bool IsSelected { get; set; }

    public void CompleteGathering()
    {
        var drop = Type.Drop;
        foreach (var tile in Tiles)
        {
            tile.Object = null;
        }

        var dropTile = Tiles.First();
        foreach (var item in drop)
        {
            var itemDropped = MathHelper.GetChance(item.DropChance);
            if (itemDropped)
            {
                var amount = Random.Range(item.MinAmount, item.MaxAmount + 1);
                
                if (dropTile.Object != null)
                {
                    var newDropTile = dropTile.GetClosestEmptyTile();
                    Engine.CreateDroppedItem(item.Type, amount, newDropTile);
                }
                else
                {
                    Engine.CreateDroppedItem(item.Type, amount, dropTile);
                }
                
            }
        }

        Destroy(this.gameObject);
    }
}
