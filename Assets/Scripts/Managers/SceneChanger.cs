using Base;
using System.Collections;
using System.Collections.Generic;
using UI.Contexts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneChanger : MonoSingleton<SceneChanger>
{
    // Start is called before the first frame update
    public Button button1;
    
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);
    }
    
    void Start()
    {
        button1.onClick.AddListener(() => changeScene1());
    }

    void Update()
    {
        
    }

    public bool test = true;

    public void changeScene1() {
        Debug.Log(test);
        if (test) {
            SceneManager.LoadSceneAsync("Sample2");
            UIManager.Instance.SetContext(new LobbyUIContext());
            test = !test;
        }
        else {
            SceneManager.LoadSceneAsync("Sample1");
            UIManager.Instance.SetContext(new GameUIContext());
            test = !test;
        }
        
    }
    
}
