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
using Newtonsoft.Json.Linq;

public static class JsonDataReader
{
    private const string _dataPath = "Assets/Data/Data.json";

    private static Dictionary<string, object> _data;

    public static void Init()
    {
        var jsonContent = File.ReadAllText(_dataPath);
        _data = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonContent);
    }

    public static Dictionary<TEnum, TType> DeserializeObjects<TEnum, TType>(string name)
        where TEnum : Enum
        where TType : class
    {
        var dataChapter = _data[name];
        var dictionary = new Dictionary<TEnum, TType>();

        if (dataChapter is JObject jObject)
        {
            dictionary = jObject.ToObject<Dictionary<TEnum,TType>>();
        }
        else if (dataChapter is JArray jArray)
        {
            foreach (var item in jArray)
            {
                JObject obj = item as JObject;
                if (obj == null)
                {
                    Debug.LogWarning($"Can't deserialize object in {name} dictionary!");
                    continue;
                }

                var typedObject = obj.ToObject<TType>();
                var property = typeof(TType).GetField("Type");
                if (property == null)
                {
                    throw new ArgumentException($"Property TYPE not found in type {typeof(TType).Name}");
                }

                var value = (TEnum)Enum.Parse(typeof(TEnum), property.GetValue(typedObject).ToString());
                dictionary.Add(value, typedObject);
            }
        }

        return dictionary;
    }

    public static void InitObjectProperties(ExpandoObject data, object obj)
    {
        if (data == null || obj == null) return;

        var objType = obj.GetType();
        var dict = data as IDictionary<string, object>;

        foreach (var kvp in dict)
        {
            var property = objType.GetProperty(kvp.Key);

            if (property == null)
            {
                Debug.LogWarning($"Property '{kvp.Key}' not found on type '{objType}'");
                continue;
            }

            var propertyType = property.PropertyType;
            var value = kvp.Value;

            try
            {
                // Проверка и конвертация int64 в int32
                if (propertyType == typeof(int) && value is long)
                {
                    value = Convert.ToInt32(value);
                }
                // Проверка и конвертация double в float
                else if (propertyType == typeof(float) && value is double)
                {
                    value = Convert.ToSingle(value);
                }
                // Проверка и конвертация строк в enum
                else if (propertyType.IsEnum && value is string)
                {
                    value = Enum.Parse(propertyType, (string)value);
                }
                // Проверяем, является ли свойство списком
                else if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    var itemType = propertyType.GetGenericArguments()[0];
                    var list = (IList)Activator.CreateInstance(propertyType);

                    foreach (var item in (IEnumerable<object>)value)
                    {
                        // Используем десериализацию для конвертации элемента в нужный тип
                        var serializedItem = JsonConvert.SerializeObject(item);
                        var deserializedItem = JsonConvert.DeserializeObject(serializedItem, itemType);
                        list.Add(deserializedItem);
                    }

                    value = list;
                }
                else
                {
                    // Прямое присваивание значения если типы совпадают
                    if (propertyType.IsInstanceOfType(value))
                    {
                        value = kvp.Value;
                    }
                    else
                    {
                        // Обработка других типов
                        value = Convert.ChangeType(value, propertyType);
                    }
                }

                property.SetValue(obj, value);
                //Debug.Log($"Successfully set property '{kvp.Key}' on type '{objType}' with value '{value}'");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to set property '{kvp.Key}' on type '{objType}': {ex.Message}");
            }
        }
    }

}
