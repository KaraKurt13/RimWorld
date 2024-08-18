using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Message
{
    public string Name;

    public string Text;

    public MessageStatus Status;

    public string GetText(params object[] args)
    {
        return string.Format(Text, args);
    }

    public void UpdateStatus(MessageStatus newStatus)
    {
        Status = newStatus;
    }

    public void OnRead()
    {

    }
}
