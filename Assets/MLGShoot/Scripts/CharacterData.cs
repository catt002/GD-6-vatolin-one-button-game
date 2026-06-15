using UnityEngine;

namespace MLGShoot
{
    public enum SuperAbilityType
    {
        None,
        DestroyAllIlluminati
    }

    [CreateAssetMenu(fileName = "NewCharacter", menuName = "MLGShoot/Character Data")]
    public class CharacterData : ScriptableObject
    {
        public string characterName;
        public Sprite characterSprite;
        public float hitboxRadius = 0.5f;
        public SuperAbilityType ability;
    }
}
