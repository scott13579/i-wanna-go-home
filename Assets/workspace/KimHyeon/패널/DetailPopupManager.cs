using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetailPopupManager : MonoBehaviour
{
    private static DetailPopupManager instance;
    public static DetailPopupManager Instance => instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public GameObject ShowDetailPopup(UIPanelType panelType, Vector3 position, object detailData)
    {
        string path = $"Prefabs/DetailPopups/{panelType}DetailPopup";
        GameObject prefab = Resources.Load<GameObject>(path);

        if (prefab == null)
        {
            Debug.LogWarning($"Detail popup prefab not found at path: {path}");
            return null;
        }

        GameObject popup = Instantiate(prefab, transform); // UI상에 적절한 부모로 바꿔도 됨
        popup.transform.position = position;

        var receiver = popup.GetComponent<IDetailPopup>();
        if (receiver != null)
        {
            receiver.SetData(detailData);
        }

        return popup;
    }
}
