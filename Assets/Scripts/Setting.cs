using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Setting : MonoBehaviour
{
    public GameObject panel;
    private bool IsClose;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void Exit()
    {
        Application.Quit();
    }
    public void Click()
    {
        AudioManager.Instance.PlaySfx("icon");
        panel.GetComponent<Animator>().SetTrigger("Close");
        IsClose = true;
    }
    // Update is called once per frame
    void Update()
    {
        if (IsClose)
        {
            AnimatorStateInfo info = panel.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
            if ((info.normalizedTime > 0.95f) && info.IsName("CloseSetting"))
            //if (info.IsName("appear"))
            {
                panel.SetActive(false);
            }
        }
        
    }
}
