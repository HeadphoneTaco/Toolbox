#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Spins this object around the centre of a renderer at a random speed and, unless an axis is given, a random axis.
    /// Derived from CoreUtils RandomRotate. CoreUtils used the renderer before falling back to a child renderer, so an
    /// empty field threw in Start; the fallback now runs first, and with no renderer anywhere it spins around its own position.
    /// </summary>
    public class RandomRotate : MonoBehaviour
    {
        [FormerlySerializedAs("m_Renderer")]
        [SerializeField] private Renderer? _renderer;

        [FormerlySerializedAs("m_MinSpeed")]
        [SerializeField] private float _minSpeed = 5;

        [FormerlySerializedAs("m_MaxSpeed")]
        [SerializeField] private float _maxSpeed = 10;

        [FormerlySerializedAs("m_AxisOverride")]
        [SerializeField] private Vector3 _axisOverride = Vector3.zero;

        [FormerlySerializedAs("m_Pivot")]
        [SerializeField, ReadOnly] private Vector3 _pivot;

        [FormerlySerializedAs("m_Axis")]
        [SerializeField, ReadOnly] private Vector3 _axis;

        [FormerlySerializedAs("m_Speed")]
        [SerializeField, ReadOnly] private float _speed;

        public Vector3 AxisOverride => _axisOverride;

        public Renderer? Renderer => _renderer;

        private void Reset()
        {
            _renderer = GetComponentInChildren<Renderer>();
            gameObject.isStatic = false;
        }

        private void Start()
        {
            _renderer = _renderer != null ? _renderer : GetComponentInChildren<Renderer>();
            if (_renderer != null)
            {
                _renderer.gameObject.isStatic = false;
                _pivot = _renderer.bounds.center;
            }
            else
            {
                _pivot = transform.position;
            }

            _axis = GetAxis();
            _speed = Random.Range(_minSpeed, _maxSpeed);
        }

        private Vector3 GetAxis()
        {
            return _axisOverride.magnitude > 0 ? transform.TransformDirection(_axisOverride) : new Vector3(Random.value, Random.value, Random.value);
        }

        private void Update()
        {
            transform.RotateAround(_pivot, _axis, _speed * Time.deltaTime);
        }
    }
}
