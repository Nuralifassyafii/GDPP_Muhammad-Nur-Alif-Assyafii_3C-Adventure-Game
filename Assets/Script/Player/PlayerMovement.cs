using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private float movementSpeed;
    public float walkingSpeed;
    public float runningSpeed;
    public InputManager InputManager;
    [SerializeField] private float movementTransition=40;
    [SerializeField] private float jumpForce;

    [SerializeField] private Vector3 _upperOffset;
    [SerializeField] private float _upperForce;
    [SerializeField] private float _stepDistance;

    private bool _isGround;
    public LayerMask groundLayer;
    [SerializeField] private float _checkRadius;
    [SerializeField] private Transform _groundCheck;

    private bool isLowerOffest;
    private bool isUpperOffset;

    [SerializeField] private Transform _climbingCheck;
    [SerializeField] private EnumPlayer _enumPlayer;
    [SerializeField] private float _climbingdistance;
    [SerializeField] private LayerMask _climbingLayer;
    [SerializeField] private Vector3 _climbingOffset;
    [SerializeField] private float _climbingSpeed;

    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private CameraManager _cameraManager;
    private Rigidbody _rigidBody;

    private Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
        movementSpeed = walkingSpeed;
        _enumPlayer = EnumPlayer.Stance;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Start()
    {
        InputManager.onMovementCheck += Walking;
        InputManager.onSprintCheck += Sprinting;
        InputManager.onJumpCheck += Jump;
        InputManager.OnClimbingCheck += isClimbing;
        InputManager.onCancelClimbingCheck += CancelClimbing;
    }

    private void OnDestroy()
    {
        InputManager.onMovementCheck -= Walking;
        InputManager.onSprintCheck -= Sprinting;
        InputManager.onJumpCheck -= Jump;
        InputManager.OnClimbingCheck -= isClimbing;
        InputManager.onCancelClimbingCheck -= CancelClimbing;
    }

    // Update is called once per frame
    void Update()
    {
        Isgrounded();
        IsStairs();
    }

    private void Walking(Vector2 lookDirection)
    {
        bool isClimbing = _enumPlayer == EnumPlayer.Climb;
        Vector3 movementDirection;
        float rotationAngle;
        if (!isClimbing)
        {
            if(lookDirection.magnitude >= 0.1)
            {
                if(_cameraManager._cameraState == EnumCamera.ThirdPersonCamera)
                {
                    rotationAngle = Mathf.Atan2(lookDirection.x, lookDirection.y) * Mathf.Rad2Deg + _cameraTransform.eulerAngles.y;
                    transform.rotation = Quaternion.Euler(0f,rotationAngle, 0f);
                    movementDirection = Quaternion.Euler(0f,rotationAngle,0f)*Vector3.forward;
                    _rigidBody.AddForce(movementDirection * movementSpeed * Time.deltaTime);

                }
                else
                {
                    transform.rotation = Quaternion.Euler(0f, _cameraTransform.eulerAngles.y, 0f);
                    Vector3 upDirection = lookDirection.y * transform.forward;
                    Vector3 sideDirection = lookDirection.x * transform.right;
                    movementDirection = upDirection + sideDirection;
                    _rigidBody.AddForce(movementDirection * movementSpeed * Time.deltaTime);
                }

                Vector3 velocity = new Vector3(_rigidBody.linearVelocity.x, 0, _rigidBody.linearVelocity.z);
                _animator.SetFloat("Velocity", velocity.magnitude * lookDirection.magnitude);
            }
        }
        else
        {
            if (lookDirection.magnitude >= 0.1)
            {
                Vector3 upDirection = lookDirection.y * transform.up;
                Vector3 sideDirection = lookDirection.x * transform.right;
                movementDirection = upDirection + sideDirection;
                _rigidBody.AddForce(movementDirection * Time.deltaTime * _climbingSpeed);
             }
        }
    }

    private void Sprinting(bool isSprinting)
    {
        if(isSprinting)
        {
            if(movementSpeed < runningSpeed)
            {
                movementSpeed = movementSpeed + movementTransition * Time.deltaTime;
            }
        }
        else
        {
            if(movementSpeed > walkingSpeed)
            {
                movementSpeed = movementSpeed - movementTransition * Time.deltaTime;
            }
        }
    }

    private void Jump()
    {
        Vector3 JumpDirection = Vector3.up;

        if (_isGround)
        {
            _rigidBody.AddForce(JumpDirection * jumpForce * Time.deltaTime);
        } 
    }

    public void Isgrounded()
    {

        _isGround = Physics.CheckSphere(_groundCheck.position, _checkRadius, groundLayer);
    }

    public void IsStairs()
    {
        isLowerOffest = Physics.Raycast(_groundCheck.position, transform.forward, _stepDistance);
        isUpperOffset = Physics.Raycast(_groundCheck.position + _upperOffset, transform.forward, _stepDistance);

        if(!isUpperOffset && isLowerOffest)
        {
            _rigidBody.AddForce(0f, _upperForce *Time.deltaTime, 0f);
        }
    }

    public void isClimbing()
    {
        _cameraManager.setWarpCamera(true);
        bool isInfrontOfClimbingWall = Physics.Raycast(
            _climbingCheck.position, transform.forward, out RaycastHit hit, _climbingdistance, _climbingLayer);

        bool isClimbing = _enumPlayer == EnumPlayer.Climb;

        if(isInfrontOfClimbingWall && !isClimbing )
        {
            Vector3 offset = (transform.forward * _climbingOffset.z) + (Vector3.up * _climbingOffset.y);
            transform.position = hit.point - offset;
            _enumPlayer = EnumPlayer.Climb;
            _rigidBody.useGravity = false;
        }
        _cameraManager.TPSFieldOfView(100);
    }

    public void CancelClimbing()
    {
        _cameraManager.setWarpCamera(false);
        if (_enumPlayer == EnumPlayer.Climb)
        {
            _enumPlayer = EnumPlayer.Stance;
            _rigidBody.useGravity = true;
            transform.position -= transform.forward;
        }
        _cameraManager.TPSFieldOfView(60);
    }
}
