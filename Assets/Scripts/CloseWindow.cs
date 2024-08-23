using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseWindow : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject gameStart;
    private GameObject intro;
    private bool IsClose;
    void Start()
    {
        gameStart = GameObject.Find("GameStart");
        intro = gameObject.transform.GetChild(0).GetChild(0).gameObject;
        if (gameObject.activeSelf)
        {
            var gamestart = gameStart.GetComponent<GameStart>();
            gamestart.enabled = false;
        }    
    }

    // Update is called once per frame
    void Update()
    {
        
        if (IsClose)
        {
            AnimatorStateInfo info = intro.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
            if ((info.normalizedTime > 0.95f) && info.IsName("CloseHorn"))
            {
                gameObject.SetActive(false);
                var gamestart = gameStart.GetComponent<GameStart>();
                gamestart.enabled = true;
            }
        }

    }
    public void Close()
    {
        intro.GetComponent<Animator>().SetTrigger("Close");
        IsClose = true;
    }
}
