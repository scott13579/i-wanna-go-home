using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static UnityEditor.Progress;
using System;
using System.Linq;
using static ShopManager;

public class ShopPanelController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup; // 투명도와 입력처리용
    [SerializeField] private float duration = 0.25f;

    private bool isOpen = false;

    ShopManager shopManager;
    GameProgressDataManager currentGameProgressDataManager;
    [SerializeField] Button nextStageButton;

    // 상점 매니저에서 로드된 SO들을 출력해주는 함수
    [Header("정적 데이터-상단 패널")]
    [SerializeField] Button[] shop_Item_BuyButtonArray;
    [SerializeField] Image[] shop_Item_ImageArray;
    [SerializeField] TMP_Text[] shop_ItemNameTextArray;

    [Header("정적 데이터-하단 패널")]
    [SerializeField] Button[] shop_Enemy_BuyButtonArray;
    [SerializeField] Image[] shop_Enemy_ImageArray;
    [SerializeField] TMP_Text[] shop_EnemyNameTextArray;

    [Header("동적 데이터")]
    [SerializeField] Image[] inventory_Item_ImageArray;
    public int[] itemInventoryIndex;
    [SerializeField] TextMeshProUGUI[] inventory_Item_AmountTextArray;
    [SerializeField] Image[] inventory_Weapon_ImageArray;
    [SerializeField] Image[] inventory_Enemy_ImageArray;
    [SerializeField] Image[] placed_Enemy_ImageArray;
    [SerializeField] Image[] default_Enemy_ImageArray;

    // 아이템 스크롤 뷰 매니저
    [SerializeField] ScrollContentLayoutManager scrollContentLayoutManager;
    int itemInventoryMaxCellCount;


    [Header("드래그용")]
    public DragContainer dragContainer; // 드래그 시작 시 참조되는 컨테이너
    [SerializeField] GameObject dragPrefab; // 드래그 시 마우스를 따라다닐 프리팹


    [Header("상세 팝업용")]
    [SerializeField] GameObject detailPop_Weapon;
    [SerializeField] Button sellButton_Weapon;

    [SerializeField] GameObject detailPop_Item;

    [SerializeField] GameObject detailPop_Enemy;
    [SerializeField] Button sellButton_Enemy;

    [SerializeField] ShopDetailPopShow[] inventoryDetailPopShowItemArray;
    [SerializeField] ShopDetailPopShow[] shopTopDetailPopShowArray;
    [SerializeField] ShopDetailPopShow[] shopDownDetailPopShowArray;

    [Header("상세 팝업 위치 지정")]
    [SerializeField] Transform detailPop_WeaponTransform;
    [SerializeField] Transform detailPop_ItemTransform;
    [SerializeField] Transform detailPop_EnemyTransform;
    GameObject openedPop; // 현재 열린 팝업 확인 및 접근용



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
        nextStageButton.onClick.RemoveAllListeners();
        nextStageButton.onClick.AddListener(() => shopManager.ShopClose());

        ShopItemListShowInit();
        ShopDynamicDataShowInit();

        dragContainer = new DragContainer();

        InitDetailShow(); // 상세 팝업 초기화

        InitDragAndDropZones(); // 드래그 동작 초기화

        ButtonInit();
        scrollContentLayoutManager.Init(this);
        itemInventoryIndex = new int[inventory_Item_ImageArray.Length];   

        scrollContentLayoutManager.StageSelectPopSet(itemInventoryMaxCellCount, inventory_Item_ImageArray);
    }

   

    #region 정적 SO
    public void ShopItemListShowInit()
    {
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
                            shop_Item_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Item, itemData.ID);
                            break;

                        case ShopManager.SourceType.Weapon:
                            WeaponData weaponData = shopManager.GetShowWeaponData(items[i].index);
                            //Debug.Log($"로드된 무기 ID: {weaponData.ID}");

                            shop_ItemNameTextArray[i].text = weaponData.Weapon_Name;
                            shop_Item_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Weapon, weaponData.ID);
                            break;

                        default:
                            Debug.LogWarning("알 수 없는 소스 타입입니다.");
                            break;
                    }

                    shopManager.ImageShow(shop_Item_ImageArray[i]);
                }

                else
                {
                    // 칸 비우기
                    ClearShopSlot(shop_ItemNameTextArray[i], shop_Item_ImageArray[i]);
                }
            }

            else
            {
                // 칸 비우기
                ClearShopSlot(shop_ItemNameTextArray[i], shop_Item_ImageArray[i]);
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

                    var enemyData = shopManager.GetShowEnemyData(enemy.index);

                    Debug.Log($"로드된 적 ID: {enemyData.ID}");

                    shop_EnemyNameTextArray[i].text = enemyData.Enemy_Name;
                    shop_Enemy_ImageArray[i].sprite = shopManager.LoadSprite(ShopManager.SourceType.Enemy, enemyData.ID);

                    shopManager.ImageShow(shop_Enemy_ImageArray[i]);
                }

                else
                {
                    // 칸 비우기
                    ClearShopSlot(shop_EnemyNameTextArray[i], shop_Enemy_ImageArray[i]);
                }
            }

            else
            {
                // 칸 비우기
                ClearShopSlot(shop_EnemyNameTextArray[i], shop_Enemy_ImageArray[i]);
            }
        }
    }

    // 칸 비우기 공통 메서드
    private void ClearShopSlot(TMP_Text itemNameText, Image itemImage)
    {
        itemNameText.text = null;
        shopManager.ImageHide(itemImage);
    }

    #endregion


    #region 동적 SO

    List<(ShopManager.SourceType sourceType, int id)> itemList;

    // 최초 초기화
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
    void InitDetailShow() // 판매셀 초기화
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
                detailPop.Init(this, i, ShopDetailPopShow.DetailType.ShopDown, shopManager.selectedShowEnemysList[i].sourceType);
            }
        }
    }

    public void DetailPopShow(ShopDetailPopShow.DetailType detailType, ShopManager.SourceType sourceType, int index)
    {
        switch (sourceType)
        {
            case SourceType.Item:
                detailPop_Item.SetActive(true);
                openedPop = detailPop_Item;
                openedPop.transform.position = detailPop_ItemTransform.position;
                break;
            case SourceType.Weapon:
                detailPop_Weapon.SetActive(true);
                openedPop = detailPop_Weapon;
                openedPop.transform.position = detailPop_WeaponTransform.position;
                break;
            case SourceType.Enemy:
                detailPop_Enemy.SetActive(true);
                openedPop = detailPop_Enemy;
                openedPop.transform.position = detailPop_EnemyTransform.position;
                break;
        }

    }

    public void DetailPopHide()
    {
        openedPop.SetActive(false);
        openedPop = null;
    }

    #endregion

    #region 드래그 동작 관련

    void InitDragAndDropZones()
    {
        InitZonesForArray(inventory_Weapon_ImageArray);
        InitZonesForArray(inventory_Enemy_ImageArray);
        InitZonesForArray(placed_Enemy_ImageArray);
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


    #region 버튼 동작 관련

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
    }

    public void OnClick_ShopBuyButton_Item(int index)
    {
        if (index < shopManager.selectedShowItemsList.Count)
        {
            // 코인 체크 & 인벤 빈칸 체크
            if (shopManager.BuyCoinCheck(shopManager.selectedShowItemsList[index]) &&
            shopManager.BuyInventoryEmptyCheck(shopManager.selectedShowItemsList[index]))
            {
                shopManager.ShopBuyButton_Item(index);

                // 정보 리로드
                ShopItemListShowInit();
                ShopDynamicDataShowInit();
            }

            else
            {
                Debug.Log("구매 조건 불만족");
            }
        }
          
    }

    public void OnClick_ShopBuyButton_Enemy(int index)
    {
        if (index < shopManager.selectedShowEnemysList.Count)
        {
            // 코인 체크 & 인벤 빈칸 체크
            if (shopManager.BuyCoinCheck(shopManager.selectedShowEnemysList[index]) &&
                shopManager.BuyInventoryEmptyCheck(shopManager.selectedShowEnemysList[index]))
            {
                shopManager.ShopBuyButton_Enemy(shopManager.selectedShowEnemysList[index], index);

                // 정보 리로드
                ShopItemListShowInit();
                ShopDynamicDataShowInit();
            }

            else
            {
                Debug.Log("구매 조건 불만족");
            }
        }
       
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