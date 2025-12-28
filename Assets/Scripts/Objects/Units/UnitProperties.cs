using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitProperties : MonoBehaviour
{
    private Dictionary<string, object> _properties = new Dictionary<string, object>();

    public void SetProperty(string propertyName, object value)
    {
        if (_properties.ContainsKey(propertyName) && _properties[propertyName] == value)
            return;

        _properties[propertyName] = value;
        //OnPropertyChanged?.Invoke(propertyName, value);
    }

    public T GetProperty<T>(string propertyName)
    {
        if (_properties.ContainsKey(propertyName))
            return (T)_properties[propertyName];
        return default;
    }
}
