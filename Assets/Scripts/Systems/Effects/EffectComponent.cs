using UnityEngine;

namespace Effects.Core
{
    public abstract class EffectComponent : MonoBehaviour
    {
        public abstract void Play();
        public abstract void Stop();
    }
}