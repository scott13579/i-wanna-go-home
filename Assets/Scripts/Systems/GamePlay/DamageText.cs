using TMPro;
using UnityEngine;

public class DamageText : MonoBehaviour
{
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private float moveUpSpeed = 30f;
    [SerializeField] private float lifeTime = 1f;

    private float timer;

    public void Init(int damage)
    {
        damageText.text = damage.ToString();
        timer = lifeTime;
    }

    private void Update()
    {
        transform.position += Vector3.up * moveUpSpeed * Time.deltaTime;
        timer -= Time.deltaTime;

        if (timer <= 0f)
            Destroy(gameObject);
    }
}