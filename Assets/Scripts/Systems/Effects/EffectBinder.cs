using UnityEngine;

namespace Effects.Core
{
    public class EffectBinder : MonoBehaviour
    {
        [System.Serializable]
        public struct BindEntry
        {
            public EffectType type;
            public EffectComponent component;
        }

        [SerializeField] private BindEntry[] entries;

        private void Awake()
        {
            var manager = GetComponent<EffectManager>();
            foreach (var entry in entries)
            {
                manager.RegisterEffect(entry.type, entry.component);
            }
        }
    }
}