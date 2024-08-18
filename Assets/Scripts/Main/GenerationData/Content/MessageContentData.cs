using Assets.Scripts.Helpers;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Content;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MessageContentData : ContentGenerationData
{
    public List<MessageTypeEnum> Messages = new();

    public override void ApplyContent(Property property)
    {
        var terminal = property as TerminalProperty;
        foreach (var message in Messages)
        {
            terminal.Messages.Add(DataLibrary.Messages[message].Random()); // temp
        }
        //var prop = property as Terminal;
    }

    public override void RedistributeContent(ContentPool content)
    {
        for (int i = 0; i < content.MessagesShareFactor; i++)
        {
            if (!content.Messages.Any()) return;
            var message = content.Messages.Random();
            content.Messages.Remove(message);
            Messages.Add(message);
        }
    }
}
