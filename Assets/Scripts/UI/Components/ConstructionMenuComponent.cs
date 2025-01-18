using Assets.Scripts.Craft;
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
        private List<(ItemRequirement Requirement, ItemBorderedIcon Icon)> _requiredItemsIcons = new();

        private void Update()
        {
            Refresh();
        }

        protected override void Draw()
        {
            DrawPossibleConstructions();
        }

        protected override void Refresh()
        {
            foreach (var req in _requiredItemsIcons)
            {
                var item = req.Requirement;
                var icon = req.Icon;
                var color = Engine.Player.Inventory.HasItem(item.Item, item.Amount) ? Color.green : Color.red;
                icon.SetBorderColor(color);
            }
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
                var type = DataLibrary.BuildingTypes[c];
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

        private BuildingTypeEnum _displayedConstruction = BuildingTypeEnum.None;

        private void DrawConstructionDescription(BuildingTypeEnum type)
        {
            if (_displayedConstruction == type) return;

            var constructionType = DataLibrary.BuildingTypes[type];
            _displayedConstruction = type;
            ConstructionName.text = constructionType.Name;
            ConstructionDescription.text = constructionType.Description;
            ConstructionImage.sprite = constructionType.GetSprite();
            DescriptionContainer.SetActive(true);
            UnityHelper.DestroyAllChildren(RequiredResources);

            foreach (var resource in constructionType.ConstructionRecipe)
            {
                var itemType = DataLibrary.Items[resource.Item].Sprite;
                var icon = Instantiate(ItemBorderedIcon, RequiredResources).GetComponent<ItemBorderedIcon>();
                var color = Engine.Player.Inventory.HasItem(resource.Item, resource.Amount) ? Color.green : Color.red;
                icon.SetBorderColor(color);
                icon.SetSprite(itemType);
                _requiredItemsIcons.Add((resource, icon));
            }
        }

        private void UndrawConstructionDescription()
        {
            if (!DescriptionContainer.activeSelf) return;
            _displayedConstruction = BuildingTypeEnum.None;

            DescriptionContainer.SetActive(false);
            ConstructionName.text = string.Empty;
            ConstructionDescription.text = string.Empty;
            ConstructionImage.sprite = null;
            _requiredItemsIcons.Clear();
            UnityHelper.DestroyAllChildren(RequiredResources);
        }

    }
}