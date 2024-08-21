using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class PlayerStatsComponent : ComponentBase
    {
        public Slider Health, Satiation, Hydration, Oxygen;

        private void Update()
        {
            var stats = Engine.Player.Stats;
            Satiation.value = stats.Satiation / stats.MaxSatiation;
            Hydration.value =  stats.Hydration / stats.MaxHydration;
            Oxygen.value = stats.Oxygen / stats.MaxOxygen;
        }

        protected override void Draw()
        {
            
        }

        protected override void Refresh()
        {
            
        }

        protected override void Undraw()
        {
            throw new System.NotImplementedException();
        }
    }
}