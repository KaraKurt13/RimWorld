using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageContentData : ContentGenerationData
{
    public List<Message> Messages;

    public override void ApplyContent(Property property)
    {
        throw new System.NotImplementedException();
    }

    public override void GenerateContent(StructureTypeEnum structure)
    {
        var data = DataLibrary.StructuresContentData[structure];
        
    }
}
