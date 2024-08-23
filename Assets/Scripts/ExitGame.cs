using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitGame : MonoBehaviour
{
    bool IsExit=false;
    public GameObject panel;
    // Start is called before the first frame update
    
    void Start()
    {
        panel.SetActive(false);
    }
    float t = 10;
    // Update is called once per frame
    void Update()
    {
        if (t <10)
            t += Time.deltaTime;
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (!IsExit)
            {
                t = 0; IsExit = true;
                panel.SetActive(true);
            }
            else if (t <= 2 && IsExit)
                Application.Quit();//两秒内双击退出程序
        }
        if (t > 2 && IsExit)
        {
            panel.SetActive(false);
            IsExit = false;
            t = 10;
        }
    }
}
