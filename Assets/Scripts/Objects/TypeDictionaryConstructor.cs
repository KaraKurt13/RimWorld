using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class TypeDictionaryConstructor
{
    public static Dictionary<BuildingTypeEnum, BuildingType> GetBuildingTypes(Engine engine)
    {
        return GetTypes<BuildingTypeEnum, BuildingType>(engine);
    }

    public static Dictionary<GatheringObjectTypeEnum, GatheringObjectType> GetGatheringTypes(Engine engine)
    {
        return GetTypes<GatheringObjectTypeEnum, GatheringObjectType>(engine);
    }

    private static Dictionary<TEnum, TType> GetTypes<TEnum, TType>(Engine engine)
            where TEnum : struct
            where TType : IObjectType<TEnum>
    {
        var basetype = typeof(TType);
        var signature = new Type[0];
        var args = new object[0];
        var types = Assembly.GetExecutingAssembly().GetTypes().Where(it => !it.IsAbstract && basetype.IsAssignableFrom(it)).ToList();
        var items = types.Select(it => it.GetConstructor(signature).Invoke(args)).OfType<TType>().ToDictionary(it => it.Type);
        foreach (var item in items.Values)
        {
            item.Engine = engine;
        }
        return items;
    }
}
