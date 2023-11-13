using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI; // remove

public class Terrain : MonoBehaviour
{
    public Tilemap Fog, Ground, Floor, Walls, Roof;

    public RawImage noise; //temp

    public TextMeshProUGUI persistence, lacunarity; // temp
}
