using TMPro;
using UnityEngine;

public class CoinUIController : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;

    public void Awake()
    {
        UpdateCoin();
    }
    
    public void UpdateCoin()
    {
        int coin = GameManager.Instance.LoadGameProgressDataManager().GetStageCoin() + GameManager.Instance.LoadGameProgressDataManager().GetCoin();
        coinText.text = coin.ToString();
    }
}
