using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Message
{
    public string Name { get; private set; }
    
    private string Text;

    public string GetText(params object[] args)
    {
        return string.Format(Text, args);
    }
}
