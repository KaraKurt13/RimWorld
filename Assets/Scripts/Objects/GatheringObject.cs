using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GatheringObject : Object, ISelectable
{
    public override string Name => Type.Name;

    public override int Width => Type.Width;

    public override int Height => Type.Height;

    public override ObjectTypeEnum ObjectType => ObjectTypeEnum.GatheringObject;

    public GatheringObjectType Type;

    public bool IsSelected { get; set; }
}
