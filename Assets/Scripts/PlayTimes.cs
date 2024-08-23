using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayTimes : MonoBehaviour
{
    public static int times = 3;
    public GameObject timeText;
    static int addTimes = 0;
    public GameObject AddButton;
    public Sprite Share;
    public Sprite Video;
    // Start is called before the first frame update
    void Start()
    {
        if (addTimes > 0)
        {
            AddButton.GetComponent<Image>().sprite = Video;
        }
        else
        {
            AddButton.GetComponent<Image>().sprite = Share;
        }
        timeText.GetComponent<TextMeshProUGUI>().text = times + " / 3";

    }
    public void AddTime()
    {
        if (times < 3)
        {
            times++;
            timeText.GetComponent<TextMeshProUGUI>().text = times + " / 3";

            addTimes++;
        }
        if (addTimes > 0)
        {
            AddButton.GetComponent<Image>().sprite = Video;
        }
        else
        {
            AddButton.GetComponent<Image>().sprite = Share;
        }
    }

}
