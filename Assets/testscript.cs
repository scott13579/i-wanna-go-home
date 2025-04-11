using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class testscript : MonoBehaviour {
    // Start is called before the first frame update
    public Button button;
    void Start() {
        button.onClick.AddListener(() => test());

    }
    bool testbool = true;

    // Update is called once per frame
    void Update() {

    }

    void test() {
        if(testbool) {
            Debug.Log("test");
            testbool = false;
            UIManager.Instance.HidePanel(UIPanelType.MainMenu);
        }
        else {
            Debug.Log("test2");
            testbool = true;
            UIManager.Instance.ShowPanel(UIPanelType.MainMenu);
        }
    }
}
