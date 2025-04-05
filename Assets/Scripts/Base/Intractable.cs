using UnityEngine;

namespace Base {
    public abstract class Interactable : MonoBehaviour
    {
        public abstract void Interact();

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                Interact();
            }
        }
    }
}
