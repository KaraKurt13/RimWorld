using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class InfoGraphSubcomponent : MonoBehaviour
    {
        public Engine Engine;

        public TextMeshProUGUI InformationText;

        private StringBuilder _infoString = new();

        private void Update()
        {
            UpdateInfoGraph();
        }

        public void Draw()
        {
            gameObject.SetActive(true);
            UpdateInfoGraph();
        }

        public void Undraw()
        {
            gameObject.SetActive(false);
        }

        private void UpdateInfoGraph()
        {
            _infoString.Clear();
            _infoString.Append(Find.TimeController.GetTimeString() + "\n");
            _infoString.Append("+5\n"); // Replace with temperature later;
            InformationText.text = _infoString.ToString();
        }
    }
}