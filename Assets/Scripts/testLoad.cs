using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class testLoad : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(transform.parent.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Exit()
    {
        gameObject.SetActive(false);
        //Debug.Log("Exit");
    }
    public void LoadScene()
    {
        SceneManager.LoadScene("1");
    }
}
