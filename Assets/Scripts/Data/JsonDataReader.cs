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
using Unity.VisualScripting;
using System.Reflection;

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
        var currentType = typeof(TType);
        var types = Assembly.GetExecutingAssembly().GetTypes();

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
                    throw new ArgumentException($"Can't deserialize object in {name} dictionary!");
                }

                var property = currentType.GetProperty("Type");
                var objToCreate = Activator.CreateInstance(currentType);

                foreach (var prop in currentType.GetProperties())
                {
                    if (item[prop.Name] != null)
                    {
                        if (prop.PropertyType.IsAbstract)
                        {
                            var token = item[prop.Name];
                            var derivedType = types.FirstOrDefault(t => t.Name == token["Type"].ToString());
                            var parameters = token["Parameters"];
                            var v = parameters.ToObject(derivedType);
                            prop.SetValue(objToCreate, v);
                        }
                        else
                        {
                            var v = item[prop.Name].ToObject(prop.PropertyType);
                            prop.SetValue(objToCreate, v);
                        }
                    }
                }

                if (property == null)
                {
                    throw new ArgumentException($"Property TYPE not found in type {currentType.Name}");
                }

                var value = (TEnum)Enum.Parse(typeof(TEnum), property.GetValue(objToCreate).ToString());
                dictionary.Add(value, objToCreate as TType);
            }
        }

        return dictionary;
    }

    public static void InitObjectProperties(ExpandoObject data, object obj)
    {
        if (data == null || obj == null) return;

        var objType = obj.GetType();
        var dict = data as IDictionary<string, object>;

        // Проходим по всем ключам в dynamic данных
        foreach (var kvp in dict)
        {
            var propertyName = kvp.Key;
            var value = kvp.Value;

            // Ищем свойство в целевом объекте
            var property = objType.GetProperty(propertyName);

            if (property == null)
            {
                Debug.LogWarning($"Property '{propertyName}' not found on type '{objType}'");
                continue;
            }

            var propertyType = property.PropertyType;

            try
            {
                // Обработка разных типов данных
                if (propertyType == typeof(int) && value is long)
                {
                    value = Convert.ToInt32(value);
                }
                else if (propertyType == typeof(float) && value is double)
                {
                    value = Convert.ToSingle(value);
                }
                else if (propertyType.IsEnum && value is string)
                {
                    value = Enum.Parse(propertyType, (string)value);
                }
                else if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    var itemType = propertyType.GetGenericArguments()[0];
                    var list = (IList)Activator.CreateInstance(propertyType);

                    foreach (var item in (IEnumerable<object>)value)
                    {
                        var serializedItem = JsonConvert.SerializeObject(item);
                        var deserializedItem = JsonConvert.DeserializeObject(serializedItem, itemType);
                        list.Add(deserializedItem);
                    }

                    value = list;
                }
                else
                {
                    if (!propertyType.IsInstanceOfType(value))
                    {
                        // Если тип значения не совпадает с типом свойства, пытаемся преобразовать
                        value = Convert.ChangeType(value, propertyType);
                    }
                }

                // Устанавливаем значение свойства
                property.SetValue(obj, value);
                //Debug.Log($"Successfully set property '{propertyName}' on type '{objType}' with value '{value}'");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to set property '{propertyName}' on type '{objType}': {ex.Message}");
            }
        }
    }


}
