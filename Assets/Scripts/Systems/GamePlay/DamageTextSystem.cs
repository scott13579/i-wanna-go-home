using UnityEngine;

public class DamageTextSystem : PersistentMonoSingleton<DamageTextSystem>
{
    [SerializeField] private GameObject damageTextPrefab;
    [SerializeField] private Canvas worldCanvas;

    private bool isEnabled = true;

    public void SetEnabled(bool enable)
    {
        isEnabled = enable;
    }

    public void ShowDamageText(Vector3 worldPosition, int damageAmount)
    {
        if (!isEnabled) return;

        if (damageTextPrefab == null || worldCanvas == null)
        {
            Debug.LogWarning("[DamageTextSystem] Prefab or Canvas not assigned.");
            return;
        }

        GameObject instance = Instantiate(damageTextPrefab, worldCanvas.transform);
        instance.transform.position = Camera.main.WorldToScreenPoint(worldPosition);

        var text = instance.GetComponent<DamageText>();
        text?.Init(damageAmount);
    }
}