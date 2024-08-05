using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ContentGenerator
{
    public static MessageContentData GenerateMessagesContent(StructureTypeEnum structure)
    {
        var data = new MessageContentData();
        return data;
    }

    public static ItemsContainerContentData GenerateItemsContent(StructureTypeEnum structure)
    {
        var data = new ItemsContainerContentData();
        return data;
    }
}
