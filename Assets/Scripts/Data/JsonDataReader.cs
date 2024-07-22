using Assets.Scripts.Objects;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Xml.Serialization;
using System.Xml;
using UnityEngine;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
using System;

public static class JsonDataReader
{
    private const string _dataPath = "Assets/Data/Data.json";

    private static Dictionary<string, List<ExpandoObject>> _data;

    public static void Init()
    {
        var jsonContent = File.ReadAllText(_dataPath);
        _data= JsonConvert.DeserializeObject<Dictionary<string, List<ExpandoObject>>>(jsonContent);
    }

    public static Dictionary<TEnum, TType> DeserializeObjects<TEnum, TType>(string name)
        where TEnum : Enum
        where TType : class
    {
        var dataChapter = _data[name];
        var dictionary = new Dictionary<TEnum, TType>();
        foreach (var item in dataChapter)
        {
            string json = JsonConvert.SerializeObject(item);
            var obj = JsonConvert.DeserializeObject<TType>(json);
            var property = typeof(TType).GetField("Type");
            if (property == null)
            {
                throw new ArgumentException($"Property TYPE not found in type {typeof(TType).Name}");
            }
            var value = (TEnum)property.GetValue(obj);
            dictionary.Add(value, obj);
        }
        Debug.Log(dictionary.Count);
        return dictionary;
    }


}
