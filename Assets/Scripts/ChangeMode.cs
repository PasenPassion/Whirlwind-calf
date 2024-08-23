using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ChangeMode : MonoBehaviour
{
    public enum Mode
    {
        compete,classics, endless, brain, react
    };
    private float Speed=100;
    public static Mode GameMode = Mode.classics;
    public bool autocorrect;
    private Vector3 touchStartPosition;
    private Vector3 touchEndPosition;
    private Vector3 touchDirection;
    private Vector3 beginposition;
    public Vector2 dest;
    private RectTransform rectTransform;
    private GameObject canvas;
    private GameObject right,left;
    // Start is called before the first frame update
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = gameObject.transform.parent.gameObject;

        right = canvas.transform.GetChild(7).gameObject;
        left = canvas.transform.GetChild(6).gameObject;
        //image0 = gameObject.transform.GetChild(0).gameObject;
        //image1 = gameObject.transform.GetChild(1).gameObject;
        //image2 = gameObject.transform.GetChild(2).gameObject;
        //image3 = gameObject.transform.GetChild(3).gameObject;
        //image4 = gameObject.transform.GetChild(4).gameObject; 
       
        //image1.GetComponent<Animator>().enabled = true;
        //image0.GetComponent<Animator>().enabled = false;
        //image2.GetComponent<Animator>().enabled = false;
        //image3.GetComponent<Animator>().enabled = false;
        //image4.GetComponent<Animator>().enabled = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            touchStartPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);//初始位置
            //touchDirection = touchStartPosition;
            beginposition = gameObject.transform.position;
        }
        if (Input.GetMouseButton(0))
        {
            touchEndPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);//实时位置
            touchDirection = touchEndPosition - touchStartPosition;
            //touchStartPosition = touchEndPosition;
            if (rectTransform.anchoredPosition.x <= 1988f && rectTransform.anchoredPosition.x >= -1207f)
            {
                gameObject.transform.position = new Vector3(touchDirection.x, 0, 0) + beginposition;
                
                canvas.GetComponent<Animator>().SetBool("Drag", true);
            }

        }
        if (rectTransform.anchoredPosition.x > 1988f)
            rectTransform.anchoredPosition = new Vector3(1988, 0, 0);
        if (rectTransform.anchoredPosition.x < -1207f)
            rectTransform.anchoredPosition = new Vector3(-1207, 0, 0);
        if (Input.GetMouseButtonUp(0))
        {
            autocorrect = true;

        }
        if(autocorrect)
        {
            var mode = canvas.transform.GetChild(1).gameObject;
            if (rectTransform.anchoredPosition.x < 1988f && rectTransform.anchoredPosition.x >= 1588.6f)
            {
                mode.GetComponent<Image>().sprite = Resources.Load<Sprite>("Arts/模式icon/匹配");
                GameMode = Mode.compete;
                dest = new Vector3(1988, 0, 0);
                left.SetActive(false);
                //image0.GetComponent<Animator>().enabled = true;
                //image1.GetComponent<Animator>().enabled = false;
                //image2.GetComponent<Animator>().enabled = false;
                //image3.GetComponent<Animator>().enabled = false;
                //image4.GetComponent<Animator>().enabled = false;
            }
            if (rectTransform.anchoredPosition.x < 1588.6f && rectTransform.anchoredPosition.x >= 789.8f)
            {
                mode.GetComponent<Image>().sprite = Resources.Load<Sprite>("Arts/模式icon/经典");
                GameMode = Mode.classics;
                dest = new Vector3(1189.25f, 0, 0);
                left.SetActive(true);
                //image1.GetComponent<Animator>().enabled = true;
                //image0.GetComponent<Animator>().enabled = false;
                //image2.GetComponent<Animator>().enabled = false;
                //image3.GetComponent<Animator>().enabled = false;
                //image4.GetComponent<Animator>().enabled = false;
            }
            if (rectTransform.anchoredPosition.x < 789.8f && rectTransform.anchoredPosition.x >= -8.875f)
            {
                mode.GetComponent<Image>().sprite = Resources.Load<Sprite>("Arts/模式icon/无尽");
                GameMode = Mode.endless;
                dest = new Vector3(390.5f, 0, 0);
                //image2.GetComponent<Animator>().enabled = true;
                //image1.GetComponent<Animator>().enabled = false;
                //image0.GetComponent<Animator>().enabled = false;
                //image3.GetComponent<Animator>().enabled = false;
                //image4.GetComponent<Animator>().enabled = false;
            }
            if (rectTransform.anchoredPosition.x < -8.875f && rectTransform.anchoredPosition.x > -807.6f)
            {
                mode.GetComponent<Image>().sprite = Resources.Load<Sprite>("Arts/模式icon/烧脑");
                GameMode = Mode.brain;
                dest = new Vector3(-408.25f, 0, 0);
                right.SetActive(true);
                //image3.GetComponent<Animator>().enabled = true;
                //image0.GetComponent<Animator>().enabled = false;
                //image2.GetComponent<Animator>().enabled = false;
                //image1.GetComponent<Animator>().enabled = false;
                //image4.GetComponent<Animator>().enabled = false;
            }
            if (rectTransform.anchoredPosition.x < -807.6f && rectTransform.anchoredPosition.x > -1207f)
            {
                mode.GetComponent<Image>().sprite = Resources.Load<Sprite>("Arts/模式icon/反应");
                GameMode = Mode.react;
                dest = new Vector3(-1207, 0, 0);
                right.SetActive(false);
                //image4.GetComponent<Animator>().enabled = true;
                //image1.GetComponent<Animator>().enabled = false;
                //image2.GetComponent<Animator>().enabled = false;
                //image3.GetComponent<Animator>().enabled = false;
                //image0.GetComponent<Animator>().enabled = false;
            }

            rectTransform.anchoredPosition = Vector2.MoveTowards(rectTransform.anchoredPosition, dest, Speed );
            if (rectTransform.anchoredPosition == dest)
            {
                autocorrect = false;
                canvas.GetComponent<Animator>().SetBool("Drag", false);
            }
        }

    }
}
