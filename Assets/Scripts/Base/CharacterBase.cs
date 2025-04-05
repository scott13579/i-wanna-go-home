using UnityEngine;

namespace Base {
    public abstract class CharacterBase : EntityBase
    {
        public float moveSpeed = 5f;
        public abstract void Move(Vector2 direction);
    }
}
