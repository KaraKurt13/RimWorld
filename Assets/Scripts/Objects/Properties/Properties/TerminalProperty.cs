using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public abstract class TerminalProperty : Property
    {
        public List<Message> Messages = new();

        public override PropertyCategoryEnum Category => PropertyCategoryEnum.Terminal;

        protected TerminalProperty(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {
        }
    }
}