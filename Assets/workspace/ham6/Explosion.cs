using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float lifeTime = 0.5f;
    public float damage = 10f;
    public float radius = 2f; //범위 조절용 변수

    private SphereCollider col;
    [SerializeField] private Transform visualEffectTransform;

    private void Awake()
    {
        col = GetComponent<SphereCollider>();
        visualEffectTransform = GetComponent<ParticleSystem>().transform;
    }

    private void OnEnable()
    {
        Invoke(nameof(DisableSelf), lifeTime);
    }

    public void setExplosion(float damage,float radius)
    {
        this.damage = damage;
        //this.radius = radius;
        /*
        if (col != null)
            col.radius = radius;*/
        /*
        if (visualEffectTransform != null)
            visualEffectTransform.localScale = Vector3.one * radius;
        */
    }

    private void DisableSelf()
    {
        gameObject.SetActive(false); // 또는 Destroy(gameObject);
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
    
}