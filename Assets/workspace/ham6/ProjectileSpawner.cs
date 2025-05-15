using System.Collections.Generic;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    private Dictionary<int, GameObject> projectilePrefabs = new Dictionary<int, GameObject>();
    private Dictionary<int, List<GameObject>> pools = new Dictionary<int, List<GameObject>>();

    public static ProjectileSpawner Instance { get; private set; }
    
    [SerializeField]
    private int initialPoolSize = 10; // 미리 생성할 개수

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadProjectilePrefabs();
    }

    private void LoadProjectilePrefabs()
    {
        var weaponList = DataManager.Instance.SoContainer.weaponData.weaponList;

        for (int i = 0; i < weaponList.Count; i++)
        {
            WeaponData weapon = weaponList[i];

            // 조건: 원거리 무기 && ID 범위
            if (weapon.Weapon_Category == "원거리" && weapon.ID > 1000 && weapon.ID < 2000)
            {
                GameObject prefab = Resources.Load<GameObject>($"Prefabs/Projectile/{weapon.ID}");

                if (prefab != null)
                {
                    projectilePrefabs[weapon.ID] = prefab;
                    List<GameObject> pool = new List<GameObject>();
                    pools[weapon.ID] = pool;

                    // 초기화: 10개 프리팹 미리 생성
                    for (int j = 0; j < initialPoolSize; j++)
                    {
                        GameObject obj = Instantiate(prefab, transform);
                        obj.SetActive(false);
                        pool.Add(obj);
                    }
                }
                else
                {
                    Debug.LogWarning($"{weapon.ID}번 원거리 무기 프리팹을 찾을 수 없습니다. Resources/Prefabs/Projectile 폴더를 확인하세요.");
                }
            }
        }
    }

    /// <summary>
    /// 지정한 ID에 해당하는 투사체를 spawnCenter 위치에 스폰한다.
    /// </summary>
    public GameObject SpawnProjectile(WeaponData weaponData, Vector3 spawnCenter)
    {
        if (!pools.ContainsKey(weaponData.ID))
        {
            Debug.LogWarning($"ID {weaponData.ID}에 해당하는 오브젝트 풀이 존재하지 않습니다.");
            return null;
        }

        List<GameObject> pool = pools[weaponData.ID];
        GameObject selected = null;

        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeSelf)
            {
                selected = pool[i];
                selected.transform.position = spawnCenter;
                selected.SetActive(true);

                //재사용 시 Init 호출
                var bullet = selected.GetComponent<Bullet>();
                if (bullet != null)
                    //TODO: 관통력에 관해 추가해야함
                    bullet.Init(weaponData,1);

                return selected;
            }
        }

        //새로 생성
        if (projectilePrefabs.TryGetValue(weaponData.ID, out GameObject prefab))
        {
            selected = Instantiate(prefab, spawnCenter, Quaternion.identity, transform);
            pool.Add(selected);

            var bullet = selected.GetComponent<Bullet>();
            if (bullet != null)
                bullet.Init(weaponData,1);
            
            return selected;
        }
        else
        {
            Debug.LogWarning($"{weaponData.ID} 투사체 프리팹이 등록되어 있지 않습니다.");
            return null;
        }
    }
}
