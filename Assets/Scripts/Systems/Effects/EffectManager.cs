using System.Collections.Generic;
using UnityEngine;

public class EffectManager : MonoSingleton<EffectManager>
{

    private Dictionary<string, IEffect> effectMap = new();


    public void RegisterEffect(IEffect effect)
    {
        string key = effect.EffectKey;
        if (!effectMap.ContainsKey(key))
        {
            effectMap.Add(key, effect);
            Debug.Log($"Effect '{key}' registered.");
        }
        else
        {
            Debug.LogWarning($"Effect '{key}' is already registered.");
        }
    }

    public void PlayEffect(string effectKey)
    {
        if (effectMap.TryGetValue(effectKey, out var effect))
            effect.Play();
        else
            Debug.LogWarning($"Effect '{effectKey}' not found.");
    }


    public void StopEffect(string name)
    {
        if (effectMap.TryGetValue(name, out var effect))
            effect.Stop();
    }

    public void StopAllEffects()
    {
        foreach (var effect in effectMap.Values)
            effect.Stop();
    }
}