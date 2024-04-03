using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class NoiseHelper
{
    public static float[,] GeneratePerlinNoise(int width, int height) // add noise settings to TerrainSettings
    {
        var noiseMatrix = new float[width, height];
        var texture = new Texture2D(width, height);
        var offset = new Vector2();
        var scale = 30f;
        var octaves = 3;
        var persistence = 0.05f;
        var lacunarity = 8f;
        //Engine.Terrain.lacunarity.text = "lacunarity = " + lacunarity;
        //Engine.Terrain.persistence.text = "persistence = " + persistence;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var sampleX = (x + offset.x) / scale;
                var sampleY = (y + offset.y) / scale;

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
                if (noiseValue > 0.65)
                {
                    //Engine.CreateWall(GetTile(x - _widthOffset, y - _heightOffset), BuildingTypeEnum.RockWall, Engine.Resources.BiomeResources.BasicStone);
                }

            }
        }
        texture.Apply();
        return noiseMatrix;
        //Engine.Terrain.noise.texture = texture;
    }

}
