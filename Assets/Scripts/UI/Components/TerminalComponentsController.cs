using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class TerminalComponentsController : MonoBehaviour
    {
        public Engine Engine;

        public MainTerminalComponent MainTerminalComponent;
        public SimpleTerminalComponent SimpleTerminalComponent;

        public void Init()
        {

        }

        public void ComponentsUpdate()
        {
            var interactedThing = Engine.Player.InteractedThing;
            if (interactedThing?.Property?.Category != PropertyCategoryEnum.Terminal)
            {
                HideAll();
                return;
            }

            //MainTerminalComponent.ShowIf(interactedThing.Property.Type == PropertyEnum.MainTerminal);
            SimpleTerminalComponent.ShowIf(interactedThing.Property.Type == PropertyEnum.SimpleTerminal);
            gameObject.SetActive(true);
        }

        public void HideAll()
        {
            gameObject.SetActive(false);
            //MainTerminalComponent.Hide();
            SimpleTerminalComponent.Hide();
        }
    }
}