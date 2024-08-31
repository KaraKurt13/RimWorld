using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class ToggleButton : MonoBehaviour
    {
        public Button On, Off;

        private bool _isOn = true;

        public void SetState(bool isOn)
        {
            On.interactable = isOn;
            Off.interactable = !isOn;
        }

        public void DisableBothButtons()
        {
            On.interactable = false;
            Off.interactable = false;
        }
    }
}