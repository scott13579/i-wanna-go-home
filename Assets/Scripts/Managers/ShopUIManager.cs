using UnityEngine;

public class ShopUIManager : MonoBehaviour
{
    [SerializeField] private ItemShopController itemShop;
    [SerializeField] private MonsterShopController monsterShop;
    [SerializeField] private StatusPanelController statusPanel;
    [SerializeField] private CenterPanelController centerPanel;
    [SerializeField] private SynergyPanelController synergyPanel;
    [SerializeField] private AdditionalInfoController additionalInfoPanel;
    [SerializeField] private GameBackGroundController gameBackGround;
    
    #region 등록 함수

    public void RegisterItemShop(ItemShopController controller) => itemShop = controller;
    public void RegisterMonsterShop(MonsterShopController controller) => monsterShop = controller;
    public void RegisterStatusPanel(StatusPanelController controller) => statusPanel = controller;
    public void RegisterCenterPanel(CenterPanelController controller) => centerPanel = controller;
    public void RegisterSynergyPanel(SynergyPanelController controller) => synergyPanel = controller;
    public void RegisterAdditionalInfoPanel(AdditionalInfoController controller) => additionalInfoPanel = controller;
    public void RegisterBackground(GameBackGroundController controller) => gameBackGround = controller;

    #endregion

    public void ToggleItemShop() => itemShop?.Toggle();
    public void ToggleMonsterShop() => monsterShop?.Toggle();
    public void ToggleStatusPanel() => statusPanel?.Toggle();
    public void ToggleCenterPanel() => centerPanel?.Toggle();
    public void ToggleSynergyPanel() => synergyPanel?.Toggle();
    public void ToggleAdditionalInfoPanel() => additionalInfoPanel?.Toggle();
    public void ToggleBackground() => gameBackGround?.Toggle();
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnClickOpenCloseAllPanels();
        }
    }
    
    public void OnClickOpenCloseAllPanels()
    {
        ToggleItemShop();
        ToggleMonsterShop();
        ToggleStatusPanel();
        ToggleCenterPanel();
        ToggleSynergyPanel();
        ToggleAdditionalInfoPanel();
        ToggleBackground();
    }
}
