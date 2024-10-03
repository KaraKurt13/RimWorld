using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class HydroponicSlotSubcomponent : MonoBehaviour
    {
        public HydroponicSlot RelatedSlot;

        public ItemBorderedIcon PlantIcon;

        public TextMeshProUGUI PlantName, PlantWitherStatus;

        public Slider GrowthBar;

        public void DrawSlot()
        {
            if (RelatedSlot == null) return;

            var plant = RelatedSlot.Plant;
            if (plant == null)
            {
                PlantName.text = "None";
                PlantWitherStatus.text = string.Empty;
                GrowthBar.value = 0;
                return;
            }

            PlantName.text = plant.PlantType.Name;
            UpdatePlantStatus();

        }

        private void Update()
        {
            if (RelatedSlot.Plant != null)
            {
                UpdatePlantStatus();
            }
        }

        private void UpdatePlantStatus()
        {
            var plant = RelatedSlot.Plant;
            PlantIcon.SetSprite(plant.GetActualSprite());
            GrowthBar.value = (float)plant.CurrentGrowthTick / plant.PlantType.GrowthTimeInTicks;
            switch (plant.WitherStatus) 
            {
                case PlantStatus.None:
                    PlantWitherStatus.text = "None";
                    PlantWitherStatus.color = Color.blue;
                    break;
                case PlantStatus.OxygenDeficit:
                    PlantWitherStatus.text = "Oxygen deficit!";
                    PlantWitherStatus.color = Color.red;
                    break;
                case PlantStatus.NoPoweredHydroponics:
                    PlantWitherStatus.text = "No power!";
                    PlantWitherStatus.color = Color.red;
                    break;
            }

        }
    }
}