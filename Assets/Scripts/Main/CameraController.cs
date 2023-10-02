using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraController : MonoBehaviour
{
    public Camera Camera;

    public bool IsCameraLocked = true;

    private float _cameraSpeed = 6f;

    private const float _zoomSpeed = 1f, _minZoom = -6, _maxZoom = -1;

    public Tilemap TileGrid;

    private float _width = WorldSettings.MapWidth * Constants.TileSize / 2;

    private float _height = WorldSettings.MapHeight * Constants.TileSize / 2;

    private void Update()
    {
    }
    
    public void MoveCamera(Vector3 direction)
    {
        var cameraPos = Camera.transform.position;
        var newX = Mathf.Clamp(cameraPos.x + direction.x * _cameraSpeed * Time.deltaTime, -_width, _width);
        var newY = Mathf.Clamp(cameraPos.y + direction.y * _cameraSpeed * Time.deltaTime, -_height, _height);
        var newPos = new Vector3(newX, newY, cameraPos.z);
        Camera.transform.position = newPos;
    }

    public void ScrollCamera(float scrollValue)
    {
        var cameraPos = Camera.transform.position;
        var newZ = Mathf.Clamp(cameraPos.z - scrollValue * _zoomSpeed, _minZoom, _maxZoom);    
        Camera.transform.position = new Vector3(cameraPos.x, cameraPos.y, newZ);
    }

    public void LockCameraOnPlayer()
    {
        Camera.transform.localPosition = new Vector3(0, 0, -3);
    }

    public void ToggleCameraLock()
    {
        IsCameraLocked = !IsCameraLocked;

        if(IsCameraLocked)
        {
            LockCameraOnPlayer();
        }
    }
}
