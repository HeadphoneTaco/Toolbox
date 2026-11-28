using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    ///     Be aware this will not prevent a non singleton constructor
    ///     such as `T myT = new T();`
    ///     To prevent that, add `protected T () {}` to your singleton class.<br />
    ///     NOTE: If there is a prefab in Resources with the same name as T,
    ///     it will be used instead of an empty GameObject.
    /// </summary>
    public class Singleton<T> : MonoBehaviour where T : Singleton<T>
    {
        private static T _instance;

        // ReSharper disable once StaticMemberInGenericType
        private static readonly object _lock = new object();

        static Singleton()
        {
            SingletonRegistry.Register(() => _instance = null);
        }

        public static bool Exists => AppTracker.IsPlaying && !AppTracker.IsQuitting && _instance;

        public static T Instance
        {
            get
            {
                if (!AppTracker.IsPlaying)
                {
                    Debug.LogWarning("[Singleton] Instance '" + typeof(T) + "' requested while not playing. Won't create - returning null.");
                    return null;
                }

                if (AppTracker.IsQuitting)
                {
                    Debug.LogWarning("[Singleton] Instance '" + typeof(T) + "' already destroyed on application quit. Won't create again - returning null.");
                    return null;
                }

                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = (T)FindFirstObjectByType(typeof(T));

#if DEBUG
                        Object[] duplicates = FindObjectsByType(typeof(T), FindObjectsSortMode.None);
                        if (duplicates.Length > 1)
                        {
                            LogDuplicateSingleton(duplicates);
                            return _instance;
                        }
#endif

                        if (_instance == null)
                        {
                            // Support a prefab in resources that has the same name as the singleton being created.
                            GameObject singletonPrefab = Resources.Load<GameObject>(typeof(T).Name);
                            GameObject singleton = singletonPrefab ? Instantiate(singletonPrefab) : new GameObject(typeof(T).Name);
                            singleton.name = typeof(T).Name + " (singleton)";
                            _instance = singleton.GetOrAddComponent<T>();
                            DontDestroyOnLoad(_instance.gameObject);
                        }
                        else
                        {
                            Debug.Log("[Singleton] Using instance already created: " + _instance.name);
                        }
                    }

                    return _instance;
                }
            }
        }

        public virtual void OnEnable()
        {
            if (!AppTracker.IsPlaying)
            {
                return;
            }

            if (_instance == null)
            {
                _instance = (T)this;
            }
            else if (_instance != this)
            {
                LogDuplicateSingleton(_instance, this);
            }
        }

        public virtual void OnDisable()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }

        private static void LogDuplicateSingleton(params Object[] allSingletons)
        {
            for (int i = 0; i < allSingletons.Length; i++)
            {
                Object singleton = allSingletons[i];
                if (i == 0)
                {
                    Debug.LogError($"[Singleton] Something went really wrong. Duplicate {typeof(T).Name} singleton found. Original singleton: {singleton.name}", singleton);
                }
                else
                {
                    Debug.LogError($"[Singleton] Duplicate singleton: {singleton.name}", singleton);
                }
            }
        }
    }
}
