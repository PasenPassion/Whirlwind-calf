using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class ChooseGuanQia : MonoBehaviour
{
    public GameObject gameStart;
    public static int MaxGuanqiaCount = 14;//关卡总数
    //检测手指滑动判定滑动方向
    private Vector3 touchStartPosition;
    private Vector3 touchEndPosition;
    private Vector3 touchDirection;
    private Vector3 beginposition;
    private GameObject target;
    private RectTransform rectTransform;
    private int MaxLevel;
    private bool IsClose;
    //private GameObject G1, G2, G3, G4, G5, G6, G7, G8, G9, G10, G11, G12, G13, G14;//可选关卡
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Canvas>().worldCamera = Camera.main;
        target = gameObject.transform.GetChild(0).GetChild(2).gameObject;
        rectTransform = target.GetComponent<RectTransform>();
        if (PlayerPrefs.HasKey("MaxLevel"))
            MaxLevel = PlayerPrefs.GetInt("MaxLevel");
        else
            MaxLevel = 1;
        if (MaxLevel < MaxGuanqiaCount)
        {

            for (int i = MaxLevel + 1; i <= MaxGuanqiaCount; i++)
            {
                target.transform.Find(i.ToString()).GetChild(1).gameObject.SetActive(false);
            }
        }
    }
    // Update is called once per frame
    //float t = 0;
    void Update()
    {
        if (IsClose)
        {
            AnimatorStateInfo info = gameObject.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
            if ((info.normalizedTime > 0.95f) && info.IsName("CloseSetting"))
            //if (info.IsName("appear"))
            {
                gameStart.SetActive(true);
                gameObject.SetActive(false);
            }
        }
        if (Input.GetMouseButtonDown(0))
        {
            touchStartPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);//初始位置
            //touchDirection = touchStartPosition;
            beginposition = target.transform.position;
        }
        if (Input.GetMouseButton(0))
        {
            touchEndPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);//实时位置
            touchDirection = touchEndPosition - touchStartPosition;
            //touchStartPosition = touchEndPosition;
            if (rectTransform.localPosition.y <= 411.5f && rectTransform.localPosition.y >= -3f)
                target.transform.position = new Vector3(0, touchDirection.y * 100, 0) + beginposition;

        }
        if (rectTransform.localPosition.y > 411.5f)
            rectTransform.localPosition = new Vector3(0, 411.5f, 0);
        if (rectTransform.localPosition.y < -3f)
            rectTransform.localPosition = new Vector3(0, -3f, 0);
    }
    public void close()
    {
        AudioManager.Instance.PlaySfx("icon");
        IsClose = true;
        GetComponent<Animator>().SetTrigger("Close");
    }
}
