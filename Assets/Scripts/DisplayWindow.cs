using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DisplayWindow : MonoBehaviour
{
    public GameObject panel;
    // Start is called before the first frame update
    void Start()
    {
        panel.SetActive(false);
    }
    public void Click()
    {
        AudioManager.Instance.PlaySfx("icon");
        panel.SetActive(true);
        panel.GetComponent<Animator>().Play("appear");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
