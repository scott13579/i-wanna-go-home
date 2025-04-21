using UnityEngine;

public class PersistentMonoSingleton<T> : MonoSingleton<T> where T : MonoSingleton<T> {
    protected override void Awake() {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }
}
