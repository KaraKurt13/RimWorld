using Assets.Scripts.Helpers;
using Assets.Scripts.Main.Seasons;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calendar
{
    public int Year { get; private set; }

    public Month CurrentMonth { get; private set; }

    public int Day { get; private set; }

    public Calendar(int startYear = 0, Month startMonth = Month.July, int startDay = 1)
    {
        Year = startYear;
        CurrentMonth = startMonth;
        Day = startDay;
    }

    public void AdvanceDay()
    {
        Day++;
        if (Day > GetDaysInMonth(CurrentMonth))
        {
            Day = 1;
            AdvanceMonth();
        }
    }

    public void AdvanceMonth()
    {
        if (CurrentMonth == Month.December)
        {
            CurrentMonth = Month.January;
            Year++;
        }
        else
        {
            CurrentMonth++;
        }
        Find.TemperatureSystem.UpdateAverageTemperature();
    }

    public override string ToString()
    {
        return $"{Day} {CurrentMonth}, {Year} ";
    }

    private int GetDaysInMonth(Month month)
    {
        switch (month)
        {
            case Month.February:
                return 28;
            case Month.April:
            case Month.June:
            case Month.September:
            case Month.November:
                return 30;
            default:
                return 31;
        }
    }

    public Season GetSeason()
    {
        switch (CurrentMonth)
        {
            case Month.December:
            case Month.January:
            case Month.February:
                return Season.Winter;

            case Month.March:
            case Month.April:
            case Month.May:
                return Season.Spring;

            case Month.June:
            case Month.July:
            case Month.August:
                return Season.Summer;

            case Month.September:
            case Month.October:
            case Month.November:
                return Season.Autumn;

            default:
                throw new ArgumentOutOfRangeException(nameof(CurrentMonth), "Invalid month value");
        }
    }
}
