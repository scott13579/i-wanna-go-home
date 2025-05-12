using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndSceneUISelector : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (GameManager.Instance.stageClearType == StageClearType.GameWin)
        {
            UIManager.Instance.ShowPanel(UIPanelType.VictoryPanel);
        }else if (GameManager.Instance.stageClearType == StageClearType.Lose)
        {
            UIManager.Instance.ShowPanel(UIPanelType.FailPanel);
        }
        GameManager.Instance.ThisGameIsOver();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
