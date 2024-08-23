
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickLoadScene : MonoBehaviour
{
    public EasyTransition.TransitionManager transitionManager;
    public string sceneName;
    public int mode;
    // Start is called before the first frame update
    void Start()
    {
        transitionManager = GameObject.Find("TransitionManager").GetComponent<EasyTransition.TransitionManager>();
    }
    public void Click()
    {
        AudioManager.Instance.PlaySfx("icon");
        transitionManager.LoadScene(sceneName, "Fade", 0f);
    }
    public void Back()
    {
        AudioManager.Instance.PlaySfx("icon");
        GameObject gamestart;
        if (ChangeMode.GameMode != ChangeMode.Mode.endless)
        {
            gamestart = GameObject.Find("GameStart");
            gamestart.GetComponent<GameStart>().enabled = false;
        }
        else
        {
            gamestart = GameObject.Find("endless");
            gamestart.GetComponent<endless>().enabled = false;
        }

        transitionManager.LoadScene(sceneName, "Fade", 0f);
    }
    public void EnterMaxLevel()
    {
        PlayTimes.times--;
        ChangeMode.Mode _mode = (ChangeMode.Mode)mode;
        ChangeMode.GameMode = _mode;
        AudioManager.Instance.PlaySfx("icon");
        if (ChangeMode.GameMode == ChangeMode.Mode.classics)
        {
            if (PlayerPrefs.HasKey("MaxLevel"))
            {
                if (PlayerPrefs.GetInt("MaxLevel") > 14)
                    PlayerPrefs.SetInt("MaxLevel", 14);
                sceneName = PlayerPrefs.GetInt("MaxLevel").ToString();
            }
            else
                sceneName = GameStart.MaxLevel.ToString();
            //sceneName = "1";
            transitionManager.LoadScene(sceneName, "Fade", 0f);
        }
        else if (ChangeMode.GameMode == ChangeMode.Mode.endless)
        {
            sceneName = "2_1";
            transitionManager.LoadScene(sceneName, "Fade", 0f);
        }
        else if (ChangeMode.GameMode == ChangeMode.Mode.brain)
        {
            sceneName = "3_1";
            transitionManager.LoadScene(sceneName, "Fade", 0f);
        }
        else if (ChangeMode.GameMode == ChangeMode.Mode.react)
        {
            sceneName = "4_1";
            transitionManager.LoadScene(sceneName, "Fade", 0f);
        }
        else
            gameObject.transform.parent.GetChild(10).gameObject.SetActive(true);
    }
    public void End()
    {
        GameObject endless = GameObject.Find("endless");
        if (endless != null)
        {
            string scene = "2_1";
            transitionManager.LoadScene(scene, "Niuniu", 0f);
        }
        else
        {
            GameObject gamestart = GameObject.Find("GameStart");
            var game = gamestart.GetComponent<GameStart>();

            if (game.mode == 1)
                transitionManager.LoadScene(game.level.ToString(), "Niuniu", 0f);
            else
            {
                string scene = game.mode + "_1";
                transitionManager.LoadScene(scene, "Niuniu", 0f);
            }
        }
    }
    public void LoadGuanqia()
    {
        AudioManager.Instance.PlaySfx("icon");
        GameStart.Playtimes = 0;
        //transform.Find(string)可寻找隐藏的子物体
        if (gameObject.transform.parent.Find(sceneName).Find(sceneName).gameObject.activeSelf != false)
            transitionManager.LoadScene(sceneName, "Fade", 0f);
        //Debug.Log(gameObject.transform.parent.Find(sceneName).gameObject.name);
        //Debug.Log(sceneName);
    }
    public void DisplayChooseGuanqia()
    {
        //GameObject.Find("GameStart").GetComponent<GameStart>().DisplayChooseGuanqia();
    }
    // Update is called once per frame
    void Update()
    {

    }

}
