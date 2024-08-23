//using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapData : MonoBehaviour
{
    public int w;
    public int h;
    public int[,] map;
    public void load()
    {
        map = new int[w, h];//初始化
        for(int i=0;i<transform.childCount;i++)//遍历子物体
        {
            var child = transform.GetChild(i);
            var x = child.position.x;
            var y = child.position.y;
            int type = 0;
            Color color6 = new Color(1, 1, 0, 1);//构造函数
            Color color7 = new Color(0.5f, 1, 0, 1);
            if (child.GetComponent<SpriteRenderer>().color == Color.red)
                type = 1;//草地
            else if (child.GetComponent<SpriteRenderer>().color == Color.black)
                type = 2;//土地
            else if (child.GetComponent<SpriteRenderer>().color == Color.green)
                type = 3;//1秒
            else if (child.GetComponent<SpriteRenderer>().color == Color.blue)
                type = 4;//2秒
            else if (child.GetComponent<SpriteRenderer>().color == Color.cyan)
                type = 5;//3秒
            else if (child.GetComponent<SpriteRenderer>().color == color6)
                type = 6;//4秒
            else if (child.GetComponent<SpriteRenderer>().color == color7)
                type = 7;//5秒
            else if (child.GetComponent<SpriteRenderer>().color == Color.gray)
                type = 8;//铁栅栏
            else if (child.GetComponent<SpriteRenderer>().color == Color.magenta)
                type = 9;//铁牛角
            
            else
                type = 0;//无地图
            map[(int)x, Mathf.Abs((int)y)] = type;
        }
    }
}
