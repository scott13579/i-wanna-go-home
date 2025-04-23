using UnityEngine;
using System.Collections.Generic;

// 캐릭터 데이터를 관리하는 ScriptableObject 클래스
[CreateAssetMenu(fileName = "CharacterData", menuName = "ScriptableObjects/CharacterData")]
public class CharacterDataSO : ScriptableObject
{
    public List<CharacterData> characterList = new List<CharacterData>();

    // ID로 캐릭터를 찾는 메서드
    public CharacterData FindCharacter(int id)
    {
        if (characterList == null)
        {
            Debug.LogWarning("[CharacterDataSO] Character list is null when trying to find character with ID: " + id);
            return null;
        }

        return characterList.Find(character => character.ID == id);
    }
}