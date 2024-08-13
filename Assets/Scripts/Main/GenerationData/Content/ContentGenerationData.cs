using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Content;
using Assets.Scripts.Objects.Properties;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ContentGenerationData
{
    public abstract void RedistributeContent(ContentPool content);
    public abstract void ApplyContent(Property property);
}
