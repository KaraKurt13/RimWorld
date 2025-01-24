using Assets.Scripts.Helpers;
using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stats
{
    public Engine Engine;

    private Player _player;

    public int VisionRange;

    public float Oxygen, MaxOxygen = 10f;

    public float Satiation
    {
        get { return _satiation; }
        set
        {
            _satiation = Mathf.Clamp(value, 0, MaxSatiation);
        }
    }
    private float _satiation;
    public float MaxSatiation = 100f;

    public float Hydration
    {
        get { return _hydration; }
        set
        {
            _hydration = Mathf.Clamp(value, 0, MaxHydration);
        }
    }
    private float _hydration;
    public float MaxHydration = 100f;

    public bool IsAlive()
    {
        // return Health > 0;
        return true; 
    }

    public void VitalsTick()
    {
        HungerTick();
        ThirstTick();
    }

    #region Vision
    public Dictionary<VisionModifierTypeEnum, VisionModifierBase> VisionModifiers = new();

    private int _basicVisionRange = 12;
    private int _minVisionRange = 2, _maxVisionRange = 16;

    public void UpdateVision()
    {
        var totalMod = 0;
        foreach (var mod in VisionModifiers.Values)
        {
            totalMod += mod.ModifierValue;
        }
        VisionRange = Mathf.Clamp(_basicVisionRange + totalMod, _minVisionRange, _maxVisionRange);
        Engine.VisionController.UpdatePlayerVision();
    }
    #endregion Vision

    #region Oxygen
    public void OxygenTick()
    {
        Oxygen = Mathf.Clamp(Oxygen - 0.25f, 0, 10);
        var currentTile = _player.CurrentTile;
        var tileOxygen = currentTile.OxygenValue;

        float oxygenToGet = 0;
        if (currentTile.OxygenValue > 0) // Later add property of oxygen taking, it will increase with modules updates
        {
            if (tileOxygen > 0.5)
            {
                oxygenToGet = 10 - Oxygen > 0.5f ? 0.5f : 10 - Oxygen;
            }
            else
            {
                oxygenToGet = 10 - Oxygen > currentTile.OxygenValue ? currentTile.OxygenValue : 10 - Oxygen;
            }

            Oxygen += oxygenToGet;
            currentTile.DecreaseOxygen(oxygenToGet);
        }

        if (Oxygen < 0)
        {
            // Dosomething
        }
    }
    #endregion Oxygen

    #region Hunger
    private int _ticksForSatiation, _maxTicksForSatiation;

    private void HungerTick()
    {
        _ticksForSatiation--;
        if (_ticksForSatiation != 0) return;

        Satiation--;
        _ticksForSatiation = _maxTicksForSatiation;

        if (Satiation <= 60)
        {

        }
        else if (Satiation <= 30)
        {

        }
        else if (Satiation <= 10)
        {

        }
        else if (Satiation == 0)
        {

        }
    }
    #endregion Hunger

    #region Thirst
    private int _ticksForHydration, _maxTicksForHydration;

    private void ThirstTick()
    {
        _ticksForHydration--;
        if (_ticksForHydration != 0) return;

        Hydration--;
        _ticksForHydration = _maxTicksForHydration;

        if (Hydration <= 60)
        {

        }
        else if (Hydration <= 30)
        {

        }
        else if (Hydration <= 10)
        {

        }
        else if (Hydration == 0)
        {

        }
    }
    #endregion Thirst

    #region Temperature

    public int MinTemperature = -5, MaxTemperature = 30;

    public PlayerTemperatureStatus TemperatureStatus = PlayerTemperatureStatus.Stable;

    private int _extremeTemperatureOffset = 10;

    public void UpdateTemperatureStatus()
    {
        var currentTemperature = _player.CurrentTile.Temperature;

        if (currentTemperature <= MinTemperature)
        {
            if (currentTemperature <= MinTemperature - _extremeTemperatureOffset)
            {
                TemperatureStatus = PlayerTemperatureStatus.ExtremeFreezing;
            }
            else
                TemperatureStatus = PlayerTemperatureStatus.Freezing;

            return;
        }

        if (currentTemperature >= MaxTemperature)
        {
            if (currentTemperature >= MaxTemperature + _extremeTemperatureOffset)
            {
                TemperatureStatus = PlayerTemperatureStatus.ExtremeOverheat;
            }
            else
                TemperatureStatus = PlayerTemperatureStatus.Overheat;

            return;
        }

        TemperatureStatus = PlayerTemperatureStatus.Stable;
    }

    #endregion Temperature

    public Stats(Player player, Engine engine)
    {
        Engine = engine;
        _player = player;
        VisionRange = _basicVisionRange;
        Oxygen = MaxOxygen;

        _maxTicksForSatiation = TimeController.TicksPerSecond * 6;
        _ticksForSatiation = _maxTicksForSatiation;
        _maxTicksForHydration = TimeController.TicksPerSecond * 3;
        _ticksForHydration = _maxTicksForHydration;
        Satiation = MaxSatiation;
        Hydration = MaxHydration;
    }
}
