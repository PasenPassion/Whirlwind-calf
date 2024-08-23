using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform niuniu;
    // Update is called once per frame
    void Update()
    {
        if (niuniu.transform.position.y > transform.position.y - 1.5f)
        {
            transform.position = new Vector3(transform.position.x,
            Mathf.Lerp(transform.position.y, niuniu.position.y+1.5f, Time.deltaTime), transform.position.z);
        }
    }
}
