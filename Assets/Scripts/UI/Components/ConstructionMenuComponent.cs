using Assets.Scripts.Objects;
using Assets.Scripts.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class ConstructionMenuComponent : ComponentBase
    {
        protected override void Draw()
        {
            UndrawConstructionDescription();
            DrawPossibleConstructions();
        }

        protected override void Refresh()
        {

        }

        protected override void Undraw()
        {
            UnityHelper.DestroyAllChildren(ConstructionsContainer);
            UndrawConstructionDescription();
            Engine.ConstructionSystem.EndConstructing();
        }

        public GameObject ConstructionPrefab;

        public Transform ConstructionsContainer;

        private void DrawPossibleConstructions()
        {
            var constructions = Engine.ConstructionSystem.AvailableBuildings;
            foreach (var c in constructions)
            {
                var type = DataLibrary.ThingTypes[c];
                var prefab = Instantiate(ConstructionPrefab, ConstructionsContainer).GetComponent<ImageNamedButton>();
                prefab.Name.text = type.Name;
                var cType = type.Type;
                prefab.Button.onClick.AddListener(() => 
                {
                    Engine.ConstructionSystem.StartConstructing(cType);
                    DrawConstructionDescription(cType); 
                });
                prefab.Image.sprite = type.GetSprite();
            }
        }

        public GameObject DescriptionContainer;
        public GameObject ItemBorderedIcon;
        public TextMeshProUGUI ConstructionName, ConstructionDescription;
        public Image ConstructionImage; 

        public Transform RequiredResources;

        private ThingTypeEnum _displayedConstruction = ThingTypeEnum.None;

        private void DrawConstructionDescription(ThingTypeEnum type)
        {
            if (_displayedConstruction == type) return;

            var constructionType = DataLibrary.ThingTypes[type];
            _displayedConstruction = type;
            ConstructionName.text = constructionType.Name;
            ConstructionDescription.text = constructionType.Description;
            ConstructionImage.sprite = constructionType.GetSprite();
            DescriptionContainer.SetActive(true);
            foreach (var resource in constructionType.ConstructionRecipe)
            {
                // Add list and update color on inventory change
                var itemType = DataLibrary.Items[resource.Item].Sprite;
                var icon = Instantiate(ItemBorderedIcon, RequiredResources).GetComponent<ItemBorderedIcon>();
                var color = Engine.Player.Inventory.HasItem(resource.Item, resource.Amount) ? Color.green : Color.red;
                icon.SetBorderColor(color);
                icon.SetSprite(itemType);
            }
        }

        private void UndrawConstructionDescription()
        {
            if (!DescriptionContainer.activeSelf) return;
            _displayedConstruction = ThingTypeEnum.None;

            DescriptionContainer.SetActive(false);
            ConstructionName.text = string.Empty;
            ConstructionDescription.text = string.Empty;
            ConstructionImage.sprite = null;
            UnityHelper.DestroyAllChildren(RequiredResources);
        }

    }
}