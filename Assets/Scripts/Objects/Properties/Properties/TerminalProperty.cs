using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class TerminalProperty : Property, IPowerDevice, IPowerConsumer
    {
        public List<Message> Messages = new();

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.Terminal;

        public abstract float RequiredPower { get; set; }

        public bool IsPowered { get; set; } = false;

        protected TerminalProperty(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {

        }
    }
}