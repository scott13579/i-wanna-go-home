using TMPro;
using UnityEngine;

public class CoinUIController : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;

    public void UpdateCoin()
    {
        int coin = GameManager.Instance.gameProgressDataManager.GetCoin();
        coinText.text = coin.ToString();
    }

    private void Start()
    {
        UpdateCoin();
    }
}
