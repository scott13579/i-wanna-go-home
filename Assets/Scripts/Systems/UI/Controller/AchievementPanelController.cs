using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementPanelController : MonoBehaviour
{
    [SerializeField] private SOContainer soContainer;
    [SerializeField] private GameObject achievementCellPrefab;
    [SerializeField] private GameObject rewardPanelPrefab;
    [SerializeField] private Transform contentParent;
    [SerializeField] private Transform rewardPanelParent;
    
    private GameObject currentActiveRewardPanel = null;
    
    // 예: 임시 플레이어 진행도 정보
    private Dictionary<int, float> currentProgressDict = new Dictionary<int, float>()
    {
        { 7001, 5f },  // 예시: ID 7001인 업적이 5만큼 진행됨
        { 7002, 5f },
    };

    void Start()
    {
        GenerateAchievementUI();
    }

    void GenerateAchievementUI()
    {
        // 기존 리스트 및 보상 UI 초기화
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);
        foreach (Transform child in rewardPanelParent)
            Destroy(child.gameObject);

        var achievementList = soContainer.achievementData.achievementList;

        for (int i = 0; i < achievementList.Count; i++)
        {
            var data = achievementList[i];
            GameObject go = Instantiate(achievementCellPrefab, contentParent);
            
            // 텍스트/이미지 설정
            var texts = go.GetComponentsInChildren<TMP_Text>(true);
            var images = go.GetComponentsInChildren<Image>(true);

            float currentProgress = currentProgressDict.TryGetValue(data.ID, out float p) ? p : 0f;
            float goal = data.Achievement_Goal;
            float fillAmount = Mathf.Clamp01(currentProgress / goal);
            
            // Completion Panel 제어: 업적 달성 시에만 활성화
            Transform completionPanel = go.transform.Find("Completion Middle Panel");
            if (completionPanel != null)
            {
                bool isCompleted = currentProgress >= goal;
                completionPanel.gameObject.SetActive(isCompleted);
            }

            foreach (var text in texts)
            {
                switch (text.name)
                {
                    case "[Text] Achievement":
                        text.text = data.Achievement_Name;
                        break;
                    case "[Text] condition":
                        text.text = data.Achievement_Info;
                        break;
                    case "[Text] Gauge":
                        text.text = $"{(int)currentProgress} / {(int)goal}";
                        break;
                    case "[Text] reward":
                        text.text = $"보상: {data.Achievement_Reward_Type} +{data.Achievement_Reward_Value}";
                        break;
                }
            }

            foreach (var image in images)
            {
                if (image.name == "[Image] Gauge Bar Fill")
                    image.fillAmount = fillAmount;
            }

            // 첫 번째 업적이면 기본 보상 UI 생성
            if (i == 0)
            {
                GameObject rewardPanel = Instantiate(rewardPanelPrefab, rewardPanelParent);
                SetRewardUI(rewardPanel, data);
                currentActiveRewardPanel = rewardPanel;
            }

            // 클릭 시 해당 보상 UI만 표시
            var btn = go.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() =>
                {
                    if (currentActiveRewardPanel != null)
                        Destroy(currentActiveRewardPanel);

                    currentActiveRewardPanel = Instantiate(rewardPanelPrefab, rewardPanelParent);
                    SetRewardUI(currentActiveRewardPanel, data);
                });
            }
        }
    }

    void SetRewardUI(GameObject rewardPanel, AchievementData data)
    {
        var rockRewardPanel = rewardPanel.transform.Find("Rock Reward Panel")?.gameObject;
        var rewardDetailPanel = rewardPanel.transform.Find("reward Detail Panel")?.gameObject;

        bool isGold = data.Achievement_Reward_Type == AchievementRewardType.Gold;

        if (rockRewardPanel != null) rockRewardPanel.SetActive(!isGold);
        if (rewardDetailPanel != null) rewardDetailPanel.SetActive(false);

        var texts = rewardPanel.GetComponentsInChildren<TMP_Text>(true);
        foreach (var t in texts)
        {
            switch (t.name)
            {
                case "[Text] Name":
                    t.text = $"{data.Achievement_Reward_Type} +";
                    break;
                case "[Text] Category":
                    t.text = $"수량 : {data.Achievement_Reward_Value}";
                    break;
            }
        }
    }
}
