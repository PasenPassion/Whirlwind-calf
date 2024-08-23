using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Finger : MonoBehaviour
{
    public GameObject finger;
    // Start is called before the first frame update
    void Start()
    {
        finger.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            finger.SetActive(false);
        }
    }

    //private void OnMouseDown()
    //{
    //    finger.SetActive(false);
    //}
}
