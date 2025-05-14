using UnityEngine;
using System.Collections.Generic;

public enum ParticleType {
    BossSpawn,
    CriticalHit,
    Spawn,
    Gain,
    NormalHit,
    Slash,
    Stab,
    Swinging,
    Throw,
    Victory,
    Explosion,
}

public class ParticleManager : MonoBehaviour
{
    public static ParticleManager Instance { get; private set; }

    private Dictionary<ParticleType, Queue<GameObject>> pool = new();
    private Dictionary<ParticleType, GameObject> prefabMap = new();
    private const string ResourcePath = "Prefabs/Particle/";
    
    private Dictionary<ParticleType, AudioClip> clipMap = new();
    private AudioSource audioSource;
    

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
        
        // AudioMixer 불러오기
        var mixer = Resources.Load<UnityEngine.Audio.AudioMixer>("Audio/MainAudioMixer");
        if (mixer == null)
        {
            Debug.LogError("'MainAudioMixer.mixer' not found at Resources/Audio/");
            return;
        }

        var groups = mixer.FindMatchingGroups("Particle");
        if (groups.Length == 0)
        {
            Debug.LogError("'Particle' group not found in MainAudioMixer");
            return;
        }

        var particleGroup = groups[0];

        // AudioSource 설정
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.outputAudioMixerGroup = particleGroup;
        audioSource.playOnAwake = false;

        // 파티클 프리팹 + 사운드 로딩
        foreach (ParticleType type in System.Enum.GetValues(typeof(ParticleType)))
        {
            string path = ResourcePath + type.ToString();
            GameObject prefab = Resources.Load<GameObject>(path);
            
            // 사운드 로딩
            string audioPath = "Audio/Particle/" + type.ToString();
            AudioClip clip = Resources.Load<AudioClip>(audioPath);
            if (clip != null) clipMap[type] = clip;

            if (prefab != null)
            {
                prefabMap[type] = prefab;
                pool[type] = new Queue<GameObject>();

                for (int i = 0; i < 50; i++)
                {
                    GameObject go = Instantiate(prefab, transform);
                    go.AddComponentIfMissing<AutoReturnParticle>().Init(type);
                    go.SetActive(false);
                    pool[type].Enqueue(go);
                }
            }
            else
            {
                Debug.LogWarning($"Particle prefab not found at: {path}");
            }
        }
    }

    public void Play(ParticleType type, Vector3 position, Quaternion rotation)
    {
        if (!prefabMap.ContainsKey(type)) return;

        GameObject particle = pool[type].Count > 0
            ? pool[type].Dequeue()
            : Instantiate(prefabMap[type], transform);

        var autoReturn = particle.GetComponent<AutoReturnParticle>();
        if (autoReturn == null)
        {
            autoReturn = particle.AddComponent<AutoReturnParticle>();
            autoReturn.Init(type);
        }

        particle.transform.SetPositionAndRotation(position, rotation);
        particle.SetActive(true);
        autoReturn.Play();
        
        // 사운드 재생
        if (clipMap.TryGetValue(type, out var clip))
        {
            AudioManager.Instance.PlayParticleSFX(clip);
        }
    }
    
    //파티클 오브젝트를 사용하기 위해 추가한 클래스
    public void Play(ParticleType type, Vector3 position, Quaternion rotation, out GameObject playedObject)
    {
        playedObject = null;
        if (!prefabMap.ContainsKey(type)) return;

        GameObject particle = pool[type].Count > 0
            ? pool[type].Dequeue()
            : Instantiate(prefabMap[type], transform);

        var autoReturn = particle.GetComponent<AutoReturnParticle>();
        if (autoReturn == null)
        {
            autoReturn = particle.AddComponent<AutoReturnParticle>();
            autoReturn.Init(type);
        }

        particle.transform.SetPositionAndRotation(position, rotation);
        particle.SetActive(true);
        autoReturn.Play();
        
        // 사운드 재생
        if (clipMap.TryGetValue(type, out var clip))
        {
            AudioManager.Instance.PlayParticleSFX(clip);
        }
        
        playedObject = particle;
    }

    public void ReturnToPool(ParticleType type, GameObject particle)
    {
        particle.SetActive(false);
        pool[type].Enqueue(particle);
    }
    
}
