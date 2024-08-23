using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelDisplay : MonoBehaviour
{
    private GameObject gamestart;
    // Start is called before the first frame update
    void Start()
    {
        gamestart = GameObject.Find("GameStart");
        var level = gamestart.GetComponent<GameStart>().level;
        gameObject.GetComponent<TextMeshProUGUI>().text = "Level." + level;
        //教程回放
        if (ChangeMode.GameMode == ChangeMode.Mode.classics)
        {
            //点击显示关卡选择
            transform.parent.GetChild(3).GetComponent<Button>().onClick.
                AddListener(gamestart.GetComponent<GameStart>().DisplayChooseGuanqia);

            if (level >= 4)
                gameObject.transform.parent.GetChild(4).gameObject.SetActive(true);
            else
                gameObject.transform.parent.GetChild(4).gameObject.SetActive(false);
        }
        else
        {
            //其他模式没有关卡选择，但有教程回放
            gameObject.transform.parent.GetChild(3).gameObject.SetActive(false);
            gameObject.transform.parent.GetChild(4).gameObject.SetActive(true);
        }
        if (ChangeMode.GameMode == ChangeMode.Mode.brain)
        {
            //显示剩余步数
            gameObject.transform.parent.GetChild(5).gameObject.SetActive(true);
        }
        else
            gameObject.transform.parent.GetChild(5).gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (ChangeMode.GameMode == ChangeMode.Mode.brain)
        {
            //显示剩余步数
            gameObject.transform.parent.GetChild(5).gameObject.GetComponent<TextMeshProUGUI>().text = "Remaining Steps: "
                + gamestart.GetComponent<GameStart>().RunCount;
        }
    }
}
