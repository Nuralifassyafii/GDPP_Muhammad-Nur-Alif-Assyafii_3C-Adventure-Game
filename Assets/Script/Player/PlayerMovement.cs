using JetBrains.Annotations;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    private float movementSpeed;
    public float walkingSpeed;
    public float runningSpeed;
    public float crouchSpeed;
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

    private CapsuleCollider _capsuleCol;

    [SerializeField] private Transform _climbingCheck;
    [SerializeField] private EnumPlayer _enumPlayer;
    [SerializeField] private float _climbingdistance;
    [SerializeField] private LayerMask _climbingLayer;
    [SerializeField] private Vector3 _climbingOffset;
    [SerializeField] private float _climbingSpeed;
    private bool _isClimbing;

    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private CameraManager _cameraManager;
    private Rigidbody _rigidBody;

    private Animator _animator;

    private bool isCamera3rdPerson = true;

    public float _glidingSpeed;
    private bool _isGliding;
    [SerializeField] private float _airDrag;
    [SerializeField] private Vector3 _glideRotationSpeed;
    [SerializeField] private float _maxGlideRotationX;
    [SerializeField] private float _minGlideRotationX;

    private bool _isPunching;
    private int punchingCombo = 0;
    public float _resetComboInterval = 2f;
    private Coroutine _resetComboCoroutine;


    [SerializeField] private Transform _hitPosition;
    [SerializeField] private float _hitRadius;
    [SerializeField] private LayerMask _hitLayer;

    public PlayerAudioManager _playerAudioManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
        _capsuleCol = GetComponent<CapsuleCollider>();
        ChangeMovementSpeed(walkingSpeed);
        _enumPlayer = EnumPlayer.Stance;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isCamera3rdPerson = _cameraManager._cameraState == EnumCamera.ThirdPersonCamera;
        _animator.SetBool("Is3rdPerson",isCamera3rdPerson);
    }
    void Start()
    {
        InputManager.onMovementCheck += Walking;
        InputManager.onSprintCheck += Sprinting;
        InputManager.onJumpCheck += Jump;
        InputManager.OnClimbingCheck += isClimbing;
        InputManager.onCancelClimbingCheck += CancelClimbing;
        _cameraManager.onChangePrespective += ChangePrespective;
        InputManager.onCrouch += Crouch;
        InputManager.onGlide += StartGlide;
        InputManager.cancelGlide += CancelGlide;
        InputManager.OnPunching += Punching;
        InputManager.OnEscape += BackToMenu;
    }

    private void OnDestroy()
    {
        InputManager.onMovementCheck -= Walking;
        InputManager.onSprintCheck -= Sprinting;
        InputManager.onJumpCheck -= Jump;
        InputManager.OnClimbingCheck -= isClimbing;
        InputManager.onCancelClimbingCheck -= CancelClimbing;
        _cameraManager.onChangePrespective -= ChangePrespective;
        InputManager.onCrouch -= Crouch;
        InputManager.onGlide -= StartGlide;
        InputManager.cancelGlide -= CancelGlide;
        InputManager.OnPunching -= Punching;
        InputManager.OnEscape -= BackToMenu;
    }

    // Update is called once per frame
    void Update()
    {
        _isClimbing = _enumPlayer == EnumPlayer.Climb;
        Isgrounded();
        IsStairs();
    }

    private void Walking(Vector2 lookDirection)
    {
        Vector3 movementDirection;
        float rotationAngle;
        if (!_isClimbing)
        {
            if(lookDirection.magnitude >= 0.1)
            {
                if(_cameraManager._cameraState == EnumCamera.ThirdPersonCamera)
                {
                    rotationAngle = Mathf.Atan2(lookDirection.x, lookDirection.y) * Mathf.Rad2Deg + _cameraTransform.eulerAngles.y;
                    transform.rotation = Quaternion.Euler(0f,rotationAngle, 0f);
                    movementDirection = Quaternion.Euler(0f,rotationAngle,0f)*Vector3.forward;
                    _rigidBody.AddForce(movementDirection * movementSpeed * Time.deltaTime);
                    Vector3 velocity = new Vector3(_rigidBody.linearVelocity.x, 0, _rigidBody.linearVelocity.z);
                    _animator.SetFloat("Velocity", _rigidBody.linearVelocity.magnitude);
                }
                else
                {
                    transform.rotation = Quaternion.Euler(0f, _cameraTransform.eulerAngles.y, 0f);
                    Vector3 upDirection = lookDirection.y * transform.forward;
                    Vector3 sideDirection = lookDirection.x * transform.right;
                    movementDirection = upDirection + sideDirection;
                    _animator.SetFloat("VelocityX", _rigidBody.linearVelocity.x);
                    _animator.SetFloat("VelocityY", _rigidBody.linearVelocity.z);
                    _rigidBody.AddForce(movementDirection * movementSpeed * Time.deltaTime);
                }
                
            }
        }
        else if(_isClimbing)
        {
            if (lookDirection.magnitude >= 0.1)
            {
                Vector3 upDirection = lookDirection.y * transform.up;
                Vector3 sideDirection = lookDirection.x * transform.right;
                movementDirection = upDirection + sideDirection;
                _rigidBody.AddForce(movementDirection * Time.deltaTime * _climbingSpeed);
                _animator.SetFloat("ClimbingX",_rigidBody.linearVelocity.x);
                _animator.SetFloat("ClimbingY",_rigidBody.linearVelocity.y);
             }
        }
        else if (_isGliding)
        {
            Vector3 rotationDegree = transform.rotation.eulerAngles;
            rotationDegree.x += _glideRotationSpeed.x * lookDirection.y * Time.deltaTime;
            rotationDegree.x = Mathf.Clamp(rotationDegree.x,_minGlideRotationX,_maxGlideRotationX);
            rotationDegree.z += _glideRotationSpeed.z * lookDirection.x * Time.deltaTime;
            rotationDegree.y += _glideRotationSpeed.y * lookDirection.x * Time.deltaTime;
            transform.rotation = Quaternion.Euler(rotationDegree);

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
            _animator.SetBool("IsInGround", false);
            _rigidBody.AddForce(JumpDirection * jumpForce * Time.deltaTime);
            _animator.SetTrigger("TriggerJump");
        } 
    }

    public void Isgrounded()
    {

        _isGround = Physics.CheckSphere(_groundCheck.position, _checkRadius, groundLayer);
        _animator.SetBool("IsInGround", _isGround);
        if (_isGround)
        {
            CancelGlide();
        }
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

        if(isInfrontOfClimbingWall && !_isClimbing )
        {
            Vector3 offset = (transform.forward * _climbingOffset.z) + (Vector3.up * _climbingOffset.y);
            transform.position = hit.point - offset;
            _enumPlayer = EnumPlayer.Climb;
            _rigidBody.useGravity = false;
        }
        _animator.SetBool("IsClimb", _enumPlayer == EnumPlayer.Climb);
        _rigidBody.centerOfMass = new Vector3(0, 2.32f, 0);
        _cameraManager.TPSFieldOfView(100);
    }

    public void CancelClimbing()
    {
        _cameraManager.setWarpCamera(false);
        if (_isClimbing)
        {
            _enumPlayer = EnumPlayer.Stance;
            _rigidBody.useGravity = true;
            transform.position -= transform.forward;
        }
        _animator.SetBool("IsClimb", _enumPlayer == EnumPlayer.Climb);
        _rigidBody.centerOfMass = new Vector3(0, 0.93f, 0);
        _cameraManager.TPSFieldOfView(60);
    }

    public void ChangePrespective()
    {
        _animator.SetTrigger("Is3rdPerson");
    }

    public void Crouch(bool isCrouch)
    {
        _animator.SetBool("IsCrouch",isCrouch);
        _capsuleCol.height = isCrouch ? 1.40f : 1.98f;
        ChangeMovementSpeed(isCrouch ? crouchSpeed : walkingSpeed);
    }

    public void ChangeMovementSpeed(float speed)
    {
        movementSpeed = speed;
    }

    public void Gliding()
    {
        Vector3 playerRotation = transform.rotation.eulerAngles;
        float lift = playerRotation.x;
        Vector3 liftForce= transform.up * (lift * _airDrag);
        Vector3 forwardForce = transform.forward * _glidingSpeed;
        Vector3 totalForce = liftForce + forwardForce;
        _rigidBody.AddForce(totalForce * Time.deltaTime);
    }

    public void StartGlide()
    {
        if(_enumPlayer != EnumPlayer.Gliding && !_isGround)
        {
            _enumPlayer = EnumPlayer.Gliding;
            _animator.SetBool("IsGlide", _enumPlayer == EnumPlayer.Gliding);
            _playerAudioManager.PlayGliding();
        }
    }

    public void CancelGlide()
    {
        if (_enumPlayer == EnumPlayer.Gliding)
        {
            _enumPlayer = EnumPlayer.Stance;
            _animator.SetBool("IsGlide",_enumPlayer == EnumPlayer.Gliding);
            _playerAudioManager.StopPlayGliding();
        }
    }

    public void Punching()
    {
        if(!_isPunching && _enumPlayer == EnumPlayer.Stance)
        {
            _isPunching = true;
            if(punchingCombo < 3)
            {
                punchingCombo += 1;
            }
            else
            {
                punchingCombo = 1;
            }

            _animator.SetTrigger("TriggerPunch");
            _animator.SetInteger("PunchCombo", punchingCombo);
        }
    }

    public void EndPunching()
    {
        if (_isPunching)
        {
            _isPunching = false;

        }

        if(_resetComboCoroutine != null)
        {
            StopCoroutine(_resetComboCoroutine);
        }
        _resetComboCoroutine = StartCoroutine(ResetCombo());
    }

    public IEnumerator ResetCombo()
    {
        yield return new WaitForSeconds(_resetComboInterval);
        punchingCombo = 0;
    }

    public void Hit()
    {
        Collider[] HitObject = Physics.OverlapSphere(_hitPosition.position, _hitRadius, _hitLayer);

        
        for(int i = 0; i < HitObject.Length; i++)
        {
            Debug.Log(HitObject[i]);
            if(HitObject[i].gameObject != null)
            {
                Destroy(HitObject[i].gameObject);
            }
        }
    }

    public void BackToMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MainMenuScene");
    }
}
