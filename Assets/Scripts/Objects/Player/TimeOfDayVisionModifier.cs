using Assets.Scripts.Main;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeOfDayVisionModifier : VisionModifierBase
{
    public override VisionModifierTypeEnum Type => VisionModifierTypeEnum.TimeOfDayModifier;

    public TimeOfDayVisionModifier(Player player, TimeOfDay currentTimeOfDay) : base(player)
    {
        Player = player;
        UpdateModifier(currentTimeOfDay);
    }

    public void UpdateModifier(TimeOfDay time)
    {
        ModifierValue = GetModifierValue(time);
    }

    private int GetModifierValue(TimeOfDay time)
    {
        switch (time)
        {
            case TimeOfDay.Morning: return -3;
            case TimeOfDay.Afternoon: return 0;
            case TimeOfDay.Evening: return -5;
            case TimeOfDay.Night: return -8;
        }

        return 0;
    }
}
