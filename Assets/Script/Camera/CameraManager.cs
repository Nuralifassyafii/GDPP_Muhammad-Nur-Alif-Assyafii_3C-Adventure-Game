using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{

    public EnumCamera _cameraState;
    public CinemachinePanTilt _cameraTilt;
    public CinemachineCamera _1stPersonCamera;
    public CinemachineCamera _3rdPersonCamera;

    public Action onChangePrespective;

    public InputManager _inputManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _inputManager.onSwitchCamera += SwitchCamera;
    }

    private void OnDestroy()
    {
        _inputManager.onSwitchCamera -= SwitchCamera;
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void setWarpCamera(bool isWarp)
    {
        Vector2 yAxis = new Vector2(-55, 55);
        Vector2 xAxis = new Vector2(-70, 70);
        if(isWarp)
        {
            _cameraTilt.PanAxis.Range = yAxis;
            _cameraTilt.TiltAxis.Range = xAxis;
            _cameraTilt.PanAxis.Wrap = false;
            _cameraTilt.TiltAxis.Wrap = false;
        }
        else
        {
            _cameraTilt.PanAxis.Range = new Vector2(-180,180);
            _cameraTilt.TiltAxis.Range = new Vector2(-180,180);
            _cameraTilt.PanAxis.Wrap = true;
        }
    }

    public void SwitchCamera()
    {
        onChangePrespective();
        if(_cameraState == EnumCamera.firstPersonCamera)
        {
            _cameraState = EnumCamera.ThirdPersonCamera;
            _3rdPersonCamera.gameObject.SetActive(true);
            _1stPersonCamera.gameObject.SetActive(false);
        }
        else
        {
            _cameraState = EnumCamera.firstPersonCamera;
            _3rdPersonCamera.gameObject.SetActive(false);
            _1stPersonCamera.gameObject.SetActive(true);
        }
    }

    public void TPSFieldOfView(float lens)
    {
        _3rdPersonCamera.Lens.FieldOfView = lens;
    }
}
