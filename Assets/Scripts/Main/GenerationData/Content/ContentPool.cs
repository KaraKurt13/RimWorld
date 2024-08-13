using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Objects.Content
{
    public class ContentPool
    {
        public int GuaranteedItemsShareFactor, RollItemsShareFactor, MessagesShareFactor;

        public Dictionary<ItemTypeEnum, int> GuaranteedItems = new();
        public Dictionary<ItemTypeEnum, int> RollItems = new();

        public List<MessageTypeEnum> Messages = new();
    }
}