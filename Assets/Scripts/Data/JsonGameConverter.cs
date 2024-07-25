using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;

public class JsonGameConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(ExpandoObject);
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        var expando = new ExpandoObject();
        var dict = expando as IDictionary<string, object>;

        var jObject = JObject.Load(reader);

        foreach (var property in jObject.Properties())
        {
            object value;

            switch (property.Value.Type)
            {
                case JTokenType.Integer:
                    var longValue = (long)property.Value;
                    value = (int)longValue;
                    break;

                case JTokenType.Float:
                    value = (float)property.Value;
                    break;

                case JTokenType.String:
                    value = (string)property.Value;
                    break;

                case JTokenType.Object:
                    value = property.Value.ToObject<ExpandoObject>();
                    break;

                case JTokenType.Array:
                    Type itemType = typeof(object);
                    if (objectType.IsGenericType && objectType.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        itemType = objectType.GetGenericArguments()[0];
                    }

                    var listType = typeof(List<>).MakeGenericType(itemType);
                    var list = (IList)Activator.CreateInstance(listType);

                    foreach (var item in property.Value.Children())
                    {
                        var itemValue = item.ToObject(itemType, serializer);
                        list.Add(itemValue);
                    }
                    value = list;
                    break;

                default:
                    throw new JsonSerializationException("Unexpected token type");
            }

            dict[property.Name] = value;
        }

        return expando;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        var expando = value as ExpandoObject;
        var dict = expando as IDictionary<string, object>;

        writer.WriteStartObject();

        foreach (var kvp in dict)
        {
            writer.WritePropertyName(kvp.Key);

            if (kvp.Value is int || kvp.Value is float || kvp.Value is double || kvp.Value is string)
            {
                writer.WriteValue(kvp.Value);
            }
            else if (kvp.Value is ExpandoObject)
            {
                serializer.Serialize(writer, kvp.Value);
            }
            else if (kvp.Value is IList)
            {
                writer.WriteStartArray();
                foreach (var item in (IList)kvp.Value)
                {
                    serializer.Serialize(writer, item);
                }
                writer.WriteEndArray();
            }
            else
            {
                throw new JsonSerializationException("Unexpected type");
            }
        }

        writer.WriteEndObject();
    }
}
