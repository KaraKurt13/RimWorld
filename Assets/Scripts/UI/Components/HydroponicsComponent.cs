using Assets.Scripts.Helpers;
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
                        hydroponics.SetHydroponicSlot(slot, PlantTypeEnum.Aloe);
                        hydroSlot.DrawSlot();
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