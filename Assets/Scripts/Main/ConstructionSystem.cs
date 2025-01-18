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

    public List<BuildingTypeEnum> AvailableBuildings { get; private set; }

    public BuildingType ConstructionType;

    private bool _isConstructing = false, _constructionIsAllowed = false;
    private ThingOrientation _constructionOrientation;

    private void Start()
    {
        AvailableBuildings = new List<BuildingTypeEnum>(DataLibrary.BuildingTypes.Where(t => t.Value.CanBeConstructed).Select(x => x.Key));
    }

    private void Update()
    {
        if (!_isConstructing) return;
        if (Input.GetKeyDown(KeyCode.Q))
        {
            _constructionOrientation--;
            if (_constructionOrientation < 0)
                _constructionOrientation = (ThingOrientation)Enum.GetValues(typeof(ThingOrientation)).Length - 1;
            UpdateBlueprint();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            _constructionOrientation++;
            if (_constructionOrientation >= (ThingOrientation)Enum.GetValues(typeof(ThingOrientation)).Length)
                _constructionOrientation = 0;
            UpdateBlueprint();
        }

        var position = UnityHelper.GetMouseToWorldPosition();
        var tile = Engine.CurrentWorld.GetTile(position);
        if (_currentTile != tile) DrawConstructionBlueprint(tile);

        if (Input.GetMouseButtonDown(0) && _constructionIsAllowed)
        {
            foreach (var item in ConstructionType.ConstructionRecipe)
            {
                Player.Inventory.Remove(item.Item, item.Amount);
            }
            Engine.CreateBuilding(ConstructionType.Type, _constructionOrientation, _currentTile);
            EndConstructing();
        }
    }

    public void StartConstructing(BuildingTypeEnum type)
    {
        _isConstructing = true;
        ConstructionType = DataLibrary.BuildingTypes[type];
        _constructionOrientation = ThingOrientation.E;

        var mousePos = Input.mousePosition;
        mousePos.z = -1;
        var position = Camera.main.ScreenToWorldPoint(mousePos);
        var tile = Engine.CurrentWorld.GetTile(position);
        DrawConstructionBlueprint(tile);
    }

    public void EndConstructing()
    {
        if (!_isConstructing) return;

        _isConstructing = false;
        ConstructionType = null;
        _constructionOrientation = ThingOrientation.E;
        UndrawConstructionBlueprint();
    }

    public GameObject Blueprint;
    public SpriteRenderer BlueprintRenderer;

    private Tile _currentTile;

    public void DrawConstructionBlueprint(Tile tile)
    {
        _currentTile = tile;
        UpdateBlueprint();
    }

    private void UpdateBlueprint()
    {
        UpdateConstructionAllowance();
        UpdateBlueprintSprite();
        UpdateBlueprintColor();
        UpdateBlueprintPosition();
        Blueprint.SetActive(true);
    }

    private void UpdateConstructionAllowance()
    {
        _constructionIsAllowed = ConstructionIsAllowed(_currentTile);
    }

    private void UpdateBlueprintPosition()
    {
        var orientation = ConstructionType.IsRotatable ? _constructionOrientation : ThingOrientation.E;
        var thingCenter = TilemapHelper.GetThingCenter(_currentTile, ConstructionType.Type, orientation);
        Blueprint.transform.position = thingCenter;
    }

    private void UpdateBlueprintSprite()
    {
        var sprite = ConstructionType.GetSprite(_constructionOrientation);
        BlueprintRenderer.sprite = sprite;
    }

    private void UpdateBlueprintColor()
    {
        var isAllowed = _constructionIsAllowed ? 1 : 0;
        BlueprintRenderer.material.SetInt("_IsAllowed", isAllowed);
    }

    private void UndrawConstructionBlueprint()
    {
        Blueprint.SetActive(false);
        BlueprintRenderer.sprite = null;
    }

    private bool ConstructionIsAllowed(Tile tile)
    {
        var requiredItems = ConstructionType.ConstructionRecipe;
        var inventory = Player.Inventory;
        foreach (var item in requiredItems)
        {
            if (!inventory.HasItem(item.Item, item.Amount)) return false;
        }

        var tiles = TilemapHelper.GetOrientationTiles(_constructionOrientation, tile.X, tile.Y, ConstructionType.Width, ConstructionType.Height);
        if (!tiles.All(t => t.Building == null))
        {
            return false;
        }


        return true;
    }
}
