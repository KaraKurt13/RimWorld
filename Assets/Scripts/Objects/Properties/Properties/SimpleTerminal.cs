using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class SimpleTerminal : TerminalProperty
    {
        public override PropertyEnum Type => PropertyEnum.SimpleTerminal;

        public override float RequiredPower { get; set; }

        public SimpleTerminal(ExpandoObject parameters, Building building) : base(parameters, building)
        {
        }
    }
}