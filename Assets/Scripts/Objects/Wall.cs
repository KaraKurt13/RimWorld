using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects
{
    public class Wall : Building
    {
        public override ThingCategoryEnum ThingCategory => ThingCategoryEnum.Wall;

        private void Start()
        {
            Debug.Log(SpecificType);
        }
    }
}
