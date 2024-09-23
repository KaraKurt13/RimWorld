using Assets.Scripts.Objects;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConstructionSystem : MonoBehaviour
{
    public Engine Engine;

    public Player Player;

    public GameObject BuildingPrefab;

    private List<ThingTypeEnum> _availableBuildings;

    private bool _isConstructing = false;
    private ThingTypeEnum _constructionType;
    private ThingOrientation _constructionOrientation;

    private void Start()
    {
        _availableBuildings = new List<ThingTypeEnum>(DataLibrary.ThingTypes.Where(t => t.Value.CanBeConstructed).Select(x => x.Key));
    }

    private void Update()
    {
        if (!_isConstructing) return;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            _constructionOrientation--;
            if (_constructionOrientation < 0)
                _constructionOrientation = (ThingOrientation)Enum.GetValues(typeof(ThingOrientation)).Length - 1;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            _constructionOrientation++;
            if (_constructionOrientation >= (ThingOrientation)Enum.GetValues(typeof(ThingOrientation)).Length)
                _constructionOrientation = 0;
        }
    }

    public void StartConstructing(Tile tile, ThingTypeEnum type, ThingOrientation orientation)
    {
        _isConstructing = true;
        _constructionType = type;
        _constructionOrientation = orientation;
        DrawConstructionBlueprint(tile);
    }

    public void EndConstructing()
    {
        _isConstructing = false;
        _constructionType = ThingTypeEnum.None;
        _constructionOrientation = ThingOrientation.E;
    }

    public void UpdateBuildingsList()
    {
        
    }

    public void DrawConstructionBlueprint(Tile tile)
    {
        var thingCenter = TilemapHelper.GetThingCenter(tile, _constructionType, _constructionOrientation);
    }

    public void UndrawConstructionBlueprint()
    {

    }

    public void MoveConstructionBluePrint()
    {

    }
}
