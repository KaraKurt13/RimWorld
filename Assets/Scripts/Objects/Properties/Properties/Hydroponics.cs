using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class Hydroponics : DeviceProperty, IPowerDevice, IPowerConsumer
{
    public int SlotsCount { get; }
    public Hydroponics(ExpandoObject parameters, Thing thing) : base(parameters, thing)
    {

    }

    public float RequiredPower { get; set; }

    public bool IsPowered { get; set; }
}
