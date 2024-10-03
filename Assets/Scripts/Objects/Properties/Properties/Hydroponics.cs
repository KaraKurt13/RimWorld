using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using Assets.Scripts.Helpers;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class Hydroponics : DeviceProperty, IPowerDevice, IPowerConsumer
{
    public int SlotsCount { get; set; }

    public override PropertyEnum Type => PropertyEnum.Hydroponics;

    public List<HydroponicSlot> Slots = new();

    public float RequiredPower { get; set; }

    public bool IsPowered { get; set; }

    public Hydroponics(ExpandoObject parameters, Thing thing) : base(parameters, thing)
    {
    }

    public void PlantPlants()
    {
        foreach (var slot in Slots)
        {
            SetHydroponicSlot(slot, PlantTypeEnum.Aloe);
        }
    }

    public void SetHydroponicSlot(HydroponicSlot slot, PlantTypeEnum type)
    {
        var plant = Find.Engine.CreatePlant(slot.Tile, type);
        slot.Plant = plant;
    }

    public override void Init()
    {
        for (int i = 0; i < SlotsCount; i++)
        {
            var tile = Thing.Tiles[i];
            var slot = new HydroponicSlot(tile);
            Slots.Add(slot);
        }
        Debug.Log(Slots.Count);
    }

    public override void OnDestroy()
    {
        foreach (var slot in Slots)
        {
            slot.Plant?.Destroy();
        }
    }
}
