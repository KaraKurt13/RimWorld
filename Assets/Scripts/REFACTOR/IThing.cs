using Assets.Scripts.Craft;
using Assets.Scripts.Main;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Infrastructure;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace REFACTOR
{
    #region Buildings
    public class BuildingType : IThingType
    {
        #region General
        public string Name { get; set; }

        public string Description { get; set; }

        public Sprite Sprite { get; set; }

        public bool IsDestructible { get; set; }

        public bool IsObstacle { get; set; } = false;

        public bool IsRotatable { get; set; } = false;

        public float MaxDurability { get; set; } = 100f;
        #endregion General

        public bool CanBeConstructed { get; set; } = true;

        public List<ItemRequirement> ConstructionRecipe { get; set; } = new();

        public ThingTypeEnum Type { get; set; }

        public ThingCategoryEnum ThingCategory { get; set; }

        public bool AutorotationRequired { get; set; } = false;

        public List<string> AltStateNames { get; set; } = new();

        public PropertyEnum PropertyType { get; set; }

        public dynamic PropertyParameters { get; set; }

        public float Durability { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public GameObject Prefab;

        public Sprite Sprite_N, Sprite_W, Sprite_S;

        public Sprite GetSprite(ThingOrientation orientation = ThingOrientation.E)
        {
            if (!IsRotatable) return Sprite;

            switch (orientation)
            {
                case ThingOrientation.E:
                    return Sprite;
                case ThingOrientation.N:
                    return Sprite_N;
                case ThingOrientation.W:
                    return Sprite_W;
                case ThingOrientation.S:
                    return Sprite_S;
            }
            return null;
        }
    }


    public class Building : Thing<BuildingType>, ISelectable
    {
        public Property Property { get; set; }

        public bool IsSelected { get; set; }
    }

    #endregion Building

    public class ItemType : IThingType
    {
        #region General
        public string Name { get; set; }

        public string Description { get; set; }

        public Sprite Sprite { get; set; }

        public bool IsDestructible { get; set; }

        public bool IsObstacle { get; set; } = false;

        public bool IsRotatable { get; set; } = false;

        public float MaxDurability { get; set; } = 100f;
        #endregion General

        public ItemTypeEnum Type { get; set; }

        public ItemCategoryTypeEnum Category { get; set; }

        public ItemRarity Rarity { get; set; }

        public ItemUsageBase Usage { get; set; }

        public string SpritePath { get; set; }

        public int MaxStackCount { get; set; }

        public bool IsStackable { get; set; }

        public CraftRecipe CraftRecipe { get; set; }
    }


    public abstract class Thing<IThingType> : MonoBehaviour
    {
        public Engine Engine;

        public int Width { get; set; }

        public int Height { get; set; }

        public IThingType Type { get; set; }

        public Dictionary<string, Sprite> AltStateSprites { get; set; }

        public ThingOrientation Orientation { get; set; }

        public List<Tile> Tiles { get; set; }

        public float Durability { get; set; }

        public SpriteRenderer Renderer;
    }

    #region Plant

    public class PlantType : IThingType, ISelectable
    {
        #region General
        public string Name { get; set; }

        public string Description { get; set; }

        public Sprite Sprite { get; set; }

        public bool IsDestructible { get; set; }

        public bool IsObstacle { get; set; } = false;

        public bool IsRotatable { get; set; } = false;

        public float MaxDurability { get; set; } = 100f;
        #endregion General

        public PlantTypeEnum Type { get; set; }

        public int GrowthTimeInSeconds { get; set; }

        public int GrowthTimeInTicks { get => GrowthTimeInSeconds * TimeController.TicksPerSecond; }

        public int MinTemperature { get; set; }

        public int MaxTemperature { get; set; }

        public List<ItemDrop> Drop { get; set; } = new();

        public bool IsSelected { get; set; }

        public Sprite Stage1, Stage2, Stage3;
    }


    public class Plant : Thing<PlantType>
    {
        public Hydroponics RelatedHydroponics;

        public PlantGrowthStage GrowthStage { get; private set; }

        public PlantStatus WitherStatus { get; private set; }

        public int CurrentGrowthTick;

        private int _stage2GrowthTick;

        private bool _isGrowing = false, _isOxygenSatisfied = true;

        private float _oxygenConsumingValue = 0.1f;

        public void StartGrowing()
        {
            CurrentGrowthTick = 0;
            _stage2GrowthTick = Type.GrowthTimeInTicks / 2;
            SetGrowthStage(PlantGrowthStage.Seedling);
            _isGrowing = true;
        }

        private void FixedUpdate()
        {
            if (_isGrowing)
                GrowthTick();
        }

        public void GrowthTick()
        {
            UpdateStatus();
            if (WitherStatus != PlantStatus.None)
            {
                WitherTick();
                return;
            }

            CurrentGrowthTick++;
            if (CurrentGrowthTick == _stage2GrowthTick)
            {
                SetGrowthStage(PlantGrowthStage.GrowingSprout);
            }
            if (CurrentGrowthTick == Type.GrowthTimeInTicks)
            {
                _isGrowing = false;
                SetGrowthStage(PlantGrowthStage.MaturePlant);
            }
        }

        private float _durablityLossPerTick = 0.1f;

        private void UpdateStatus()
        {
            if (!_isOxygenSatisfied)
            {
                WitherStatus = PlantStatus.OxygenDeficit;
                return;
            }

            var tile = Tiles.Single();
            var hydroponics = tile.Thing.Property as Hydroponics;

            if (!hydroponics.IsPowered)
            {
                WitherStatus = PlantStatus.NoPoweredHydroponics;
                return;
            }

            if (tile.Temperature > Type.MaxTemperature || tile.Temperature < Type.MinTemperature)
            {
                WitherStatus = PlantStatus.WrongTemperature;
                return;
            }

            WitherStatus = PlantStatus.None;
        }

        private void WitherTick()
        {
            Durability -= _durablityLossPerTick;
            if (Durability <= 0)
            {
                //Destroy();
            }
        }

        public void SetGrowthStage(PlantGrowthStage stage)
        {
            GrowthStage = stage;
            Renderer.sprite = GetActualSprite();
        }

        public void ConsumeOxygen()
        {
            var tile = Tiles.Single();
            if (tile.OxygenValue < 0.1f)
            {
                _isOxygenSatisfied = false;
                return;
            }

            tile.DecreaseOxygen(_oxygenConsumingValue);
            _isOxygenSatisfied = true;
        }

        public Sprite GetActualSprite()
        {
            switch (GrowthStage)
            {
                case PlantGrowthStage.Seedling:
                    return Type.Stage1;
                case PlantGrowthStage.GrowingSprout:
                    return Type.Stage2;
                case PlantGrowthStage.MaturePlant:
                    return Type.Stage3;
            }

            return null;
        }

        private void Start()
        {
            Renderer = GetComponent<SpriteRenderer>();
            Durability = 100f;
        }

       /* public override void Destroy()
        {
            Engine.Plants.Remove(this);
            Destroy(this.gameObject);
        }*/
    }

    #endregion Plant

    public class NewTile
    {
        public int X { get; }

        public int Y { get; }

        public Building Building { get; set; }

        public Plant Plant { get; set; }

        public Vector2 Center { get; }

        public FloorTypeEnum FloorType;

        public GroundTypeEnum GroundType;

        public RoofTypeEnum RoofType; // Roof as Thing?
    }

}