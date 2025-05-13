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
        // 카메라 또는 부모가 없으면 갱신 생략
        if (mainCamera == null || transform.parent == null) return;

        // GameManager 또는 gameProgressDataManager가 존재하지 않으면 생략
        var gameManager = GameManager.Instance;
        if (gameManager == null) return;

        var dataManager = gameManager.LoadGameProgressDataManager();
        if (dataManager == null) return;

        // 체력 정보 실시간 조회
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