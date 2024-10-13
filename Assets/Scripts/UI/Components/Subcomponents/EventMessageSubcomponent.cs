using Assets.Scripts.Main.Events;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI.Subcomponents
{
    public class EventMessageSubcomponent : MonoBehaviour
    {
        public Image Image;

        public Button Button;

        public void SetEventDangerColor(EventDangerLevel level)
        {
            switch (level)
            {
                case EventDangerLevel.Safe:
                    Image.color = Color.white;
                    break;
                case EventDangerLevel.Caution:
                    Image.color = new Color32(231, 213, 125, 255);
                    break;
                case EventDangerLevel.Dangerous:
                    Image.color = new Color(251, 139, 46, 255);
                    break;
                case EventDangerLevel.Critical:
                    Image.color = new Color(219, 67, 46, 255);
                    break;
                case EventDangerLevel.Catastrophic:
                    Image.color = new Color(49, 37, 36, 255);
                    break;
            }
        }
    }
}