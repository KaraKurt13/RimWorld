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

    public List<ThingTypeEnum> AvailableBuildings { get; private set; }

    public ThingTypeEnum ConstructionType;

    private bool _isConstructing = false;
    private ThingOrientation _constructionOrientation;

    private void Start()
    {
        AvailableBuildings = new List<ThingTypeEnum>(DataLibrary.ThingTypes.Where(t => t.Value.CanBeConstructed).Select(x => x.Key));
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

    public void StartConstructing(ThingTypeEnum type)
    {
        _isConstructing = true;
        ConstructionType = type;
        _constructionOrientation = ThingOrientation.E;

        var mousePos = Input.mousePosition;
        var position = Camera.main.ScreenToWorldPoint(mousePos);
        var tile = Engine.CurrentWorld.GetTile(position);
        DrawConstructionBlueprint(tile);
    }

    public void EndConstructing()
    {
        _isConstructing = false;
        ConstructionType = ThingTypeEnum.None;
        _constructionOrientation = ThingOrientation.E;
    }

    public void UpdateBuildingsList()
    {
        
    }

    public GameObject Blueprint;
    public SpriteRenderer BlueprintRenderer;

    public void DrawConstructionBlueprint(Tile tile)
    {
        var thingCenter = TilemapHelper.GetThingCenter(tile, ConstructionType, _constructionOrientation);
        Blueprint.SetActive(true);
    }

    public void UndrawConstructionBlueprint()
    {

    }

    public void MoveConstructionBluePrint()
    {

    }
}
