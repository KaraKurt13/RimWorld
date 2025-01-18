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

        public Button PlantButton, CollectButton;

        public ItemTypeEnum SelectedSeed = ItemTypeEnum.None;

        public Slider GrowthBar;

        public void DrawSlot()
        {
            if (RelatedSlot == null) return;

            var plant = RelatedSlot.Plant;

            PlantButton.interactable = false;
            CollectButton.interactable = false;

            if (plant == null)
            {
                PlantIcon.SetSprite(null);
                PlantName.text = "None";
                PlantWitherStatus.text = string.Empty;
                GrowthBar.value = 0;
                return;
            }
            PlantName.text = plant.SpecificType.Name;
            UpdatePlantStatus();
        }

        private void Update()
        {
            if (RelatedSlot.Plant != null)
            {
                UpdatePlantStatus();
            }
        }

        public void SetSeed(ItemTypeEnum seed)
        {
            SelectedSeed = seed;
            var sprite = DataLibrary.Items[seed].Sprite;
            PlantIcon.SetSprite(sprite);
            PlantButton.onClick.RemoveAllListeners();
            PlantButton.onClick.AddListener(() =>
            {
                RelatedSlot.PlantSeed(SelectedSeed);
                DrawSlot();
            });
            PlantButton.interactable = true;
        }

        private void Refresh()
        {
            if (RelatedSlot == null) return;
        }

        private void UpdatePlantStatus()
        {
            var plant = RelatedSlot.Plant;
            PlantIcon.SetSprite(plant.GetActualSprite());
            GrowthBar.value = (float)plant.CurrentGrowthTick / plant.SpecificType.GrowthTimeInTicks;
            if (plant.GrowthStage == PlantGrowthStage.MaturePlant)
            {
                CollectButton.interactable = true;
                CollectButton.onClick.RemoveAllListeners();
                CollectButton.onClick.AddListener(() =>
                {
                    if (RelatedSlot.TryCollectPlant())
                    {
                        DrawSlot();
                        Debug.Log("Collected!");
                    }
                });
            }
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