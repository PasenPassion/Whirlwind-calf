using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeNiu : MonoBehaviour
{
    private GameObject gamestart;
    public GameObject niuniu_1;
    public GameObject niuniu_2;
    // Start is called before the first frame update
    void Start()
    {
        gamestart = GameObject.Find("GameStart");
    }

    // Update is called once per frame
    void Update()
    {
        if(gamestart != null)
        {
            var isFengNiu = gamestart.GetComponent<GameStart>().IsFengNiu;
            if (isFengNiu)
            {
                niuniu_1.SetActive(false);
                niuniu_2.SetActive(true);
            }
            else
            {
                niuniu_2.SetActive(false);
                niuniu_1.SetActive(true);
            }

        }
    }
}
