using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;


public class Array : MonoBehaviour
{
    public ChangeMode changeMode;
    public GameObject images;
    private Vector3 beginPosition;
    private float interval = 465;
    private GameObject canvas;
    private RectTransform rectTransform;
    // Start is called before the first frame update
    void Start()
    {
        beginPosition = images.transform.position;
        canvas = gameObject.transform.parent.gameObject;
        rectTransform = images.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Left()
    {
        AudioManager.Instance.PlaySfx("icon");
        beginPosition = images.transform.position;
        //Debug.Log(beginPosition);
        //images.GetComponent<ChangeMode>().enabled = false;
        canvas.GetComponent<Animator>().SetBool("Drag", true);
        DG.Tweening.Sequence sequence = DOTween.Sequence();
        sequence.Append(images.transform.DOMove(beginPosition + new Vector3(interval/100, 0, 0), 0.5f).SetEase(Ease.OutExpo));
        sequence.OnKill(AutoCorrect);
        //rectTransform.anchoredPosition = Vector2.MoveTowards(rectTransform.anchoredPosition, rectTransform.anchoredPosition + new Vector2(interval, 0), 1125f);

    }
    public void Right()
    {
        AudioManager.Instance.PlaySfx("icon");
        beginPosition = images.transform.position;
        //Debug.Log(beginPosition);
        //images.GetComponent<ChangeMode>().enabled = false;
        canvas.GetComponent<Animator>().SetBool("Drag", true);
        DG.Tweening.Sequence sequence = DOTween.Sequence();
        sequence.Append(images.transform.DOMove(beginPosition - new Vector3(interval/100, 0, 0), 0.5f).SetEase(Ease.OutExpo));
        sequence.OnKill(AutoCorrect);
        //rectTransform.anchoredPosition = Vector2.MoveTowards(rectTransform.anchoredPosition, rectTransform.anchoredPosition - new Vector2(interval, 0), 1125f);
    }

    private void AutoCorrect()
    {
        changeMode.autocorrect = true;
        //images.GetComponent<ChangeMode>().enabled = true;
        beginPosition = images.transform.position;

    }
}
