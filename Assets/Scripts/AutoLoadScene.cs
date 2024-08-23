using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoLoadScene : MonoBehaviour
{
    public EasyTransition.TransitionManager transitionManager;
    public string transitionID;
    public string _sceneName;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transitionManager.LoadScene(_sceneName, "Fade", 2);
    }
}
