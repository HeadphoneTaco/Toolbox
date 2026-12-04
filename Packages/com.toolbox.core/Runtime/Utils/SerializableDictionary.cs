#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// A hash dictionary Unity can serialize. It stores its hash table in parallel arrays (the layout of the
    /// .NET Dictionary), so the table round-trips through Unity's serializer. The serialized field names keep
    /// their CoreUtils <c>m_</c> names through <see cref="FormerlySerializedAsAttribute"/>, so existing assets still load.
    /// </summary>
    [Serializable, DebuggerDisplay("Count = {Count}")]
    public class SerializableDictionary<TKey, TValue> : IDictionary<TKey, TValue> where TKey : notnull
    {
        [SerializeField, HideInInspector, FormerlySerializedAs("m_Buckets")] private int[] _buckets = null!;
        [SerializeField, HideInInspector, FormerlySerializedAs("m_HashCodes")] private int[] _hashCodes = null!;
        [SerializeField, HideInInspector, FormerlySerializedAs("m_Next")] private int[] _next = null!;
        [SerializeField, HideInInspector, FormerlySerializedAs("m_Count")] private int _count;
        [SerializeField, HideInInspector, FormerlySerializedAs("m_Version")] private int _version;
        [SerializeField, HideInInspector, FormerlySerializedAs("m_FreeList")] private int _freeList;
        [SerializeField, HideInInspector, FormerlySerializedAs("m_FreeCount")] private int _freeCount;
        [SerializeField, HideInInspector, FormerlySerializedAs("m_Keys")] private TKey[] _keys = null!;
        [SerializeField, HideInInspector, FormerlySerializedAs("m_Values")] private TValue[] _values = null!;

        private readonly IEqualityComparer<TKey> _comparer;

        public SerializableDictionary() : this(0, null) { }

        public SerializableDictionary(int capacity) : this(capacity, null) { }

        public SerializableDictionary(IEqualityComparer<TKey>? comparer) : this(0, comparer) { }

        public SerializableDictionary(int capacity, IEqualityComparer<TKey>? comparer)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            Initialize(capacity);

            _comparer = comparer ?? EqualityComparer<TKey>.Default;
        }

        public SerializableDictionary(IDictionary<TKey, TValue> dictionary) : this(dictionary, null) { }

        public SerializableDictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey>? comparer)
            : this(dictionary != null ? dictionary.Count : 0, comparer)
        {
            if (dictionary == null)
            {
                throw new ArgumentNullException(nameof(dictionary));
            }

            foreach (KeyValuePair<TKey, TValue> current in dictionary)
            {
                Add(current.Key, current.Value);
            }
        }

        /// <summary>A copy as a normal dictionary, mainly for debugging.</summary>
        public Dictionary<TKey, TValue> AsDictionary => new Dictionary<TKey, TValue>(this);

        public int Count => _count - _freeCount;

        public bool IsReadOnly => false;

        public TValue this[TKey key, TValue defaultValue]
        {
            get
            {
                int index = FindIndex(key);
                return index >= 0 ? _values[index] : defaultValue;
            }
        }

        public TValue this[TKey key]
        {
            get
            {
                int index = FindIndex(key);
                if (index >= 0)
                {
                    return _values[index];
                }

                throw new KeyNotFoundException(key.ToString());
            }
            set => Insert(key, value, false);
        }

        public ICollection<TKey> Keys
        {
            get
            {
                // CoreUtils returned the first Count slots, which included freed slots and skipped live entries after a Remove.
                List<TKey> keys = new List<TKey>(Count);
                for (int i = 0; i < _count; i++)
                {
                    if (_hashCodes[i] >= 0)
                    {
                        keys.Add(_keys[i]);
                    }
                }

                return keys;
            }
        }

        public ICollection<TValue> Values
        {
            get
            {
                List<TValue> values = new List<TValue>(Count);
                for (int i = 0; i < _count; i++)
                {
                    if (_hashCodes[i] >= 0)
                    {
                        values.Add(_values[i]);
                    }
                }

                return values;
            }
        }

        public bool ContainsValue(TValue value)
        {
            if (value == null)
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_hashCodes[i] >= 0 && _values[i] == null)
                    {
                        return true;
                    }
                }
            }
            else
            {
                EqualityComparer<TValue> defaultComparer = EqualityComparer<TValue>.Default;
                for (int i = 0; i < _count; i++)
                {
                    if (_hashCodes[i] >= 0 && defaultComparer.Equals(_values[i], value))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool ContainsKey(TKey key)
        {
            return FindIndex(key) >= 0;
        }

        public void Clear()
        {
            if (_count <= 0)
            {
                return;
            }

            for (int i = 0; i < _buckets.Length; i++)
            {
                _buckets[i] = -1;
            }

            Array.Clear(_keys, 0, _count);
            Array.Clear(_values, 0, _count);
            Array.Clear(_hashCodes, 0, _count);
            Array.Clear(_next, 0, _count);

            _freeList = -1;
            _count = 0;
            _freeCount = 0;
            _version++;
        }

        public void Add(TKey key, TValue value)
        {
            Insert(key, value, true);
        }

        public void Add(KeyValuePair<TKey, TValue> item)
        {
            Add(item.Key, item.Value);
        }

        public bool Remove(TKey key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (_buckets == null || _buckets.Length == 0)
            {
                return false;
            }

            int hash = _comparer.GetHashCode(key) & 2147483647;
            int index = hash % _buckets.Length;
            int previous = -1;
            for (int i = _buckets[index]; i >= 0; i = _next[i])
            {
                if (_hashCodes[i] == hash && _comparer.Equals(_keys[i], key))
                {
                    if (previous < 0)
                    {
                        _buckets[index] = _next[i];
                    }
                    else
                    {
                        _next[previous] = _next[i];
                    }

                    _hashCodes[i] = -1;
                    _next[i] = _freeList;
                    _keys[i] = default!;
                    _values[i] = default!;
                    _freeList = i;
                    _freeCount++;
                    _version++;
                    return true;
                }

                previous = i;
            }

            return false;
        }

        public bool Remove(KeyValuePair<TKey, TValue> item)
        {
            return Remove(item.Key);
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            int index = FindIndex(key);
            if (index >= 0)
            {
                value = _values[index];
                return true;
            }

            value = default!;
            return false;
        }

        public bool Contains(KeyValuePair<TKey, TValue> item)
        {
            int index = FindIndex(item.Key);
            return index >= 0 && EqualityComparer<TValue>.Default.Equals(_values[index], item.Value);
        }

        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array));
            }

            if (arrayIndex < 0 || arrayIndex > array.Length)
            {
                throw new ArgumentOutOfRangeException(string.Format("index = {0} array.Length = {1}", arrayIndex, array.Length));
            }

            if (array.Length - arrayIndex < Count)
            {
                throw new ArgumentException(
                    string.Format(
                        "The number of elements in the dictionary ({0}) is greater than the available space from index to the end of the destination array {1}.",
                        Count, array.Length));
            }

            for (int i = 0; i < _count; i++)
            {
                if (_hashCodes[i] >= 0)
                {
                    array[arrayIndex++] = new KeyValuePair<TKey, TValue>(_keys[i], _values[i]);
                }
            }
        }

        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            return GetEnumerator();
        }

        private void Resize(int newSize, bool forceNewHashCodes)
        {
            int[] bucketsCopy = new int[newSize];
            for (int i = 0; i < bucketsCopy.Length; i++)
            {
                bucketsCopy[i] = -1;
            }

            TKey[] keysCopy = new TKey[newSize];
            TValue[] valuesCopy = new TValue[newSize];
            int[] hashCodesCopy = new int[newSize];
            int[] nextCopy = new int[newSize];

            Array.Copy(_values, 0, valuesCopy, 0, _count);
            Array.Copy(_keys, 0, keysCopy, 0, _count);
            Array.Copy(_hashCodes, 0, hashCodesCopy, 0, _count);
            Array.Copy(_next, 0, nextCopy, 0, _count);

            if (forceNewHashCodes)
            {
                for (int i = 0; i < _count; i++)
                {
                    if (hashCodesCopy[i] != -1)
                    {
                        hashCodesCopy[i] = _comparer.GetHashCode(keysCopy[i]) & 2147483647;
                    }
                }
            }

            for (int i = 0; i < _count; i++)
            {
                int index = hashCodesCopy[i] % newSize;
                nextCopy[i] = bucketsCopy[index];
                bucketsCopy[index] = i;
            }

            _buckets = bucketsCopy;
            _keys = keysCopy;
            _values = valuesCopy;
            _hashCodes = hashCodesCopy;
            _next = nextCopy;
        }

        private void Resize()
        {
            Resize(PrimeHelper.ExpandPrime(_count), false);
        }

        private void Insert(TKey key, TValue value, bool add)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            int[] buckets = _buckets;
            if (buckets == null || buckets.Length == 0)
            {
                buckets = Initialize(0);
            }

            int hash = _comparer.GetHashCode(key) & 2147483647;
            int index = hash % buckets.Length;
            for (int i = buckets[index]; i >= 0; i = _next[i])
            {
                if (_hashCodes[i] == hash && _comparer.Equals(_keys[i], key))
                {
                    if (add)
                    {
                        throw new ArgumentException("Key already exists: " + key);
                    }

                    _values[i] = value;
                    _version++;
                    return;
                }
            }

            int slot;
            if (_freeCount > 0)
            {
                slot = _freeList;
                _freeList = _next[slot];
                _freeCount--;
            }
            else
            {
                if (_count == _keys.Length)
                {
                    Resize();
                    index = hash % _buckets.Length;
                }

                slot = _count;
                _count++;
            }

            _hashCodes[slot] = hash;
            _next[slot] = _buckets[index];
            _keys[slot] = key;
            _values[slot] = value;
            _buckets[index] = slot;
            _version++;
        }

        private int[] Initialize(int capacity)
        {
            int prime = PrimeHelper.GetPrime(capacity);

            int[] buckets = new int[prime];
            for (int i = 0; i < buckets.Length; i++)
            {
                buckets[i] = -1;
            }

            _buckets = buckets;

            _keys = new TKey[prime];
            _values = new TValue[prime];
            _hashCodes = new int[prime];
            _next = new int[prime];

            _freeList = -1;
            return buckets;
        }

        private int FindIndex(TKey key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            if (_buckets != null && _buckets.Length > 0)
            {
                int hash = _comparer.GetHashCode(key) & 2147483647;
                for (int i = _buckets[hash % _buckets.Length]; i >= 0; i = _next[i])
                {
                    if (_hashCodes[i] == hash && _comparer.Equals(_keys[i], key))
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>
        {
            private readonly SerializableDictionary<TKey, TValue> _dictionary;
            private readonly int _version;
            private int _index;

            public KeyValuePair<TKey, TValue> Current { get; private set; }

            object IEnumerator.Current => Current;

            internal Enumerator(SerializableDictionary<TKey, TValue> dictionary)
            {
                _dictionary = dictionary;
                _version = dictionary._version;
                Current = default;
                _index = 0;
            }

            public bool MoveNext()
            {
                if (_version != _dictionary._version)
                {
                    throw new InvalidOperationException(string.Format("Enumerator version {0} != Dictionary version {1}", _version, _dictionary._version));
                }

                while (_index < _dictionary._count)
                {
                    if (_dictionary._hashCodes[_index] >= 0)
                    {
                        Current = new KeyValuePair<TKey, TValue>(_dictionary._keys[_index], _dictionary._values[_index]);
                        _index++;
                        return true;
                    }

                    _index++;
                }

                _index = _dictionary._count + 1;
                Current = default;
                return false;
            }

            void IEnumerator.Reset()
            {
                if (_version != _dictionary._version)
                {
                    throw new InvalidOperationException(string.Format("Enumerator version {0} != Dictionary version {1}", _version, _dictionary._version));
                }

                _index = 0;
                Current = default;
            }

            public void Dispose()
            {
                // Needed for the interface.
            }
        }
    }
}
