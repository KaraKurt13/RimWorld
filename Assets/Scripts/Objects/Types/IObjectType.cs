using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IObjectType<TypeEnum> where TypeEnum : struct
{
    public TypeEnum Type { get; }

    public Engine Engine { get; set; }
}
