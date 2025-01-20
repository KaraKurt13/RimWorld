using Assets.Scripts.Helpers;
using Assets.Scripts.Main.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Assets.Scripts.Main.AIAgression
{
    public class AIAggressionController
    {
        public int CurrentAgressionLevel { get; private set; } = 0;

        public int AgressionValue { get; private set; } = 0;

        public float NormalizedAgressionValue
        {
            get
            {
                return AgressionValue / 100f;
            }
        }

        public void IncreaseAgressionLevel(int value)
        {
            AgressionValue += value;
            if (AgressionValue >= 100)
            {
                CurrentAgressionLevel++;
                OnAgressionLevelUp();
                AgressionValue = 0;
                var addValue = AgressionValue - 100;
                if (addValue > 0)
                {
                    IncreaseAgressionLevel(value);
                }
            }
        }

        public void DecreaseAgressionLevel(int value)
        {
            AgressionValue -= value;
            if (AgressionValue <= 0)
            {
                if (CurrentAgressionLevel != 0)
                    CurrentAgressionLevel--;
                var addValue = Mathf.Abs(AgressionValue);
                AgressionValue = 99;
                if (addValue > 0)
                {
                    DecreaseAgressionLevel(value);
                }
            }
        }

        public void OnAgressionLevelUp()
        {
            Debug.Log("Agression level increased!");
            var agressionEvent = new AIAgressionEvent();
            agressionEvent.Execute();
        }

        public AIAggressionController(int currentAgressionLevel = 0, int agressionValue = 0)
        {
            CurrentAgressionLevel = currentAgressionLevel;
            AgressionValue = agressionValue;
        }
    }
}