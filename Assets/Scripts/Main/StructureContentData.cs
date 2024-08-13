using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StructureContentData
{
    public int MinContainersLoot, MaxConteinersLoot;
    public int MinTerminalMessages, MaxTerminalMessages;
    public Dictionary<ItemTypeEnum, ItemSpawnSubdata> Items = new();
    public List<MessageTypeEnum> Messages = new();
}