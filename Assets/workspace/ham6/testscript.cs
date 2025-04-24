using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testscript : MonoBehaviour
{
   [SerializeField] private ItemDataSO itemDatabase; // 인스펙터에서 연결
   // 2. Container를 통한 접근 방법
   [SerializeField] private SOContainer gameData; // 인스펙터에서 연결

   [SerializeField] private BossDataSO bossData;

    private BossData newBossData;

   private void Start()
   {
      Debug.Log($"{DataManager.Instance.SoContainer.itemData.FindItem(1001).Item_Name}");
      Example2();
   }

   private void Update()
   {
      if (Input.GetKeyDown(KeyCode.Q))
      {
         Example3();
      }

      if (Input.GetKeyDown(KeyCode.E))
      {
         Example4();
      }
   }

   public void Example2()
   {
      ItemData firstItem = gameData.itemData.itemList[0];
   }
   
   public void Example3()
   {
      BossData goblin = gameData.bossData.bossList[0];
      gameData.bossData.bossList.Add(goblin);
   }

   void Example4()
   {
      gameData.bossData.bossList.RemoveAt(gameData.bossData.bossList.Count - 1);
   }
}
