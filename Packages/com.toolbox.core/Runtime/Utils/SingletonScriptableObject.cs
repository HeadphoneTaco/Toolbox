using System.Linq;
using UnityEngine;

namespace Toolbox.Core
{
    public abstract class SingletonScriptableObject<thisT> : ScriptableObject where thisT : ScriptableObject
    {
        private static thisT _instance;

        static SingletonScriptableObject()
        {
            SingletonRegistry.Register(() => _instance = null);
        }

        protected static thisT Instance
        {
            get
            {
                if (!_instance)
                {
                    _instance = Resources.FindObjectsOfTypeAll<thisT>().FirstOrDefault() ?? CreateInstance<thisT>();
                }

                return _instance;
            }
        }
    }
}
