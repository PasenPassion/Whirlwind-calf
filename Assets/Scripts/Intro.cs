using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Intro : MonoBehaviour
{
    private GameObject gamestart;
    // Start is called before the first frame update
    void Start()
    {
        gamestart = GameObject.Find("GameStart");
        var level = gamestart.GetComponent<GameStart>().level;
        //教程回放
        if (gamestart.GetComponent<GameStart>().mode == 1)
        {
            if (level >= 4)
                gameObject.SetActive(true);
            else
                gameObject.SetActive(false);
        }
        else
            gameObject.SetActive(true);
    }
    public void DisplayIntro()
    {
        AudioManager.Instance.PlaySfx("icon");
        gamestart.GetComponent<GameStart>().DisplayIntro();
    }
}
