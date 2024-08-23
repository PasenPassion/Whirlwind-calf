using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class mainScene : MonoBehaviour
{
    public GameObject RankingList;
    public GameObject adPanel;
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.PlayMusic("startbgm");
        //List = transform.GetChild(9).gameObject;
    }

    public void DisplayAd()
    {
        adPanel.SetActive(true);
    }
}
