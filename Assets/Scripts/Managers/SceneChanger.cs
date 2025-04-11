using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void changeScene1() {
        SceneManager.LoadSceneAsync("Sample1");
    }
    
    public void changeScene2() {
        SceneManager.LoadSceneAsync("Sample2");
    }
}
