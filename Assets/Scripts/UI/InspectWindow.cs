using Assets.Scripts.Helpers;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class InspectWindow : MonoBehaviour
    {
        public TextMeshProUGUI Header, AdditionalText, MainText;

        public Button GoToButton, CloseButton;

        public static InspectWindow Instance;

        public bool IsActive;

        private void Awake()
        {
            Instance = this;
            CloseButton.onClick.AddListener(Hide);
            Hide();
        }

        public void Draw(string headerText, string mainText, string addText = null, Tile goToTile = null)
        {
            Header.text = headerText;
            MainText.text = mainText;
            if (!string.IsNullOrEmpty(addText))
            {
                AdditionalText.gameObject.SetActive(true);
                AdditionalText.text = addText;
            }
            else AdditionalText.gameObject.SetActive(false);

            if (goToTile != null)
            {
                GoToButton.gameObject.SetActive(true);
                // Add camera move to tile
            }
            else GoToButton.gameObject.SetActive(false);

            Instance.gameObject.SetActive(true);
            IsActive = true;
        }

        public void Hide()
        {
            Instance.gameObject.SetActive(false);
            GoToButton.onClick.RemoveAllListeners();
            IsActive = false;
        }
    }
}