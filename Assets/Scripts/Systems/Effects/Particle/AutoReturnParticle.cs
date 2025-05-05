using UnityEngine;
using System.Collections;

[RequireComponent(typeof(ParticleSystem))]
public class AutoReturnParticle : MonoBehaviour
{
    private ParticleSystem ps;
    private ParticleType type;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();
    }

    public void Init(ParticleType particleType)
    {
        type = particleType;
    }

    public void Play()
    {
        ps.Play();
        StartCoroutine(CheckReturn());
    }

    private IEnumerator CheckReturn()
    {
        yield return new WaitUntil(() => !ps.IsAlive(true));
        ParticleManager.Instance.ReturnToPool(type, gameObject);
    }
    
    
}
public static class ComponentExtensions
{
    public static T AddComponentIfMissing<T>(this GameObject go) where T : Component
    {
        return go.TryGetComponent<T>(out var comp) ? comp : go.AddComponent<T>();
    }
}