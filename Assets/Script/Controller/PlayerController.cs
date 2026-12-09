using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private InputActionAsset _inputActions;

    private Rigidbody _rb;
    private InputActionMap _playerActionMap;
    private InputAction _moveAction;
    private InputAction _attackAction;
    private TargetingComponent _targeting;
    private FacingController _facing;
    private PlayerCombat _combat;
    private bool _inputReady;
    private Vector2 _moveInput;
    private Vector3 _moveDirection;

    //* State variables for animation
    private bool _isWalking;
    private bool _isJumping;
    private bool _isIdle;
    private bool _isAttacking;
    private bool _isDead;
    private bool _isTakingDamage;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        _rb.constraints &= ~RigidbodyConstraints.FreezeRotationY;

        Health health = GetOrAddComponent<Health>();
        health.SetTeam(CombatTeam.Player);

        _targeting = GetOrAddComponent<TargetingComponent>();
        _facing = GetOrAddComponent<FacingController>();
        _combat = GetOrAddComponent<PlayerCombat>();
    }

    private void OnEnable()
    {
        if (_inputActions == null)
        {
            Debug.LogError("Assign the Input Actions asset in the Inspector.", this);
            _inputReady = false;
            return;
        }

        _playerActionMap = _inputActions.FindActionMap("Player");
        if (_playerActionMap == null)
        {
            Debug.LogError("The Input Actions asset must contain a 'Player' action map.", this);
            _inputReady = false;
            return;
        }

        _moveAction = _playerActionMap.FindAction("Move", false);
        _attackAction = _playerActionMap.FindAction("Attack", false);

        if (_moveAction == null || _attackAction == null)
        {
            Debug.LogError("The Player action map must contain 'Move' and 'Attack' actions.", this);
            _inputReady = false;
            return;
        }

        _attackAction.performed += OnAttackPerformed;
        _playerActionMap.Enable();
        _inputReady = true;
    }

    private void OnDisable()
    {
        if (_attackAction != null)
        {
            _attackAction.performed -= OnAttackPerformed;
        }

        _inputReady = false;
        _playerActionMap?.Disable();
    }

    private void Update()
    {
        if (!_inputReady)
        {
            return;
        }

        _moveInput = Vector2.ClampMagnitude(_moveAction.ReadValue<Vector2>(), 1f);
        _moveDirection = GetCameraRelativeDirection(_moveInput);

        Transform target = _targeting.CurrentTarget;
        Vector3 facingDirection = target != null
            ? target.position - transform.position
            : _moveDirection;

        if (facingDirection.sqrMagnitude > 0.0001f)
        {
            _facing.SetDesiredDirection(facingDirection);
        }
    }

    private void FixedUpdate()
    {
        if (!_inputReady)
        {
            return;
        }

        Vector3 horizontalVelocity = _moveDirection * _speed;
        if (_rb.isKinematic)
        {
            if (horizontalVelocity.sqrMagnitude > 0.0001f)
            {
                _rb.MovePosition(_rb.position + horizontalVelocity * Time.fixedDeltaTime);
            }

            return;
        }

        Vector3 velocity = _rb.linearVelocity;
        velocity.x = horizontalVelocity.x;
        velocity.z = horizontalVelocity.z;
        _rb.linearVelocity = velocity;
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        _combat.TryAttack(_targeting.CurrentTarget);
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        if (input.sqrMagnitude <= 0.0001f)
        {
            return Vector3.zero;
        }

        Transform cameraTransform = Camera.main != null ? Camera.main.transform : null;
        if (cameraTransform == null)
        {
            return new Vector3(input.x, 0f, input.y).normalized;
        }

        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        return Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
    }

    private T GetOrAddComponent<T>() where T : Component
    {
        T component = GetComponent<T>();
        return component != null ? component : gameObject.AddComponent<T>();
    }
}
