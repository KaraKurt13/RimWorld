using Assets.Scripts.Helpers;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Content;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemsContainerContentData : ContentGenerationData
{
    public Dictionary<ItemTypeEnum, int> Items = new();

    public override void ApplyContent(Property property)
    {
        var prop = property as SimpleItemsContainer;
        foreach (var item in Items)
        {
            if (!prop.ItemsContainer.ItemCanBeAdded(item.Key, item.Value))
            {
                Debug.LogWarning("Items cannot be added");
                return;
            }
            prop.ItemsContainer.Add(item.Key, item.Value);
        }
    }

    public override void RedistributeContent(ContentPool content)
    {
        for (int i = 0; i < content.GuaranteedItemsShareFactor; i++)
        {
            if (!content.GuaranteedItems.Any()) return;
            var item = content.GuaranteedItems.Random();
            content.GuaranteedItems.Remove(item.Key);
            Items.Add(item.Key, item.Value);
        }

        for (int i = 0; i < content.RollItemsShareFactor; i++)
        {
            if (!content.RollItems.Any()) return;
            var item = content.RollItems.Random();
            content.RollItems.Remove(item.Key);
            Items.Add(item.Key, item.Value);
        }
    }
}
