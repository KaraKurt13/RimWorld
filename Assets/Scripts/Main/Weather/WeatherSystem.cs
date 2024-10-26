using Assets.Scripts.Helpers;
using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

namespace Assets.Scripts.Main.Weather
{
    public class WeatherSystem : MonoBehaviour
    {
        public WeatherType CurrentWeather { get; private set; }

        public ParticleSystem RainParticles, SnowParticles, FogParticles;

        private Dictionary<WeatherParticlesType, ParticleSystem> _weatherParticles;

        private void Awake()
        {
            _weatherParticles = new()
            {
                { WeatherParticlesType.Rain, RainParticles },
                { WeatherParticlesType.Snow, SnowParticles },
                { WeatherParticlesType.Fog, FogParticles },
            };
        }

        public int TicksForNextWeatherUpdate = 1;
        private int _minTicksForWeatherUpdate = TimeController.TicksPerGameHour * 24, _maxTicksForWeatherUpdate = TimeController.TicksPerGameHour * 96;

        public void Tick()
        {
            TicksForNextWeatherUpdate--;
            if (TicksForNextWeatherUpdate <= 0)
            {
                UpdateWeather();
                TicksForNextWeatherUpdate = Random.Range(_minTicksForWeatherUpdate, _maxTicksForWeatherUpdate);
            }
            if (CurrentWeather.Precipitation != PrecipitationTypeEnum.None) PrecipitationTick();
        }

        public void Init()
        {
            var rainShape = RainParticles.shape;
            var snowShape = SnowParticles.shape;
            rainShape.scale = Find.Engine.Terrain._ground.localBounds.size;
            snowShape.scale = Find.Engine.Terrain._ground.localBounds.size;
            RainParticles.transform.localPosition = Find.Engine.Terrain._ground.cellBounds.center * Constants.TileSize;
            SnowParticles.transform.localPosition = Find.Engine.Terrain._ground.cellBounds.center * Constants.TileSize;

            CurrentWeather = DataLibrary.WeatherTypes[WeatherTypeEnum.Sunny];
            TicksForNextWeatherUpdate = Random.Range(_minTicksForWeatherUpdate, _maxTicksForWeatherUpdate);
        }

        private void UpdateWeather()
        {
            var possibleWeathers = DataLibrary.WeatherTypes.Values
                .Where(t => t.Requirements == null || t.Requirements.IsFulfilled())
                .ToList();
            var newWeather = possibleWeathers.Random();
            SetWeather(newWeather.Type);
        }

        public void SetWeather(WeatherTypeEnum weather)
        {
            if (weather == CurrentWeather?.Type) return;

            CurrentWeather.Modifiers?.Unapply();
            if (_weatherParticles.TryGetValue(CurrentWeather.ParticlesType, out var currentSystem))
            {
                StartCoroutine(StopParticleSystem(currentSystem));
            }
            CurrentWeather = DataLibrary.WeatherTypes[weather];
            CurrentWeather.Modifiers?.Apply();
            UpdateWeatherParticles();
            if (CurrentWeather.Precipitation != PrecipitationTypeEnum.None)
            {
                SetRandomPrecipitationUpdateTime();
                _precipitationTileBase = DataLibrary.TileSprites.PrecipitationTiles[CurrentWeather.Precipitation];
                _precipitationIntensity = CurrentWeather.PrecipitationIntensity;
                _precipitationTarget = _precipitationIntensity;
            }
            
        }

        private void UpdateWeatherParticles()
        {
            if (!_weatherParticles.TryGetValue(CurrentWeather.ParticlesType, out var particleSystem)) return;
            particleSystem.Play();
            particleSystem.gameObject.SetActive(true);
        }

        private void DisableAllParticles()
        {
            RainParticles.Stop();
            RainParticles.gameObject.SetActive(false);
            SnowParticles.Stop();
            SnowParticles.gameObject.SetActive(false);
        }

        private IEnumerator StopParticleSystem(ParticleSystem system)
        {
            system.Stop();
            while (system.IsAlive())
            {
                yield return null;
            }
            system.gameObject.SetActive(false);
        }

        private int _minTicksForPrecipitationUpdate = TimeController.TicksPerSecond * 4, _maxTicksForPrecipitationUpdate = TimeController.TicksPerSecond * 6;

        private int _ticksTillPrecipitationUpdate;

        private void PrecipitationTick()
        {
            _ticksTillPrecipitationUpdate--;
            if (_ticksTillPrecipitationUpdate <= 0)
            {
                PrecipitationUpdate();
                SetRandomPrecipitationUpdateTime();
            }
        }

        [SerializeField] Tilemap _precipitationTilemap;
        private TileBase _precipitationTileBase;
        private float _precipitationIntensity = 0f;
        private float _precipitationTarget;
 
        private void PrecipitationUpdate()
        {
            var allChunks = new List<Chunk>();
            while (allChunks.Count == 0)
            {
                allChunks = Find.CurrentWorld.Chunks
                    .Where(c => c.PrecipitationAffectedTiles
                    .Any(t => t.PrecipitationValue < _precipitationTarget))
                    .ToList();
                
                if (allChunks.Count == 0)
                {
                    _precipitationTarget += _precipitationIntensity;
                    if (_precipitationTarget > 1 + _precipitationIntensity) return;
                }
            }
            Debug.Log(allChunks.Count);
            var allTiles = allChunks.SelectMany(c => c.PrecipitationAffectedTiles).ToList();
            var overallCount = allTiles.Count;
            var tiles = allTiles.Where(t => t.PrecipitationValue < _precipitationTarget).ToList();

            // Треба ділити більш точно, так як постііно залишається кілька тайлів із-за чого спрацьовує ще один апдейт на цей шар
            var randomTiles = tiles.Random(Mathf.CeilToInt(overallCount / 2));
            var vectors = randomTiles.Select(t => new Vector3Int(t.X, t.Y)).ToArray();
            var tileBases = GetTilebasesArray(vectors.Count());

            _precipitationTilemap.SetTiles(vectors, tileBases);
            var color = Color.white;
            for (int i = 0; i < randomTiles.Count; i++)
            {
                var tile = randomTiles[i];
                tile.PrecipitationValue = _precipitationTarget;
                color.a = tile.PrecipitationValue;
                _precipitationTilemap.SetColor(new Vector3Int(tile.X, tile.Y), color);
            }
            //StartCoroutine(DistributePrecipitation(randomTiles.ToList()));  
        }
        
        private void SetRandomPrecipitationUpdateTime()
        {
            _ticksTillPrecipitationUpdate = Random.Range(_minTicksForPrecipitationUpdate, _maxTicksForPrecipitationUpdate);
        }

        // refactor, not working
        private IEnumerator DistributePrecipitation(List<Tile> tiles)
        {
            var color = Color.white;
            var dividedList = tiles.Split(2);
            for (int i = 0; i < dividedList.Count; i++)
            {
                var tileList = dividedList[i];
                var vectors = tileList.Select(t => new Vector3Int(t.X, t.Y)).ToArray();
                var tileBases = GetTilebasesArray(vectors.Count());
                _precipitationTilemap.SetTiles(vectors, tileBases);
                for (int j = 0; j < tileList.Count; j++)
                {
                    var tile = tileList[i];
                    tile.PrecipitationValue = 1;
                    color.a = tile.PrecipitationValue;
                    _precipitationTilemap.SetColor(new Vector3Int(tile.X, tile.Y), color);
                }

                yield return new WaitForSeconds(0.5f);
            }
        }

        private TileBase[] GetTilebasesArray(int count)
        {
            TileBase[] tiles = new TileBase[count];
            for (int i = 0; i < tiles.Length; i++)
            {
                tiles[i] = _precipitationTileBase;
            }

            return tiles;
        }
    }
}