using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class Wire : Thing, ISelectable
    {
        public PowerNetwork RelatedNetwork;

        public override ThingCategoryEnum ThingCategory => ThingCategoryEnum.Wire;

        public bool IsDestructible = true;

        public override void Destroy()
        {
            var tile = Tiles.Single();
            tile.Wire = null;
            RelatedNetwork.RemoveWire(this);
            tile.UpdatePowerNetwork();

            Engine.CurrentWorld.DestroyWireObject(tile);
            if (Collider != null) Collider.enabled = false;
            if (TriggerCollider != null) TriggerCollider.enabled = false;
            
            Destroy(this.gameObject);
        }
    }
}