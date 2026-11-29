using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[DisallowMultipleComponent]
public sealed class EnemyMovement : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _moveSpeed = 3f;
    [SerializeField, Min(1f)] private float _turnSpeed = 540f;

    private Rigidbody _rigidbody;
    private Transform _destination;
    private Transform _facingTarget;
    private float _stoppingDistance;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void SetDestination(Transform target, float stoppingDistance)
    {
        _destination = target;
        _facingTarget = target;
        _stoppingDistance = Mathf.Max(0f, stoppingDistance);
    }

    public void SetFacingTarget(Transform target)
    {
        _facingTarget = target;
        _destination = null;
    }

    public void ClearDestination()
    {
        _destination = null;
        _facingTarget = null;
    }

    private void FixedUpdate()
    {
        if (_facingTarget != null)
        {
            Vector3 facingDirection = Vector3.ProjectOnPlane(
                _facingTarget.position - _rigidbody.position,
                Vector3.up);

            if (facingDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(facingDirection.normalized, Vector3.up);
                _rigidbody.MoveRotation(Quaternion.RotateTowards(
                    _rigidbody.rotation,
                    desiredRotation,
                    _turnSpeed * Time.fixedDeltaTime));
            }
        }

        if (_destination == null)
        {
            return;
        }

        Vector3 offset = Vector3.ProjectOnPlane(_destination.position - _rigidbody.position, Vector3.up);
        if (offset.magnitude <= _stoppingDistance)
        {
            return;
        }

        Vector3 movement = offset.normalized * (_moveSpeed * Time.fixedDeltaTime);
        _rigidbody.MovePosition(_rigidbody.position + movement);
    }
}
