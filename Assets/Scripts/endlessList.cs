using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class endlessList : MonoBehaviour
{
    public GameObject today;
    public GameObject history;
    // Start is called before the first frame update
 
    // Update is called once per frame
    public void ClickToday()
    {
        today.SetActive(true);
        history.SetActive(false);
    }
    public void ClickHistory()
    {
        history.SetActive(true);
        today.SetActive(false);
    }
    public void ClickBothTransform()
    {
        if (!today.activeSelf)
        {
            today.SetActive(true);
            history.SetActive(false);
        }
        else if (!history.activeSelf)
        {
            history.SetActive(true);
            today.SetActive(false);
        }
        
    }
        
}
