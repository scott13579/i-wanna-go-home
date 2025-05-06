using System.Collections.Generic;
using UnityEngine;

namespace Effects.Core
{
    public class EffectManager : MonoBehaviour
    {
        private readonly Dictionary<EffectType, EffectComponent> effects = new();

        public void RegisterEffect(EffectType type, EffectComponent component)
        {
            if (!effects.ContainsKey(type))
                effects[type] = component;
        }

        public void PlayEffect(EffectType type)
        {
            if (effects.TryGetValue(type, out var effect))
                effect.Play();
        }

        public void StopEffect(EffectType type)
        {
            if (effects.TryGetValue(type, out var effect))
                effect.Stop();
        }
    }
}