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
        public int CurrentAggressionLevel { get; private set; } = 0;

        public int AggressionValue { get; private set; } = 0;

        public float NormalizedAggressionValue
        {
            get
            {
                return AggressionValue / 100f;
            }
        }

        public void IncreaseAgressionLevel(int value)
        {
            AggressionValue += value;
            if (AggressionValue >= 100)
            {
                CurrentAggressionLevel++;
                OnAgressionLevelUp();
                AggressionValue = 0;
                var addValue = AggressionValue - 100;
                if (addValue > 0)
                {
                    IncreaseAgressionLevel(value);
                }
            }
        }

        public void DecreaseAgressionLevel(int value)
        {
            AggressionValue -= value;
            if (AggressionValue <= 0)
            {
                if (CurrentAggressionLevel != 0)
                    CurrentAggressionLevel--;
                var addValue = Mathf.Abs(AggressionValue);
                AggressionValue = 99;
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
            CurrentAggressionLevel = currentAgressionLevel;
            AggressionValue = agressionValue;
        }
    }
}