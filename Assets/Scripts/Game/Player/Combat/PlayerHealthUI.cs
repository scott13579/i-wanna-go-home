using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Vector3 offset = new Vector3(0, 10f, 0); // 캐릭터 머리 위

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCamera == null || transform.parent == null) return;

        // 체력 정보 실시간 조회
        var dataManager = GameManager.Instance.LoadGameProgressDataManager();
        float currentHP = dataManager.GetCurrentPlayerHP();
        float maxHP = dataManager.LoadToDynamicCharacterData().Character_Health;

        // 체력 바 UI 값 갱신
        healthSlider.value = maxHP > 0 ? currentHP / maxHP : 0f;

        // 위치 및 회전 갱신
        transform.position = transform.parent.position + offset;

        Vector3 dirToCamera = mainCamera.transform.position - transform.position;
        transform.rotation = Quaternion.LookRotation(-dirToCamera);
    }
}