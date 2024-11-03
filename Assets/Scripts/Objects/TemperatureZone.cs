using Assets.Scripts.Helpers;
using Assets.Scripts.Main;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TemperatureZone
{
    private Room _relatedRoom;

    public int CurrentTemperature = 10;

    private int _targetTemperature => Find.CurrentWorld.Stats.Temperature + _zoneBonus + _targetProducedTemperature;

    private int _zoneBonus = 5;

    private int _producedTemperature = 0;

    private int _targetProducedTemperature => GetTargetProducedHeat();

    private int _ticksTillUpdate, _minTicks = TimeController.TicksPerSecond, _maxTicks = TimeController.TicksPerSecond * 2;

    public void Tick()
    {
        _ticksTillUpdate--;
        if (_ticksTillUpdate < 0)
        {
            Update();
            _ticksTillUpdate = Random.Range(_minTicks, _maxTicks);
        }
    }

    private void Update()
    {
        UpdateProducedHeat();

        if (CurrentTemperature < _targetTemperature)
            CurrentTemperature++;

        if (CurrentTemperature > _targetTemperature)
            CurrentTemperature--;


    }

    public void UpdateDueToNewTile(Tile tile)
    {
        var tileTemperature = tile.Temperature;
        CurrentTemperature = (CurrentTemperature * (_relatedRoom.Tiles.Count - 1) + tileTemperature) / _relatedRoom.Tiles.Count;
    }

    public TemperatureZone(Room relatedRoom)
    {
        _relatedRoom = relatedRoom;
    }

    public void InitTemperature()
    {
        if (_relatedRoom.Tiles.Count == 0)
        {
            Debug.LogWarning("No tiles in temperature zone!");
            return;
        }
        CurrentTemperature = _relatedRoom.Tiles.Sum(t => t.Temperature) / _relatedRoom.Tiles.Count;
    }

    private void UpdateProducedHeat()
    {
        if (_producedTemperature < _targetProducedTemperature)
            _producedTemperature++;

        if (_producedTemperature > _targetProducedTemperature)
            _producedTemperature--;
    }

    private int GetTargetProducedHeat()
    {
        var heatProducers = _relatedRoom.Tiles.Select(t => t.Thing?.Property as IHeatProducer).OfType<IHeatProducer>();
        var totalHeatGeneration = heatProducers.Sum(h => h.CurrentGeneration / 100);
        return totalHeatGeneration;
    }
}
