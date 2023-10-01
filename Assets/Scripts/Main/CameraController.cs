using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Camera Camera;

    public bool IsCameraLocked = true;

    private float _cameraSpeed = 6f;

    private const float _zoomSpeed = 1f, _minZoom = -6, _maxZoom = -1;

    private void Update()
    {
    }
    
    public void MoveCamera(Vector3 direction)
    {
        Camera.transform.localPosition += direction * _cameraSpeed * Time.deltaTime;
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
