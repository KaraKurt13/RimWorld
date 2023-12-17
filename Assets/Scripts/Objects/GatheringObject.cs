using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GatheringObject : Object, ISelectable
{
    public override string Name => throw new System.NotImplementedException();

    public override int Width => throw new System.NotImplementedException();

    public override int Height => throw new System.NotImplementedException();

    public override ObjectTypeEnum ObjectType => ObjectTypeEnum.GatheringObject;

    public bool IsSelected { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
}
