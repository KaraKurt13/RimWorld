using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class TerminalMessageSubcomponent : MonoBehaviour
    {
        public TextMeshProUGUI Name;

        public Image StatusBackground;

        public Button Button;

        public Message RelatedMessage;

        public void Update()
        {
            switch (RelatedMessage.Status)
            {
                case MessageStatus.Read:
                    StatusBackground.color = new Color32(22, 78, 22, 255);
                    break;
                case MessageStatus.Unread:
                    StatusBackground.color = new Color32(39, 173, 36, 255);
                    break;
                case MessageStatus.Important:
                    StatusBackground.color = new Color32(207, 176, 51, 255);
                    break;
                case MessageStatus.Protected:
                    StatusBackground.color = new Color32(151, 39, 18, 255);
                    break;
            }

        }
    }
}