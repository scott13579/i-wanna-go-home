using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// 플레이어의 특정 업적에 대한 영구적인 진행 상태를 담는 클래스
[Serializable]
public class PlayerAchievementProgress
{
    public int achievementID; // 업적 식별 ID
    public float currentProgress; // 현재 업적 진행도
    public bool isCompleted; // 업적 완료 여부
    public bool isRewardClaimed; // 보상 수령 여부
    public DateTime completionDate; // 완료 시점 기록 [날짜만 기록하고 자세한 시간은 기록 안하는게 깔끔하지 않을까 생각중]
    
    public PlayerAchievementProgress() { }
    
    public PlayerAchievementProgress(PlayerAchievementProgress source)
    {
        if (source == null) return;
        
        achievementID = source.achievementID;
        currentProgress = source.currentProgress;
        isCompleted = source.isCompleted;
        isRewardClaimed = source.isRewardClaimed;
        completionDate = source.completionDate;
    }
}

// 나중에 일반 모드 이외에 게임 모드를 추가한다고 했을 때 쓸 Enum Flag
[Flags]
public enum UnLockedGameModes
{
    None = 0,           // 0000, 아무것도 해금되지 않음
    Infinity = 1 << 0,   // 0001, 무한 모드
    Challenge = 1 << 1,  // 0010, 도전 모드
    // 이후 추가될 모드들은 8, 16, 32... 와 같이 2의 거듭제곱으로 값을 지정합니다.
    // 혹은 비트 시프트 연산자를 활용할 수 있음
}

#region 플래그 사용방법

// PlayerGlobalData playerData = new PlayerGlobalData();
//
// // 노멀 모드만 해금된 상태
// playerData.unLockedGameModes = UnLockedGameModes.Normal; // 값: 1
//
// // 노멀 모드와 무한 모드 모두 해금된 상태
// playerData.unLockedGameModes = UnLockedGameModes.Normal | UnLockedGameModes.Infinity; // 값: 1 | 2 = 3
//
// // 무한 모드만 해금되었는지 확인
// bool isInfinityUnlocked = playerData.unLockedGameModes.HasFlag(UnLockedGameModes.Infinity); // 결과: true 또는 false

// 그 이외..
// https://andromedarabbit.net/2008/08/08/csharp_flag_operations/

#endregion

[Serializable]
public class PlayerGlobalData
{
    public List<int> unlockedCharacterIds = new(); // 해금된 캐릭터 목록을 저장하는 변수 [업적으로 인한 해금이든 재화로 인한 해금 등 특정 조건에 따라 해금 됐을 때 ver.ID]
    public int point; // 캐릭터 해금에 쓰이는 등 인게임 외적인 재화
    public UnLockedGameModes unLockedGameModes; // 해금된 게임 모드들
    public int highestClearedAscension; // 해금된 승천 레벨
    public List<PlayerAchievementProgress> achievementProgressList; // 플레이어의 업적 진행 상태 목록

    public PlayerGlobalData() { }

    public PlayerGlobalData(PlayerGlobalData source)
    {
        unlockedCharacterIds = source.unlockedCharacterIds;
        point = source.point;
        unLockedGameModes = source.unLockedGameModes;
        highestClearedAscension = source.highestClearedAscension;
        achievementProgressList = source.achievementProgressList;
    }
}

// 현재 플레이어가 스테이지를 진행한 기록은 스테이지를 클리어한 시점에서 모든 데이터가 런타임 데이터로 저장이 되고
// 이어하기를 통해 진행하면 그전에 진행하던 게임 기록을 불러와서 스테이지에 그 기록으로 덮어씌우는 형태를 가짐.

// 현재 스테이지에서 현재까지 게임을 진행한 발자취에 대해서 기록하는 시스템이 없음. 
// ex) 몬스터 처치(일반, 희귀, 영웅, 유니크, 전설) 기록, 아이템 획득 기록, 몬스터 강화 기록, 해당 모드를 클리어했을 때 가지고 있던 아이템, 몬스터 

// 이 시스템이 완성되면 자연스럽게 업적 기록 추가 시스템도 완성될 수 있음