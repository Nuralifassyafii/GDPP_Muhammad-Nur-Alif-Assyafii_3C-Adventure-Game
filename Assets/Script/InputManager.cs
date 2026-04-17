using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Action<Vector2> onMovementCheck;
    public Action<bool> onSprintCheck;
    public Action OnClimbingCheck;
    public Action onJumpCheck;
    public Action onCancelClimbingCheck;
    public Action onSwitchCamera;
    public Action<bool> onCrouch;
    public Action onGlide;
    public Action cancelGlide;
    public Action OnPunching;
    public Action OnEscape;

    bool isCrouching = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        checkKey(KeyCode.Space, "Jump");
        checkKey(KeyCode.LeftShift, "Sprint");
        checkKey(KeyCode.E, "Climbing");
        checkKey(KeyCode.C, "CancelClimbing");
        checkKey(KeyCode.Q, "SwitchCamera");
        checkKey(KeyCode.LeftControl, "Crouch");
        checkKey(KeyCode.RightControl, "Crouch");
        checkKey(KeyCode.G, "Glide");
        checkKey(KeyCode.Mouse0, "Punching");
        checkKey(KeyCode.Escape, "Escape");
        CheckMovement();
    }

    private void CheckMovement()
    {
        float _vertical = Input.GetAxis("Vertical");
        float _horizontal = Input.GetAxis("Horizontal");

        Vector2 lookDirection = new Vector2(_horizontal, _vertical);
        if(onMovementCheck != null)
        {
            onMovementCheck(lookDirection);
        }
    }

    private void checkKey(KeyCode keyCodeName, string KeyName)
    {
        bool isKeyPressed = Input.GetKeyDown(keyCodeName);
        switch (KeyName)
        {
            case "Jump":
                if (isKeyPressed)
                {
                    onJumpCheck();
                }
                    break;
            case "Sprint":
                if(onSprintCheck != null)
                {
                    if (Input.GetKey(keyCodeName))
                    {
                        onSprintCheck(true);
                    }
                    else
                    {
                        onSprintCheck(false);
                    }
                }
                break;
            case "Climbing":
                if (isKeyPressed)
                {
                    OnClimbingCheck();
                }
                break;
            case "CancelClimbing":
                if (isKeyPressed)
                {
                    if (OnClimbingCheck != null)
                    {
                        onCancelClimbingCheck();
                    }
                    if(OnClimbingCheck != null)
                    {
                        cancelGlide();
                    }
                }
                break;
            case "SwitchCamera":
                if (isKeyPressed)
                {
                    onSwitchCamera();
                }
                break;
            case "Crouch":
                if (isKeyPressed)
                {
                    isCrouching = !isCrouching;
                    onCrouch(isCrouching);
                }
                break;
            case "Glide":
                if (isKeyPressed)
                {
                    if(onGlide != null)
                    {
                        onGlide();
                    }
                }
                break;
            case "Punching":
                if (isKeyPressed)
                {
                    OnPunching();
                }
                break;
            case "Escape":
                if (isKeyPressed)
                {
                    OnEscape();
                }
                break;
            default:
                Debug.Log("key tidak ditemukan");
                break;

        }
    }
}
