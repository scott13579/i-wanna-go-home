using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Linq;
using static ShopManager;
using static UnityEditor.Progress;

public class ShopPanelController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup; // 투명도와 입력처리용
    [SerializeField] private float duration = 0.25f;

    private bool isOpen = false;

    ShopManager shopManager;
    GameProgressDataManager currentGameProgressDataManager;
    [SerializeField] Button nextStageButton;
    [SerializeField] TMP_Text currentCoinText;
    [SerializeField] TMP_Text currentDifficultyText;
    [SerializeField] TMP_Text currentStageText;

    [Header("잠금 스프라이트")]
    [SerializeField] Sprite lockSprite;

    // 상점 매니저에서 로드된 SO들을 출력해주는 함수
    #region 상점 상단, 하단 패널 할당
    [Header("정적 데이터-상단 패널")]
    [SerializeField] Button[] shop_Item_BuyButtonArray;
    [SerializeField] Button shop_Item_RerollButton;
    [SerializeField] Button shop_Item_LockButton;
    [SerializeField] Button shop_Item_LevelUpButton;
    [SerializeField] TMP_Text shop_LevelText;
    [SerializeField] TMP_Text shop_LevelExperienceText;
    [SerializeField] TMP_Text shop_LevelPriceText;
    [SerializeField] TMP_Text shop_ItemRerollPriceText;
    [Header("정적 데이터-상단 패널 판매 품목 UI")]
    [SerializeField] Image[] shop_Item_RarityImageArray;
    [SerializeField] Image[] shop_Item_ImageArray;
    [SerializeField] TMP_Text[] shop_ItemNameTextArray;
    [SerializeField] TMP_Text[] shop_ItemRarityTextArray;
    [SerializeField] TMP_Text[] shop_ItemAttackTextArray;
    [SerializeField] TMP_Text[] shop_ItemAttackSpeedTextArray;
    [SerializeField] TMP_Text[] shop_ItemRangeTextArray;
    [SerializeField] TMP_Text[] shop_ItemPriceTextArray;
    [SerializeField] Image[] shop_ItemRarity_IconArray;
    [SerializeField] Image[] shop_ItemAttack_IconArray;
    [SerializeField] Image[] shop_ItemAttackSpeed_IconArray;
    [SerializeField] Image[] shop_ItemRange_IconArray;
    [SerializeField] Image[] shop_ItemPrice_IconArray;
    
    [Header("정적 데이터-하단 패널")]
    [SerializeField] Button[] shop_Enemy_BuyButtonArray;
    [SerializeField] Button shop_Enemy_RerollButton;
    [SerializeField] Button shop_Enemy_LockButton;    
    [SerializeField] TMP_Text shop_EnemyRerollPriceText;
    [Header("정적 데이터-하단 패널 판매 품목 UI")]
    [SerializeField] Image[] shop_Enemy_RarityImageArray;
    [SerializeField] Image[] shop_Enemy_ImageArray;
    [SerializeField] TMP_Text[] shop_EnemyNameTextArray;
    [SerializeField] TMP_Text[] shop_EnemyTypeTextArray;
    [SerializeField] TMP_Text[] shop_EnemyTraitTextArray;
    [SerializeField] TMP_Text[] shop_EnemyPriceTextArray;
    [SerializeField] Image[] shop_EnemyType_IconArray;
    [SerializeField] Image[] shop_EnemyTrait_IconArray;
    [SerializeField] Image[] shop_EnemyPrice_IconArray;
    #endregion

    #region 상점 동적 데이터 할당 (인벤 등)
    [Header("동적 데이터")]
    [SerializeField] Image[] inventory_Item_ImageArray;
    public int[] itemInventoryIndex;
    [SerializeField] TextMeshProUGUI[] inventory_Item_AmountTextArray;
    [SerializeField] Image[] inventory_Weapon_ImageArray;
    [SerializeField] Image[] inventory_Weapon_StarLevelImageArray;
    [SerializeField] Image[] inventory_Enemy_ImageArray;
    [SerializeField] Image[] inventory_Enemy_StarLevelImageArray;
    [SerializeField] Image[] placed_Enemy_ImageArray;
    [SerializeField] Image[] placed_Enemy_StarLevelImageArray;
    [SerializeField] Image[] default_Enemy_ImageArray;
    [SerializeField] Image[] default_Enemy_StarLevelImageArray;
    #endregion

    // 캐릭터 상세정보 팝업을 위한 할당
    [SerializeField] Image character_Image;

    // 아이템 스크롤 뷰 매니저
    [SerializeField] ScrollContentLayoutManager scrollContentLayoutManager;
    int itemInventoryMaxCellCount;


    [Header("드래그용")]
    public DragContainer dragContainer; // 드래그 시작 시 참조되는 컨테이너
    [SerializeField] GameObject dragPrefab; // 드래그 시 마우스를 따라다닐 프리팹


    [Header("상세 팝업 오브젝트, 판매 버튼 할당")]
    [SerializeField] GameObject detailPop_Weapon;
    [SerializeField] Button sellButton_Weapon;

    [SerializeField] GameObject detailPop_Item;

    [SerializeField] GameObject detailPop_Enemy;
    [SerializeField] Button sellButton_Enemy;

    [SerializeField] GameObject detailPop_Character;

    [SerializeField] Button openedPopClosePanelButton; // 클릭으로 닫기를 위한 패널형 버튼

    public enum EnemyPopType { Inventory, Placed, None }
    EnemyPopType enemyPopType; // 상세 팝업 판매 리스트 구별을 위한 타입

    [Header("상세 팝업 내용 표기를 위한 할당")]
    [SerializeField] ShopDetailPopShow[] inventoryDetailPopShowItemArray;
    [SerializeField] ShopDetailPopShow[] shopTopDetailPopShowArray;
    [SerializeField] ShopDetailPopShow[] shopDownDetailPopShowArray;
    bool detailPopStayCheck; // 상세 팝업 유지 여부(판매를 위한 셀 클릭 시)



    [Header("상세 팝업 위치 지정")]
    [SerializeField] Transform detailPop_WeaponTransform;
    [SerializeField] Transform detailPop_ItemTransform;
    [SerializeField] Transform detailPop_EnemyTransform;
    [SerializeField] Transform detailPop_CharacterTransform;
    GameObject openedPop; // 현재 열린 팝업 확인 및 접근용
    int selectedIndex; // 상세팝업 판매 인덱스 저장용

    //[Header("상세 팝업 마우스 판정 범위 추가")] // 안씀
    //[SerializeField] RectTransform popupRect_Weapon;
    //[SerializeField] RectTransform popupRect_Item;
    //[SerializeField] RectTransform popupRect_Enemy;

    #region 상세팝업 UI 매핑
    [Header("상세 팝업 UI 매핑 : 무기")]
    [SerializeField] Image weapon_Image;
    [SerializeField] TMP_Text weapon_NameText;
    [SerializeField] TMP_Text weapon_SpecialText;
    [Space(10f)]
    [SerializeField] Image weapon_Stat_Image_1;
    [SerializeField] TMP_Text weapon_Stat_Text1;
    [SerializeField] Image weapon_Stat_Image_2;
    [SerializeField] TMP_Text weapon_Stat_Text2;
    [SerializeField] Image weapon_Stat_Image_3;
    [SerializeField] TMP_Text weapon_Stat_Text3;
    [SerializeField] Image weapon_Stat_Image_4;
    [SerializeField] TMP_Text weapon_Stat_Text4;
    [Space(10f)]
    [SerializeField] Image weapon_BuyCoin_Image;
    [SerializeField] TMP_Text weapon_BuyCoin_Text;
    [Space(10f)]
    [SerializeField] TMP_Text weapon_SellButton_Text;
    [SerializeField] Image weapon_SellCoin_Image;
    [SerializeField] TMP_Text weapon_SellCoin_Text;

    [Header("상세 팝업 UI 매핑 : 아이템")]
    [SerializeField] Image item_Image;
    [SerializeField] TMP_Text item_NameText;
    [SerializeField] TMP_Text item_SpecialText;
    [Space(10f)]
    [SerializeField] Image item_Stat_Image_1;
    [SerializeField] TMP_Text item_Stat_Text1;
    [SerializeField] Image item_Stat_Image_2;
    [SerializeField] TMP_Text item_Stat_Text2;
    [SerializeField] Image item_Stat_Image_3;
    [SerializeField] TMP_Text item_Stat_Text3;
    [SerializeField] Image item_Stat_Image_4;
    [SerializeField] TMP_Text item_Stat_Text4;
    [Space(10f)]
    [SerializeField] Image item_BuyCoin_Image;
    [SerializeField] TMP_Text item_BuyCoin_Text;

    [Header("상세 팝업 UI 매핑 : 적")]
    [SerializeField] Image enemy_Image;
    [SerializeField] TMP_Text enemy_NameText;
    [SerializeField] Image enemy_Race_Image;
    [SerializeField] TMP_Text enemy_Race_Text;
    [SerializeField] Image enemy_Class_Image;
    [SerializeField] TMP_Text enemy_Class_Text;
    [Space(10f)]
    [SerializeField] Image enemy_Stat_Image_1;
    [SerializeField] TMP_Text enemy_Stat_Text1;
    [SerializeField] Image enemy_Stat_Image_2;
    [SerializeField] TMP_Text enemy_Stat_Text2;
    [SerializeField] Image enemy_Stat_Image_3;
    [SerializeField] TMP_Text enemy_Stat_Text3;
    [SerializeField] Image enemy_Stat_Image_4;
    [SerializeField] TMP_Text enemy_Stat_Text4;
    [SerializeField] Image enemy_Stat_Image_5;
    [SerializeField] TMP_Text enemy_Stat_Text5;
    [SerializeField] Image enemy_Stat_Image_6;
    [SerializeField] TMP_Text enemy_Stat_Text6;
    [SerializeField] Image enemy_Stat_Image_7;
    [SerializeField] TMP_Text enemy_Stat_Text7;
    [SerializeField] Image enemy_Stat_Image_8;
    [SerializeField] TMP_Text enemy_Stat_Text8;
    [Space(10f)]
    [SerializeField] Image enemy_BuyCoin_Image;
    [SerializeField] TMP_Text enemy_BuyCoin_Text;
    [Space(10f)]
    [SerializeField] TMP_Text enemy_SellButton_Text;
    [SerializeField] Image enemy_SellCoin_Image;
    [SerializeField] TMP_Text enemy_SellCoin_Text;


    [Header("상세 팝업 UI 매핑 : 캐릭터")]
    [SerializeField] TMP_Text characterNameText;
    [SerializeField] TMP_Text character_Hp_StatText;
    [SerializeField] TMP_Text character_Hp_StatValueText;
    [SerializeField] TMP_Text character_Speed_StatText;
    [SerializeField] TMP_Text character_Speed_StatValueText;
    [SerializeField] TMP_Text character_AttackSpeed_StatText;
    [SerializeField] TMP_Text character_AttackSpeed_StatValueText;
    [SerializeField] TMP_Text character_AttackPower_StatText;
    [SerializeField] TMP_Text character_AttackPower_StatValueText;
    [SerializeField] TMP_Text character_AttackRange_StatText;
    [SerializeField] TMP_Text character_AttackRange_StatValueText;
    [SerializeField] TMP_Text character_HpRegen_StatText;
    [SerializeField] TMP_Text character_HpRegen_StatValueText;

    #endregion

    private void Awake()
    {
        itemInventoryMaxCellCount = 100; // 아이템 인벤 최대 개수
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false); // 확실히 꺼두기
    }
    

    public int GetItemCellLength()
    {
        return shop_Item_ImageArray.Length; 
    }

    public int GetEnemyCellLength()
    {
        return shop_Enemy_ImageArray.Length;
    }

    public void Init(ShopManager shopManager, GameProgressDataManager gameProgressDataManager)
    {
        this.shopManager = shopManager;
        currentGameProgressDataManager = gameProgressDataManager;

       

        currentStageText.text = $"{shopManager.currentStage}층";

        dragContainer = new DragContainer();

        ShopAllReload(); // 표기 로드

        InitDragAndDropZones(); // 드래그 동작 초기화

        // 잠금 해제
        ShopTopLockActive(false);
        ShopBottomLockActive(false);

        ButtonInit();
        scrollContentLayoutManager.Init(this);
        itemInventoryIndex = new int[inventory_Item_ImageArray.Length];   

        scrollContentLayoutManager.StageSelectPopSet(itemInventoryMaxCellCount, inventory_Item_ImageArray);



        // 시너지 UI 갱신
        var progressData = GameManager.Instance.LoadGameProgressDataManager();
        var synergyManager = GameManager.Instance.LoadGamesynergyManager();

        synergyManager.UpdateSynergies(progressData);

        var synergyCounts = synergyManager.GetSynergyCounts();
        var allSynergies = synergyManager.GetAllSynergiesForUI();

        UIManager.Instance.GetComponentFromPanel<SynergySlotUIController>(UIPanelType.ShopPanel)
            ?.UpdateSynergyUI(allSynergies, synergyCounts);
    }

    public void ShopAllReload()
    {
        ShopItemListShowInit(); // 정적 SO 
        ShopDynamicDataShowInit(); // 동적 SO
        InitDetailShow(); // 상세 팝업 초기화
        InventoryLockSet(); // 인벤 잠금 초기화
    }
   
    public void InventoryLockSet()
    {
        int unlockWeaponIndex = shopManager.GetUnlockWeaponInventoryIndex();
        int unlockEnemyIndex = shopManager.GetUnlockPlacedEnemyIndex();

        // 무기 인벤토리 해금 UI
        for (int i = 0; i < inventory_Weapon_ImageArray.Length; i++)
        {
            if (i > unlockWeaponIndex)
            {
                inventory_Weapon_ImageArray[i].sprite = lockSprite;
                shopManager.ImageShow(inventory_Weapon_ImageArray[i]);
            }
        }

        // 적 배치 슬롯 해금 UI
        for (int i = 0; i < placed_Enemy_ImageArray.Length; i++)
        {
            if (i > unlockEnemyIndex)
            {
                placed_Enemy_ImageArray[i].sprite = lockSprite;
                shopManager.ImageShow(placed_Enemy_ImageArray[i]);
            }
        }
    }

    #region 정적 SO
    public void ShopItemListShowInit()
    {
        currentDifficultyText.text = $"입사 {currentGameProgressDataManager.GetDifficulty().ToString()}년차";
        shop_LevelText.text = $"상점 {currentGameProgressDataManager.GetShopLevel()} 레벨";
        shop_LevelExperienceText.text = null;//$"{0} xp/{10} xp (Temp)";
        shop_LevelPriceText.text = shopManager.GetShopLevelUpPrice().ToString();
        shop_ItemRerollPriceText.text = shopManager.GetRerollPrice().ToString();
        shop_EnemyRerollPriceText.text = shopManager.GetRerollPrice().ToString();
        currentCoinText.text = currentGameProgressDataManager.GetCoin().ToString();

        // 최대 레벨 도달시 버튼 숨기기
        if (currentGameProgressDataManager.GetShopLevel() >= 10)
            shop_Item_LevelUpButton.gameObject.SetActive(false);
        else
            shop_Item_LevelUpButton.gameObject.SetActive(true);

        // 아이템, 무기, 적의 데이터를 업데이트하는 코드
        UpdateShopItemDisplay(shopManager.selectedShowItemsList);
        UpdateShopEnemyDisplay(shopManager.selectedShowEnemysList);
    }
      


    // Shop 아이템 이름과 이미지를 업데이트하는 공통 메서드
    private void UpdateShopItemDisplay(List<(ShopManager.SourceType sourceType, int index)> items)
    {

        for (int i = 0; i < shop_Item_ImageArray.Length; i++)
        {
            if (i < items.Count)
            {
                if (items[i] != EmptySlot)
                {
                    switch (items[i].sourceType)
                    {
                        case ShopManager.SourceType.Item:
                            ItemData itemData = shopManager.GetShowItemData(items[i].index);
                            //Debug.Log($"로드된 아이템 ID: {itemData.ID}");

                            shop_ItemNameTextArray[i].text = itemData.Item_Name;
                            shop_ItemRarityTextArray[i].text = itemData.Item_Stat;
                            shop_ItemPriceTextArray[i].text = itemData.Item_Base_Price.ToString();
                            shop_ItemAttackTextArray[i].text = null;
                            shop_ItemAttackSpeedTextArray[i].text = null;
                            shop_ItemRangeTextArray[i].text = null;

                            shop_Item_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Item, itemData.ID);

                            SetSlotImageShow(SourceType.Item, i); // 슬롯 보이기 지정

                            // 희귀도에 따른 스프라이트와 색 지정
                            shopManager.SetRaritySpriteAndColor(itemData.Item_Rarity, shop_Item_RarityImageArray[i], shop_ItemNameTextArray[i]);

                            break;

                        case ShopManager.SourceType.Weapon:
                            WeaponData weaponData = shopManager.GetShowWeaponData(items[i].index);
                            //Debug.Log($"로드된 무기 ID: {weaponData.ID}");

                            shop_ItemNameTextArray[i].text = weaponData.Weapon_Name;
                            shop_ItemRarityTextArray[i].text = null;
                            shop_ItemPriceTextArray[i].text = weaponData.Weapon_Base_Price.ToString();
                            shop_ItemAttackTextArray[i].text = weaponData.Weapon_Attack_Multiplier.ToString();
                            shop_ItemAttackSpeedTextArray[i].text = weaponData.Weapon_Attack_Speed_Multiplier.ToString();
                            shop_ItemRangeTextArray[i].text = weaponData.Weapon_Range_Multiplier.ToString();

                            shop_Item_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Weapon, weaponData.ID);

                            SetSlotImageShow(SourceType.Weapon, i); // 슬롯 보이기 지정
                            

                            // 희귀도에 따른 스프라이트와 색 지정
                            shopManager.SetRaritySpriteAndColor(weaponData.Weapon_Rarity, shop_Item_RarityImageArray[i], shop_ItemNameTextArray[i]);
                            break;

                        default:
                            Debug.LogWarning("알 수 없는 소스 타입입니다.");
                            break;
                    }

                }

                else
                {
                    // 칸 비우기
                    ClearShopSlot(SourceType.Item, i);
                }
            }

            else
            {
                // 칸 비우기
                ClearShopSlot(SourceType.Item, i);
            }
        }
    }

    // 적 이름을 업데이트하는 메서드
    private void UpdateShopEnemyDisplay(List<(ShopManager.SourceType sourceType, int index)> enemies)
    {
        for (int i = 0; i < shop_Enemy_ImageArray.Length; i++)
        {
            if (i < enemies.Count)
            {
                if (enemies[i] != EmptySlot)
                {
                    var enemy = enemies[i];

                    //Debug.Log($"체크 인덱스 (UI표기): {enemy.index}");
                    var enemyData = shopManager.GetShowEnemyData(enemy.index);

                    //Debug.Log($"로드된 적 ID: {enemyData.ID}");

                    shop_EnemyNameTextArray[i].text = enemyData.Enemy_Name;
                    shop_EnemyTypeTextArray[i].text = enemyData.Enemy_Type;
                    shop_EnemyTraitTextArray[i].text = enemyData.Enemy_Trait;
                    shop_EnemyPriceTextArray[i].text = enemyData.Enemy_Price.ToString();
                    shop_Enemy_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Enemy, enemyData.ID);

                    SetSlotImageShow(SourceType.Enemy, i); // 슬롯 보이기 지정

                    // 희귀도에 따른 스프라이트와 색 지정
                    shopManager.SetRaritySpriteAndColor(enemyData.Enemy_Rarity, shop_Enemy_RarityImageArray[i], shop_EnemyNameTextArray[i]);                    
                }

                else
                {
                    // 칸 비우기
                    ClearShopSlot(SourceType.Enemy, i);
                }
            }

            else
            {
                // 칸 비우기
                ClearShopSlot(SourceType.Enemy, i);
            }
        }
    }

    // 칸 비우기 공통 메서드
    private void ClearShopSlot(SourceType sourceType, int i)
    {
        switch (sourceType)
        {
            case SourceType.Item:
            case SourceType.Weapon:

                shop_ItemNameTextArray[i].text = null;
                shop_ItemRarityTextArray[i].text = null;
                shop_ItemPriceTextArray[i].text = null;
                shop_ItemAttackTextArray[i].text = null;
                shop_ItemAttackSpeedTextArray[i].text = null;
                shop_ItemRangeTextArray[i].text = null;

                
                shopManager.ImageHide(shop_Item_RarityImageArray[i]);
                shopManager.ImageHide(shop_Item_ImageArray[i]);

                shopManager.ImageHide(shop_ItemRarity_IconArray[i]);
                shopManager.ImageHide(shop_ItemAttack_IconArray[i]);
                shopManager.ImageHide(shop_ItemAttackSpeed_IconArray[i]);
                shopManager.ImageHide(shop_ItemRange_IconArray[i]);
                shopManager.ImageHide(shop_ItemPrice_IconArray[i]);
                
                break;
            case SourceType.Enemy:

                shop_EnemyNameTextArray[i].text = null;
                shop_EnemyTypeTextArray[i].text = null;
                shop_EnemyTraitTextArray[i].text = null;
                shop_EnemyPriceTextArray[i].text = null;

                shopManager.ImageHide(shop_Enemy_RarityImageArray[i]);
                shopManager.ImageHide(shop_Enemy_ImageArray[i]);

                shopManager.ImageHide(shop_EnemyType_IconArray[i]);
                shopManager.ImageHide(shop_EnemyTrait_IconArray[i]);
                shopManager.ImageHide(shop_EnemyPrice_IconArray[i]);

                break;
        }
      
    }

    // 슬롯 보이기 지정
    void SetSlotImageShow(SourceType sourceType, int i)
    {
        switch (sourceType)
        {
            case SourceType.Item:
                shopManager.ImageShow(shop_Item_RarityImageArray[i]);
                shopManager.ImageShow(shop_Item_ImageArray[i]);

                shopManager.ImageShow(shop_ItemRarity_IconArray[i]);
                shopManager.ImageHide(shop_ItemAttack_IconArray[i]);
                shopManager.ImageHide(shop_ItemAttackSpeed_IconArray[i]);
                shopManager.ImageHide(shop_ItemRange_IconArray[i]);
                shopManager.ImageShow(shop_ItemPrice_IconArray[i]);
                break;
            case SourceType.Weapon:
                shopManager.ImageShow(shop_Item_RarityImageArray[i]);
                shopManager.ImageShow(shop_Item_ImageArray[i]);

                shopManager.ImageHide(shop_ItemRarity_IconArray[i]);
                shopManager.ImageShow(shop_ItemAttack_IconArray[i]);
                shopManager.ImageShow(shop_ItemAttackSpeed_IconArray[i]);
                shopManager.ImageShow(shop_ItemRange_IconArray[i]);
                shopManager.ImageShow(shop_ItemPrice_IconArray[i]);
                break;
            case SourceType.Enemy:
                shopManager.ImageShow(shop_Enemy_RarityImageArray[i]);
                shopManager.ImageShow(shop_Enemy_ImageArray[i]);

                shopManager.ImageShow(shop_EnemyType_IconArray[i]);
                shopManager.ImageShow(shop_EnemyTrait_IconArray[i]);
                shopManager.ImageShow(shop_EnemyPrice_IconArray[i]);
                break;
        }
    }
    #endregion

    #region 동적 SO

    List<(ShopManager.SourceType sourceType, int id)> itemList;

    // 초기화
    public void ShopDynamicDataShowInit()
    {
        itemList = shopManager.GetInventoryList_Item()
                           .Select(item => item == null
                               ? (ShopManager.SourceType.Item, 0)
                               : (ShopManager.SourceType.Item, item.ID))
                           .ToList();

        UpdateInventoryImages(
            inventory_Item_ImageArray,
            itemList,
            inventory_Item_AmountTextArray
        ); // 아이템 인벤토리 로드

        UpdateInventoryImages(
            inventory_Weapon_ImageArray,
            shopManager.GetInventoryList_Weapon().Select(weapon => weapon == null
                               ? (ShopManager.SourceType.Weapon, 0)
                               : (ShopManager.SourceType.Weapon, weapon.ID))
                           .ToList()
        ); // 무기 인벤토리 로드

        UpdateInventoryImages(
            inventory_Enemy_ImageArray,
            shopManager.GetInventoryList_Enemy().Select(enemy => enemy == null
                               ? (ShopManager.SourceType.Enemy, 0)
                               : (ShopManager.SourceType.Enemy, enemy.ID))
                           .ToList()
        ); // 적 인벤토리 로드

        UpdateInventoryImages(
            placed_Enemy_ImageArray,
            shopManager.GetPlacedList_Enemy().Select(enemy => enemy == null
                               ? (ShopManager.SourceType.Enemy, 0)
                               : (ShopManager.SourceType.Enemy, enemy.ID))
                           .ToList()
        ); // 적 배치 로드

        UpdateInventoryImages(
            default_Enemy_ImageArray,
            shopManager.GetDefaultList_Enemy().Select(enemy => enemy == null
                               ? (ShopManager.SourceType.Enemy, 0)
                               : (ShopManager.SourceType.Enemy, enemy.ID))
                           .ToList()
        ); // 디폴트 적 배치 로드



        // 무기 성급 배경
        for (int i = 0; i < inventory_Weapon_StarLevelImageArray.Length; i++)
        {
            if (currentGameProgressDataManager.LoadToInventoryWeaponSO().weaponList.Count > i)
            {
                int id = currentGameProgressDataManager.LoadToInventoryWeaponSO().weaponList[i].ID;

                inventory_Weapon_StarLevelImageArray[i].sprite = shopManager.LoadStarGradeSprite(SourceType.Weapon, id);
            }
        }

        // 적 성급 배경
        for (int i = 0; i < inventory_Enemy_StarLevelImageArray.Length; i++)
        {
            if (currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList.Count > i)
            {
                int id = currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList[i].ID;

                inventory_Enemy_StarLevelImageArray[i].sprite = shopManager.LoadStarGradeSprite(SourceType.Enemy, id);
            }
        }

        // 배치존 성급 배경
        for (int i = 0; i < placed_Enemy_StarLevelImageArray.Length; i++)
        {
            if (currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList.Count > i)
            {
                int id = currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList[i].ID;

                placed_Enemy_StarLevelImageArray[i].sprite = shopManager.LoadStarGradeSprite(SourceType.Enemy, id);
            }
        }

        // 디폴트존 성급 배경
        for (int i = 0; i < default_Enemy_StarLevelImageArray.Length; i++)
        {
            if (currentGameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList.Count > i)
            {
                int id = currentGameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList[i].ID;

                default_Enemy_StarLevelImageArray[i].sprite = shopManager.LoadStarGradeSprite(SourceType.Enemy, id);
            }
        }
        
    }

    // 스크롤로 인한 로드
    public void ItemInventoryImageSet(int startIndex, int index)
    {
        int displayIndex = startIndex + index; // 실제 셀 번호 (0~99 중 하나)
        
        itemInventoryIndex[index] = displayIndex;

        inventoryDetailPopShowItemArray[index].IndexFix(displayIndex);

        if (displayIndex < itemList.Count)
        {
            var (sourceType, id) = itemList[displayIndex];

            if(shopManager.LoadSprite(sourceType, id) != null)
            {
                inventory_Item_ImageArray[index].sprite = shopManager.LoadSprite(sourceType, id);

                AmountShow(id, index);                
            }
          
            shopManager.ImageShow(inventory_Item_ImageArray[index]);
            shopManager.TextShow(inventory_Item_AmountTextArray[index]);
        }
        else
        {
            shopManager.ImageHide(inventory_Item_ImageArray[index]);
            shopManager.TextHide(inventory_Item_AmountTextArray[index]);
        }
    }

    public void ImageArrayReOrder(Image image, TextMeshProUGUI text, int index) // 이미지 재 매핑
    {
        inventory_Item_ImageArray[index] = image;
        inventory_Item_AmountTextArray[index] = text;
    }

    void AmountShow(int id, int index) // 수량 UI
    {
        var itemSOList = currentGameProgressDataManager.LoadToInventoryItemSO().itemList;
        
        if (inventory_Item_AmountTextArray[index] != null)
        {
            for (int i = 0; i < itemSOList.Count; i++)
            {
                if (itemSOList[i].ID == id)
                {
                    inventory_Item_AmountTextArray[index].text = itemSOList[i].Item_Amount.ToString();
                    break;
                }
            }
        }

    }

    private void UpdateInventoryImages(Image[] imageArray, List<(ShopManager.SourceType sourceType, int id)> dataList, TMP_Text[] texts = null)
    {
        for (int i = 0; i < imageArray.Length; i++)
        {
            if (i < dataList.Count)
            {
                var (sourceType, id) = dataList[i];

                imageArray[i].sprite = shopManager.LoadSprite(sourceType, id);

                shopManager.ImageShow(imageArray[i]);
                if (texts != null && texts[i] != null)
                {
                    AmountShow(id, i);
                    shopManager.TextShow(texts[i]);
                }
               

                if (imageArray[i].sprite == null)
                {
                    shopManager.ImageHide(imageArray[i]);
                    if (texts != null && texts[i] != null)
                        shopManager.TextHide(texts[i]);
                }
            }
            else
            {
                shopManager.ImageHide(imageArray[i]);
                if (texts != null && texts[i] != null)
                    shopManager.TextHide(texts[i]);
            }
        }
    }



    #endregion

    #region 상세 팝업 관련
    void InitDetailShow() // 판매 품목셀 초기화 (상세 팝업용)
    {
        for(int i=0; i< shopTopDetailPopShowArray.Length;i++)
        {
            var detailPop = shopTopDetailPopShowArray[i];
            if (detailPop != null)
            {
                detailPop.Init(this, i, ShopDetailPopShow.DetailType.ShopTop, shopManager.selectedShowItemsList[i].sourceType);
            }
        }

        for (int i = 0; i < shopDownDetailPopShowArray.Length; i++)
        {
            var detailPop = shopDownDetailPopShowArray[i];
            if (detailPop != null)
            {
                if(shopManager.selectedShowEnemysList.Count > i)
                {
                    detailPop.Init(this, i, ShopDetailPopShow.DetailType.ShopDown, shopManager.selectedShowEnemysList[i].sourceType);
                }
                else
                {
                    Debug.Log("모든 적 매진");
                }
            }
        }
    }

    /*
ShopTop : Item -> 아이템 상세팝업 [상점 상단 정적패널 인덱스 참조]
ShopTop : Weapon -> 무기 상세팝업(판매 비활성화) [상점 상단 정적패널 인덱스 참조]
ShopDown : Enemy -> 적 상세팝업(판매 비활성화) [상점 하단 정적패널 인덱스 참조]
WeaponInventory : Weapon -> 무기 상세팝업(판매 활성화) [무기 인벤 인덱스 참조]
ItemInventory : Item -> 아이템 상세팝업 [아이템 인벤 인덱스 참조]
EnemyInventory : Enemy -> 적 상세팝업(판매 활성화) [적 인벤 인덱스 참조]
EnemyPlaced : Enemy -> 적 상세팝업(판매 활성화) [적 배치 인덱스 참조]
*/

    // 타입별 표기 주요동작
    public void DetailPopShow(ShopDetailPopShow.DetailType detailType, ShopManager.SourceType sourceType, int index)
    {
        DetailPopHide();  // 기존 팝업 닫기

        openedPop = null;

        object data = null;
        bool sellActive = false;

        #region 데이터 로딩 + 판매 가능 여부 설정
        switch (detailType)
        {
            case ShopDetailPopShow.DetailType.ShopTop:
                if (sourceType == SourceType.Item && index < shopManager.selectedShowItemsList.Count && shopManager.selectedShowItemsList[index].index != -1)
                    data = shopManager.GetShowItemData(shopManager.selectedShowItemsList[index].index);
                else if (sourceType == SourceType.Weapon && index < shopManager.selectedShowItemsList.Count && shopManager.selectedShowItemsList[index].index != -1)
                    data = shopManager.GetShowWeaponData(shopManager.selectedShowItemsList[index].index);
                sellActive = false;
                break;

            case ShopDetailPopShow.DetailType.ShopDown:
                if (index < shopManager.selectedShowEnemysList.Count && shopManager.selectedShowEnemysList[index].index != -1)
                    data = shopManager.GetShowEnemyData(shopManager.selectedShowEnemysList[index].index);
                sellActive = false;
                break;

            case ShopDetailPopShow.DetailType.WeaponInventory:
                if (index < currentGameProgressDataManager.LoadToInventoryWeaponSO().weaponList.Count)
                    data = currentGameProgressDataManager.LoadToInventoryWeaponSO().weaponList[index];
                sellActive = true;
                break;

            case ShopDetailPopShow.DetailType.ItemInventory:
                if (index < currentGameProgressDataManager.LoadToInventoryItemSO().itemList.Count)
                    data = currentGameProgressDataManager.LoadToInventoryItemSO().itemList[index];
                sellActive = true;
                break;

            case ShopDetailPopShow.DetailType.EnemyInventory:
                if (index < currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList.Count)
                    data = currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList[index];
                enemyPopType = EnemyPopType.Inventory;
                sellActive = true;
                break;

            case ShopDetailPopShow.DetailType.EnemyPlaced:
                if (index < currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList.Count)
                    data = currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList[index];
                enemyPopType = EnemyPopType.Placed;
                sellActive = true;
                break;

            case ShopDetailPopShow.DetailType.EnemyDefault:
                if (index < currentGameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList.Count)
                    data = currentGameProgressDataManager.LoadToDefaultEnemyDataSO().enemyList[index];
                enemyPopType = EnemyPopType.None;
                sellActive = false;
                break;

            case ShopDetailPopShow.DetailType.Character:
                CharacterData characterData = currentGameProgressDataManager.LoadToDynamicCharacterData();

                SetupPopup(detailPop_Character, detailPop_CharacterTransform);

                

                characterNameText.text = characterData.Character_Name;

                character_Hp_StatText.text = "체력 : ";
                character_Hp_StatValueText.text = characterData.Character_Health.ToString();
                character_Speed_StatText.text = "이동 속도 : ";
                character_Speed_StatValueText.text = characterData.Character_Move_Speed.ToString();
                character_AttackSpeed_StatText.text = "공격 속도 : ";
                character_AttackSpeed_StatValueText.text = characterData.Character_Attack_Speed.ToString();
                character_AttackPower_StatText.text = "공격력 : ";
                character_AttackPower_StatValueText.text = characterData.Character_Attack_Power.ToString();
                character_AttackRange_StatText.text = "사거리 : ";
                character_AttackRange_StatValueText.text = characterData.Character_Range.ToString();
                character_HpRegen_StatText.text = "체력 재생 : ";
                character_HpRegen_StatValueText.text = characterData.Character_HP_Regeneration.ToString();



                break;
        }
        #endregion

        if (data == null)
            return;

        switch (sourceType)
        {
            case SourceType.Item:
                if (data is ItemData item && item.ID != 0)
                {
                    SetupPopup(detailPop_Item, detailPop_ItemTransform);
                    //Debug.Log($"표기 아이템 ID: {item.ID}");

                    item_Image.sprite = shopManager.LoadSprite(sourceType, item.ID);
                    item_NameText.text = item.Item_Name;
                    item_SpecialText.text = item.Item_Info;

                    item_Stat_Text1.text = item.Item_Stat;
                    item_Stat_Text2.text = null;
                    item_Stat_Text3.text = null;
                    item_Stat_Text4.text = null;

                    //shopManager.ImageShow(item_Stat_Image_1);
                    shopManager.ImageHide(item_Stat_Image_2);
                    shopManager.ImageHide(item_Stat_Image_3);
                    shopManager.ImageHide(item_Stat_Image_4);

                    item_BuyCoin_Text.text = item.Item_Base_Price.ToString();


                    // 희귀도에 따른 스프라이트와 색 지정
                    shopManager.SetRaritySpriteAndColor(item.Item_Rarity, null, item_NameText);
                }
                break;

            case SourceType.Weapon:
                if (data is WeaponData weapon && weapon.ID != 0)
                {
                    SetupPopup(detailPop_Weapon, detailPop_WeaponTransform);
                    sellButton_Weapon.gameObject.SetActive(sellActive);
                    //Debug.Log($"표기 무기 ID: {weapon.ID}");

                    weapon_Image.sprite = shopManager.LoadSprite(sourceType, weapon.ID);
                    weapon_NameText.text = weapon.Weapon_Name;
                    weapon_SpecialText.text = weapon.Weapon_Info;

                  
                    weapon_Stat_Text1.text = null;
                    weapon_Stat_Text2.text = $"공격력: {weapon.Weapon_Attack_Multiplier}";
                    weapon_Stat_Text3.text = $"공격 속도: {weapon.Weapon_Attack_Speed_Multiplier}";
                    weapon_Stat_Text4.text = $"사정 거리: {weapon.Weapon_Range_Multiplier}";

                    shopManager.ImageHide(weapon_Stat_Image_1);
                    //shopManager.ImageShow(weapon_Stat_Image_2);
                    //shopManager.ImageShow(weapon_Stat_Image_3);
                    //shopManager.ImageShow(weapon_Stat_Image_4);

                    weapon_BuyCoin_Text.text = weapon.Weapon_Base_Price.ToString();
                    weapon_SellCoin_Text.text = shopManager.GetSellPrice(SourceType.Weapon, weapon.ID).ToString();

                    // 희귀도에 따른 스프라이트와 색 지정
                    shopManager.SetRaritySpriteAndColor(weapon.Weapon_Rarity, null, weapon_NameText);

                    weapon_SellButton_Text.text = "판매";
                }
                break;

            case SourceType.Enemy:
                if (data is EnemyData enemy && enemy.ID != 0)
                {
                    SetupPopup(detailPop_Enemy, detailPop_EnemyTransform);
                    sellButton_Enemy.gameObject.SetActive(sellActive);
                    //Debug.Log($"표기 적 ID: {enemy.ID}");

                    enemy_Image.sprite = shopManager.LoadSprite(sourceType, enemy.ID);
                    enemy_NameText.text = enemy.Enemy_Name;

                    enemy_Race_Text.text = enemy.Enemy_Type;
                    enemy_Class_Text.text = enemy.Enemy_Trait;

                    enemy_Stat_Text1.text = enemy.Enemy_Health.ToString();
                    enemy_Stat_Text2.text = enemy.Enemy_Attack_Power.ToString();
                    enemy_Stat_Text3.text = enemy.Enemy_Gold_Drop.ToString();
                    enemy_Stat_Text4.text = enemy.Enemy_Respawn_Interval.ToString();
                    enemy_Stat_Text5.text = enemy.Enemy_Move_Speed.ToString();
                    enemy_Stat_Text6.text = enemy.Enemy_HP_Regeneration.ToString();
                    enemy_Stat_Text7.text = null;
                    enemy_Stat_Text8.text = null;

                    shopManager.ImageShow(enemy_Stat_Image_1);
                    shopManager.ImageShow(enemy_Stat_Image_2);
                    shopManager.ImageShow(enemy_Stat_Image_3);
                    shopManager.ImageShow(enemy_Stat_Image_4);
                    shopManager.ImageShow(enemy_Stat_Image_5);
                    shopManager.ImageShow(enemy_Stat_Image_6);
                    shopManager.ImageHide(enemy_Stat_Image_7);
                    shopManager.ImageHide(enemy_Stat_Image_8);

                    enemy_BuyCoin_Text.text = enemy.Enemy_Price.ToString();
                    enemy_SellCoin_Text.text = shopManager.GetSellPrice(SourceType.Enemy, enemy.ID).ToString();

                    // 희귀도에 따른 스프라이트와 색 지정
                    shopManager.SetRaritySpriteAndColor(enemy.Enemy_Rarity, null, enemy_NameText);

                    enemy_SellButton_Text.text = "판매";
                }
                break;
        }

        return;

        // 내부 헬퍼 함수
        void SetupPopup(GameObject popObj, Transform popTransform)
        {
            popObj.SetActive(true);
            popObj.transform.position = popTransform.position;
            openedPop = popObj;
            selectedIndex = index;
            //popupRect = rect;
        }
    }

    // 상세 팝업 숨기기
    public void DetailPopHide()
    {
        //StopCheckMouseExit();

        if (openedPop != null)
        {
            openedPop.SetActive(false);
            openedPop = null;
        }

        SetAutoHideActive(true); // 자동 닫기 재활성화
        SetDetailPopStayClick(false); // 상세 팝업 유지 비활성화
    }

    // 셀 클릭
    public void OnClick_Cell()
    {
        if (openedPop != null)
        {
            SetDetailPopStayClick(true);
            SetAutoHideActive(false);
        }
    }

    // 셀 수동 클릭 닫기
    public void OnClick_DetailPopHide() 
    {
        SetDetailPopStayClick(false); // 상세 팝업 유지 비활성화

        DetailPopHide();
    }




    public void SetDetailPopStayClick(bool activeStay) // 상세 팝업 유지 활성화 여부
    {
        detailPopStayCheck = activeStay;
    }

    public bool GetStayDetailPopStay()
    {
        return detailPopStayCheck;
    }

    public void SetAutoHideActive(bool auto)  // 자동 닫기 활성화 설정
    {
        // 투명 패널 버튼 활성화 여부
        openedPopClosePanelButton.gameObject.SetActive(!auto);
    }





    #endregion

    #region 드래그 동작 관련 (상세팝업 초기화 포함)

    void InitDragAndDropZones() // 상세 팝업을 위한 초기화
    {
        InitZonesForArray(inventory_Weapon_ImageArray);
        InitZonesForArray(inventory_Enemy_ImageArray);
        InitZonesForArray(placed_Enemy_ImageArray);
        InitZonesForArray(default_Enemy_ImageArray);
        InitZones(character_Image);
    }

    public void InitZonesForArray(Image[] imageArray)
    {
        for(int i = 0; i < imageArray.Length; i++)
        {
            if (imageArray[i] == null) continue;

            var dragZone = imageArray[i].transform.parent.GetComponent<DragZone>();
            if (dragZone != null)
                dragZone.Init(this);

            var dropZone = imageArray[i].transform.parent.GetComponent<DropZone>();
            if (dropZone != null)
                dropZone.Init(this);

            var detailPop = imageArray[i].transform.parent.GetComponent<ShopDetailPopShow>();
            if (detailPop != null)
                detailPop.Init(this, i);
        }
    }

    public void InitZones(Image image)
    {
        if (image != null)
        {
            var detailPop = image.transform.parent.GetComponent<ShopDetailPopShow>();
            if (detailPop != null)
                detailPop.Init(this, 0);
        }
    }


    // 셀 인덱스 찾기
    public (int index, DragSourceType dragSourceType) ImageToFindIndexAndType(ShopManager.SourceType sourceType, Image image)
    {
        switch (sourceType)
        {
            case ShopManager.SourceType.Item:
                return (Array.IndexOf(inventory_Item_ImageArray, image), DragSourceType.Item);
            case ShopManager.SourceType.Weapon:
                return (Array.IndexOf(inventory_Weapon_ImageArray, image), DragSourceType.Weapon);
            case ShopManager.SourceType.Enemy:
                int index = Array.IndexOf(inventory_Enemy_ImageArray, image);
                if (index != -1)
                    return (index, DragSourceType.Enemy);

                index = Array.IndexOf(placed_Enemy_ImageArray, image);
                return (index, DragSourceType.PlacedEnemy);

        }

        return (0, DragSourceType.None);
    }

    public int GetItemInventorySOIndex(DragSourceType dragSourceType, Image image) // 아이템 인벤 실제 SO 참조할 인덱스 찾기
    {
        switch (dragSourceType)
        {
            case DragSourceType.Item:
                return itemInventoryIndex[Array.IndexOf(inventory_Item_ImageArray, image)];
            case DragSourceType.Weapon:
                return Array.IndexOf(inventory_Weapon_ImageArray, image);
            case DragSourceType.Enemy:
                return Array.IndexOf(inventory_Enemy_ImageArray, image);
            case DragSourceType.PlacedEnemy:
                return Array.IndexOf(placed_Enemy_ImageArray, image);

        }
        return 0;
       
    }

    public GameProgressDataManager GetGameProgressDataManager()
    {
        return currentGameProgressDataManager;
    }

    public GameObject GetDragPrefab()
    {
        return dragPrefab;
    }


    public int GetUnlockWeaponInventoryIndex()
    {
        return shopManager.GetUnlockWeaponInventoryIndex();
    }

    public int GetUnlockPlacedEnemyIndex()
    {
        return shopManager.GetUnlockPlacedEnemyIndex();
    }


    public bool UnlockCellCheck(DragSourceType dragSourceType, int index) // 드래그 & 드랍 잠김 체크
    {
        switch (dragSourceType)
        {
            case DragSourceType.Weapon:
                if (index > GetUnlockWeaponInventoryIndex())
                {
                    Debug.Log($"무기 <color=yellow>{index}</color> 인덱스 잠김");
                    dragContainer.Reset();
                    return false;
                }
                break;

            case DragSourceType.PlacedEnemy:
                if (index > GetUnlockPlacedEnemyIndex())
                {
                    Debug.Log($"적 <color=yellow>{index}</color> 인덱스 잠김");
                    dragContainer.Reset();
                    return false;
                }
                break;
        }

        return true;
    }



    public void ImageShow(Image image)
    {
        shopManager?.ImageShow(image);
    }

    public void ImageHide(Image image)
    {
        shopManager?.ImageHide(image);
    }

    public bool IsImageInArray(Image image, SourceType sourceType)
    {
        switch (sourceType)
        {
            case SourceType.Item:
                return Array.IndexOf(inventory_Item_ImageArray, image) != -1;
            case SourceType.Weapon:
                return Array.IndexOf(inventory_Weapon_ImageArray, image) != -1;
            case SourceType.Enemy:
                return Array.IndexOf(inventory_Enemy_ImageArray, image) != -1 ||
                       Array.IndexOf(placed_Enemy_ImageArray, image) != -1;
        }
        return false;
    }
    #endregion


    #region 버튼 동작 관련 (구매, 판매, 리롤, 잠금, 레벨업)

    void ButtonInit()
    {
        for (int i = 0; i < shop_Item_BuyButtonArray.Length; i++)
        {
            int capturedIndex = i; // 클로저 방지
            shop_Item_BuyButtonArray[i].onClick.RemoveAllListeners();
            shop_Item_BuyButtonArray[i].onClick.AddListener(() => { OnClick_ShopBuyButton_Item(capturedIndex); });
        }

        for (int i = 0; i < shop_Enemy_BuyButtonArray.Length; i++)
        {
            int capturedIndex = i; // 클로저 방지
            shop_Enemy_BuyButtonArray[i].onClick.RemoveAllListeners();
            shop_Enemy_BuyButtonArray[i].onClick.AddListener(() => { OnClick_ShopBuyButton_Enemy(capturedIndex); });
        }


        // 다음 스테이지 버튼 기능 할당
        nextStageButton.onClick.RemoveAllListeners();
        nextStageButton.onClick.AddListener(() => shopManager.ShopClose());

        // 리롤 버튼 기능 할당
        shop_Item_RerollButton.onClick.RemoveAllListeners();
        shop_Item_RerollButton.onClick.AddListener(() => OnClick_ShopReroll(SourceType.Item));
        shop_Enemy_RerollButton.onClick.RemoveAllListeners();
        shop_Enemy_RerollButton.onClick.AddListener(() => OnClick_ShopReroll(SourceType.Enemy));

        // 판매 버튼 기능 할당
        sellButton_Weapon.onClick.RemoveAllListeners();
        sellButton_Weapon.onClick.AddListener(() => SellInventory(SourceType.Weapon));
        sellButton_Enemy.onClick.RemoveAllListeners();
        sellButton_Enemy.onClick.AddListener(() => SellInventory(SourceType.Enemy));

        // 상세 팝업 닫기 기능 할당
        openedPopClosePanelButton.onClick.RemoveAllListeners();
        openedPopClosePanelButton.onClick.AddListener(() => OnClick_DetailPopHide());

        // 잠금 버튼 기능 할당
        shop_Item_LockButton.onClick.RemoveAllListeners();
        shop_Item_LockButton.onClick.AddListener(() => ShopTopLockActive(!currentGameProgressDataManager.itemLockCheck));
        shop_Enemy_LockButton.onClick.RemoveAllListeners();
        shop_Enemy_LockButton.onClick.AddListener(() => ShopBottomLockActive(!currentGameProgressDataManager.enemyLockCheck));

        // 상점 레벨업 기능 할당
        shop_Item_LevelUpButton.onClick.RemoveAllListeners();
        shop_Item_LevelUpButton.onClick.AddListener(() => OnClick_ShopLevelUp());
    }

    public void OnClick_ShopBuyButton_Item(int index)
    {
        if (index < shopManager.selectedShowItemsList.Count)
        {
            if (shopManager.selectedShowItemsList[index].index != -1)
            {
                shopManager.OnClick_ShopBuyButton_Item(index);

                // 정보 리로드
                ShopAllReload();
            }

            else
            {
                Debug.Log("빈칸 구매 실패");
            }
        }
           
    }

    public void OnClick_ShopBuyButton_Enemy(int index)
    {
        if (index < shopManager.selectedShowEnemysList.Count)
        {
            if (shopManager.selectedShowEnemysList[index] != EmptySlot)
            {
                shopManager.OnClick_ShopBuyButton_Enemy(index);

                // 인벤토리 및 상품 UI 갱신
                ShopAllReload();
            }

            else
            {
                Debug.Log("빈칸 구매 실패");
            }
        }
           
    }


    void SellInventory(SourceType sourceType)
    {


        // 무기 or 적
        if (sourceType == SourceType.Weapon)
        {
            // 무기 인벤 SO에서 인덱스에 맞는 무기 접근
            WeaponData weaponData = currentGameProgressDataManager.LoadToInventoryWeaponSO().weaponList[selectedIndex];

            shopManager.InventoryWeaponSell(weaponData, selectedIndex);
        }

        else
        {
            //  적 인벤 or 배치 구분
            if (enemyPopType == EnemyPopType.Inventory)
            {
                // 적 인벤 SO에서 인덱스에 맞는 적 접근
                EnemyData enemyData = currentGameProgressDataManager.LoadToInventoryEnemySO().enemyList[selectedIndex];

                shopManager.InventoryEnemySell(enemyData, selectedIndex);
            }

            else // 배치
            {
                // 적 배치 SO에서 인덱스에 맞는 적 접근
                EnemyData enemyData = currentGameProgressDataManager.LoadToPlacedEnemySO().enemyList[selectedIndex];

                shopManager.PlacedEnemySell(enemyData, selectedIndex);
            }
        }


        // 리로드
        ShopAllReload();

        // 상세 팝업 숨기기
        DetailPopHide();
    }


    void OnClick_ShopReroll(SourceType sourceType)
    {
        switch (sourceType)
        { 
            case SourceType.Item:
                if (!currentGameProgressDataManager.itemLockCheck)
                {
                    shopManager.RerollGoods(sourceType);

                    ShopAllReload(); // 리로드
                }
                break;
            case SourceType.Enemy:
                if (!currentGameProgressDataManager.enemyLockCheck)
                {
                    shopManager.RerollGoods(sourceType);

                    ShopAllReload(); // 리로드
                }
                break;
        }
    }


    public void ShopTopLockActive(bool lockActive)
    {
        shopManager.ShopTopLockActive(lockActive);

        if (currentGameProgressDataManager.itemLockCheck)
            shop_Item_LockButton.GetComponent<Image>().color = new Color32(255, 128, 128, 255);
        else
            shop_Item_LockButton.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
    }

    public void ShopBottomLockActive(bool lockActive)
    {
        shopManager.ShopBottomLockActive(lockActive);

        if (currentGameProgressDataManager.enemyLockCheck)
            shop_Enemy_LockButton.GetComponent<Image>().color = new Color32(255, 128, 128, 255);
        else
            shop_Enemy_LockButton.GetComponent<Image>().color = new Color32(255, 255, 255, 255);
    }
   

    void OnClick_ShopLevelUp()
    {
        shopManager.OnClick_ShopLevelUp();

        ShopAllReload();
    }

    #endregion

    public void Open()
    {
        gameObject.SetActive(true);
        canvasGroup.DOFade(1f, duration);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        isOpen = true;
    }

    public void Close()
    {
        shopManager.ItemListLock();
        shopManager.EnemyListLock();

        canvasGroup.DOFade(0f, duration).OnComplete(() =>
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        });
        isOpen = false;
    }

    public void Toggle()
    {
        if (isOpen) Close();
        else Open();
    }
}


//// 코루틴 추적 종료
//public void StopCheckMouseExit()
//{
//    if (checkCoroutine != null)
//    {
//        StopCoroutine(checkCoroutine);
//        checkCoroutine = null;
//    }
//}

//// 코루틴 추적 시작, 닫기 대기
//public void StartCheckMouseExit(RectTransform thisRect)
//{
//    if (checkCoroutine != null)
//        StopCoroutine(checkCoroutine);

//    checkCoroutine = StartCoroutine(CheckMouseExit(thisRect));
//}



//bool isPointerOver = false;
//Coroutine checkCoroutine;

//public IEnumerator CheckMouseExit(RectTransform thisRect)
//{
//    yield return new WaitForSeconds(0.3f);  // 0.3초 기다린 후

//    while (true)
//    {
//        if (thisRect == null)
//            yield break;

//        Vector2 mousePos = Input.mousePosition;
//        bool inCell = RectTransformUtility.RectangleContainsScreenPoint(thisRect, mousePos);
//        bool inPopup = false;

//        // 팝업이 열린 상태에서 팝업 영역을 확인
//        if (openedPop != null && openedPop.activeInHierarchy)
//        {
//            RectTransform popupRect = openedPop.GetComponent<RectTransform>();
//            if (popupRect != null)
//            {
//                inPopup = RectTransformUtility.RectangleContainsScreenPoint(popupRect, mousePos);
//            }
//        }

//        // 셀을 벗어나고 팝업으로 마우스가 안 들어오면 팝업을 닫기
//        if (!inCell && !inPopup && !isPointerOver)
//        {
//            DetailPopHide();
//            yield break;
//        }

//        yield return null;
//    }
//}

//public void PopUpActive(bool active)
//{
//    isPointerOver = active;
//}


//public void ShopDynamicDataShowInit()
//{
//    for (int i = 0; i < inventory_Item_ImageArray.Length; i++)
//    {
//        if (i < shopManager.GetInventoryList_Item().Count)
//        {
//            inventory_Item_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Item, shopManager.GetInventoryList_Item()[i].ID);
//            //Debug.Log($"아이템 인벤토리 {i}번에 표시될 아이템 ID: {shopManager.GetInventoryList_Item()[i].ID}");
//            shopManager.ImageShow(inventory_Item_ImageArray[i]);
//        }

//        else
//        {
//            shopManager.ImageHide(inventory_Item_ImageArray[i]);
//        }
//    }

//    for (int i = 0; i < inventory_Weapon_ImageArray.Length; i++)
//    {
//        if (i < shopManager.GetInventoryList_Weapon().Count)
//        {
//            inventory_Weapon_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Weapon, shopManager.GetInventoryList_Weapon()[i].ID);
//            //Debug.Log($"무기 인벤토리 {i}번에 표시될 무기 ID: {shopManager.GetInventoryList_Weapon()[i].ID}");
//            shopManager.ImageShow(inventory_Weapon_ImageArray[i]);
//        }

//        else
//        {
//            shopManager.ImageHide(inventory_Weapon_ImageArray[i]);
//        }
//    }

//    for (int i = 0; i < inventory_Enemy_ImageArray.Length; i++)
//    {
//        if (i < shopManager.GetInventoryList_Enemy().Count)
//        {
//            inventory_Enemy_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Enemy, shopManager.GetInventoryList_Enemy()[i].ID);
//            //Debug.Log($"적 인벤토리 {i}번에 표시될 적 ID: {shopManager.GetInventoryList_Enemy()[i].ID}");
//            shopManager.ImageShow(inventory_Enemy_ImageArray[i]);
//        }

//        else
//        {
//            shopManager.ImageHide(inventory_Enemy_ImageArray[i]);
//        }
//    }

//    for (int i = 0; i < placed_Enemy_ImageArray.Length; i++)
//    {
//        if (i < shopManager.GetPlacedList_Enemy().Count)
//        {
//            placed_Enemy_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Enemy, shopManager.GetPlacedList_Enemy()[i].ID);
//            //Debug.Log($"적 배치 {i}번에 표시될 적 ID: {shopManager.GetPlacedList_Enemy()[i].ID}");
//            shopManager.ImageShow(placed_Enemy_ImageArray[i]);
//        }

//        else
//        {
//            shopManager.ImageHide(placed_Enemy_ImageArray[i]);
//        }
//    }
//}

// 상점 구매 동작