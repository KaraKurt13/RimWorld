using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

namespace Assets.Scripts.Objects.Properties
{
    public class MainTerminal : TerminalProperty , IPowerDevice
    {
        public override PropertyEnum Type => PropertyEnum.MainTerminal;

        public override float RequiredPower { get; set; }

        public MainTerminal(ExpandoObject parameters, Thing thing) : base(parameters, thing)
        {

        }
    }
}