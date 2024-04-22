using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class NoiseHelper
{
    public static float[,] GeneratePerlinNoise(int width, int height, TerrainTypeEnum terrainType, float seed) // add noise settings to TerrainSettings
    {
        var noiseMatrix = new float[width, height];
        var texture = new Texture2D(width, height);
        var terrainSettings = DataLibrary.TerrainTypeSettings[terrainType];
        //var offset = new Vector2();
        var persistence = terrainSettings.Persistence;
        var lacunarity = terrainSettings.Lacunarity;
        var scale = terrainSettings.Scale;
        var octaves = terrainSettings.Octaves;
        //Engine.Terrain.lacunarity.text = "lacunarity = " + lacunarity;
        //Engine.Terrain.persistence.text = "persistence = " + persistence;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var sampleX = (x + seed) / scale;
                var sampleY = (y + seed) / scale;

                var noiseValue = 0f;
                var amplitude = 1f;
                var frequency = 1f;

                for (int i = 0; i < octaves; i++)
                {
                    float perlinValue = Mathf.PerlinNoise((sampleX * frequency), (sampleY * frequency));
                    noiseValue += perlinValue * amplitude;
                    amplitude *= persistence;
                    frequency *= lacunarity;
                }
                Color color = new Color(noiseValue, noiseValue, noiseValue);
                texture.SetPixel(x, y, color);
                noiseMatrix[x,y] = noiseValue;
            }
        }
        texture.Apply();
        return noiseMatrix;
        //Engine.Terrain.noise.texture = texture;
    }

    public static float[,] GenerateBiomeNoise(int width, int height, TerrainTypeEnum terrainType, float seed)
    {
        var map = GeneratePerlinNoise(width, height, terrainType, seed);
        for (int i = 0; i <= height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                map[i,j] = 1f * map[1 * i, 1 * j]
                +0.5f * map[2 * i, 2 * j]
                +0.25f * map[4 * i, 4 * j];
            }
        }
        return map;
    }

}
