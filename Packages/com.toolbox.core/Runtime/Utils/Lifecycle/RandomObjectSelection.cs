#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Each time it is enabled, shows one random object from a list and hides the others.</summary>
    public class RandomObjectSelection : MonoBehaviour
    {
        [SerializeField, FormerlySerializedAs("m_Objects")] private GameObject[] _objects = new GameObject[0];

        /// <summary>The objects to choose between.</summary>
        public GameObject[] Objects
        {
            get => _objects;
            set => _objects = value;
        }

        private void OnEnable()
        {
            if (_objects == null || _objects.Length == 0)
            {
                return;
            }

            int choice = Random.Range(0, _objects.Length);

            for (int i = 0; i < _objects.Length; i++)
            {
                if (i != choice && _objects[i])
                {
                    _objects[i].SetActive(false);
                }
            }

            if (_objects[choice])
            {
                _objects[choice].SetActive(true);
            }
        }
    }
}
