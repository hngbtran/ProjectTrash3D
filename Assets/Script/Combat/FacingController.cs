using UnityEngine;

[DisallowMultipleComponent]
public sealed class FacingController : MonoBehaviour
{
    [SerializeField, Min(1f)] private float _turnSpeed = 720f;

    private Rigidbody _rigidbody;
    private Vector3 _desiredDirection;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void SetDesiredDirection(Vector3 direction)
    {
        _desiredDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
    }

    private void FixedUpdate()
    {
        if (_desiredDirection.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        Quaternion desiredRotation = Quaternion.LookRotation(_desiredDirection.normalized, Vector3.up);
        Quaternion nextRotation = Quaternion.RotateTowards(
            _rigidbody != null ? _rigidbody.rotation : transform.rotation,
            desiredRotation,
            _turnSpeed * Time.fixedDeltaTime);

        if (_rigidbody != null)
        {
            _rigidbody.MoveRotation(nextRotation);
        }
        else
        {
            transform.rotation = nextRotation;
        }
    }
}
