using Assets.Scripts.Helpers;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class HydroponicsComponent : ComponentBase
    {
        public Transform SlotsContainer;

        public GameObject SlotPrefab;

        protected override void Draw()
        {
            var hydroponics = Find.Player.InteractedThing.Property as Hydroponics;
            foreach (var slot in hydroponics.Slots)
            {
                var hydroSlot = Instantiate(SlotPrefab, SlotsContainer).GetComponent<HydroponicSlotSubcomponent>();
                hydroSlot.RelatedSlot = slot;
                hydroSlot.DrawSlot();
                if (slot.Plant == null)
                {
                    hydroSlot.PlantIcon.Button.onClick.AddListener(() =>
                    {
                        ItemPicker.Draw(
                            Input.mousePosition,
                            item => hydroponics.SetHydroponicSlot(slot, DataLibrary.SeedToPlant[item.Type.Type]),
                            i => i.Type.Category == ItemCategoryTypeEnum.Seed
                            );
                    });
                }
            }
        }

        protected override void Refresh()
        {

        }

        protected override void Undraw()
        {
            UnityHelper.DestroyAllChildren(SlotsContainer);
        }
    }
}