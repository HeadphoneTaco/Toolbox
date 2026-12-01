#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Keeps a rigidbody spinning at a fixed angular velocity. Derived from CoreUtils RotateRigidbody.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class RotateRigidbody : MonoBehaviour
    {
        [FormerlySerializedAs("m_Rigidbody")]
        [SerializeField] private Rigidbody? _rigidbody;

        [FormerlySerializedAs("m_AngularVelocity")]
        [SerializeField] private Vector3 _angularVelocity = Vector3.up * 100;

        private void Start()
        {
            _rigidbody = _rigidbody != null ? _rigidbody : GetComponent<Rigidbody>();

            // Unity caps a rigidbody's spin at maxAngularVelocity (7 by default), far below the 100 this defaults to.
            _rigidbody.maxAngularVelocity = Mathf.Max(_rigidbody.maxAngularVelocity, _angularVelocity.magnitude);
        }

        private void Update()
        {
            _rigidbody!.angularVelocity = _angularVelocity;
        }

        private void Reset()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }
    }
}
