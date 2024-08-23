using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
//using static UnityEditor.ShaderData;


public class Map//储存地图信息
{
    public int[,] paths;

    public Vector2Int enter;
    public Vector2Int exit;

    public int h, w;
    public int num;

    public Map(string maptxt, int num)
    {
        this.num = num;
        string[] map0 = maptxt.Split('\n');
        h = 6;
        w = 9;
        //Debug.Log(h);
        //Debug.Log(w);
        //Debug.Log(map0[1]);
        Generate(maptxt, h, w);
    }
    private void Generate(string maptxt, int h, int w)
    {
        string[] mapT = maptxt.Split('\n');
        paths = new int[h, w];
        for (int i = 0; i < h; i++)
        {
            for (int j = 0; j < w; j++)
            {
                paths[i, j] = ReadChar(mapT[i][j]);
                //除第一块地图以外不需要出生地
                if (num != 0 && paths[i, j] == 2)
                {
                    if (num % 3 == 0)
                    {
                        paths[i, j] = 11;//加时位置
                    }
                    else
                    {
                        paths[i, j] = 1;
                    }
                }
                //计算生成何种笼子
                if (paths[i, j] == 12 || paths[i, j] == 13)
                {
                    if (num % 3 == 0)
                    {
                        paths[i, j] -= 7;
                    }
                    else if (num % 3 == 1)
                    {
                        paths[i, j] -= 8;
                    }
                    else if (num % 3 == 2)
                    {
                        paths[i, j] -= 9;
                    }
                }
            }
        }
    }
    private int ReadChar(char a)
    {
        int b = 0;
        if (a == '0') b = 0;
        if (a == '1') b = 1;
        if (a == '2') b = 2;
        if (a == '3') b = 3;
        if (a == '4') b = 4;
        if (a == '5') b = 5;
        if (a == '6') b = 6;
        if (a == '7') b = 7;
        if (a == '8') b = 8;
        if (a == '9') b = 9;
        if (a == 'e') b = 10;//终点
        if (a == 'a') b = 12;//两种机关//小
        if (a == 'b') b = 13;//大
        return b;
    }
}

public class MapObj//储存地图实例物体
{
    public int h, w;

    public List<GameObject>[,] AllBoundary;
    public int[,] IsCage;
    public bool[,] playoneCage;
    public GameObject[,] Ground;
    public GameObject[,] Horn;

    public MapObj(Map map)
    {
        h = map.h; w = map.w;
        //var p = map.paths;
        AllBoundary = new List<GameObject>[h, w];
        IsCage = new int[h, w];
        playoneCage = new bool[h, w];
        Ground = new GameObject[h, w];
        Horn = new GameObject[h, w];
    }
    public void ChangeEarth(int i, int j, int[,] p)
    {
        if (p[i, j] == 1)
        {
            var grass = Ground[i, j].GetComponent<Animator>();
            grass.SetBool("ChangeEarth", true);
            grass.GetComponent<GrassEarth>().IsChange = 0;
        }
    }
}
public class endless : MonoBehaviour
{
    [SerializeField] private Transform mapobject;
    public Transform mapRoot;

    private List<Map> AllMap;
    private List<MapObj> AllObj;
    //读取地图
    private TextAsset nandu1;
    private TextAsset nandu2;
    private TextAsset nandu3;
    private string[] nandu1str;
    private string[] nandu2str;
    private string[] nandu3str;
    //检测手指滑动判定滑动方向
    private Vector2 touchStartPosition;
    private Vector2 touchEndPosition;
    private Vector2 touchDirection;
    private Vector3 dest;
    private Vector2Int dir;
    private bool IsMove;
    private bool playoneRun;
    private int NowMapNum;
    private float interval = 0.5f;
    private float t;//游戏时长
    private float GameTime;//实际倒计时//GameTime = AllTime - t;
    private float AllTime;//总剩余时间
    private float tapTime = 0;
    private bool BeginTime = false;
    private bool GameEnd;
    private float Speed = 0.2f;

    public GameObject txtNum;
    private GameObject EndWindow;

    private GameObject ground;
    private GameObject Niuniu;
    private Transform niuniu;
    private Transform niuniu_1;
    private Transform niuniu_2;
    private bool IsFengNiu = false;
    private bool IsFacingRight = true;
    private int playerH, playerW;

    private bool playoneGameEnd = true;
    public int grade;
    private float EndDisplayDelay = 0;
    private bool EndDisplay = false;

    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.PlayMusic("playbgm");
        AllMap = new List<Map>();
        AllObj = new List<MapObj>();
        NowMapNum = 0;
        t = 0;
        AllTime = 5f;
        grade = 0;
        ReadtxtMap();
        StartMap();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsFengNiu)//切换牛牛状态
        {
            niuniu = niuniu_2;
        }
        else
            niuniu = niuniu_1;
        if (BeginTime) t += Time.deltaTime;

        GameTime = AllTime - t;
        if (GameTime <= 0)
        {
            GameEnd = true;
            GameTime = 0;
        }
        txtNum.GetComponent<TextMeshProUGUI>().text = GameTime.ToString("0.00") + "s";

        //遍历当前板块更新笼子与草地数量
        int grasssum = 0;
        var p = AllMap[NowMapNum].paths;
        var obj = AllObj[NowMapNum];
        for (int i = 0; i < AllMap[NowMapNum].h; i++)
        {
            for (int j = 0; j < AllMap[NowMapNum].w; j++)
            {
                if (p[i, j] == 1)
                {
                    grasssum += obj.Ground[i, j].GetComponent<GrassEarth>().IsChange;
                }
                obj.IsCage[i, j] = InitCage(i, j, p);
                if (obj.IsCage[i, j] == 3 && !GameEnd)
                {
                    if (playerH == i && playerW == j)
                    {
                        GameEnd = true;
                        obj.Ground[i, j].GetComponent<Animator>().SetBool("AutoCatch", true);
                        if (obj.playoneCage[i, j])
                        {
                            //AudioManager2.Cage();
                            AudioManager.Instance.PlaySfx("cage");
                            obj.playoneCage[i, j] = false;
                        }
                    }
                }
            }
        }
        if (grasssum == 0)//当前模块草地为0时打开下一模块栅栏
        {
            for (int i = 0; i < AllMap[NowMapNum].h; i++)
            {
                for (int j = 0; j < AllMap[NowMapNum].w; j++)
                {
                    if (obj.AllBoundary[i, j] != null)
                    {
                        if (obj.AllBoundary[i, j][6] != null)
                        {
                            obj.AllBoundary[i, j][6].GetComponent<Animator>().SetTrigger("BreakThrough");
                            obj.AllBoundary[i, j][6] = null;
                        }
                    }
                }
            }
        }

        if (!GameEnd)
        {
            if (Input.GetMouseButtonDown(0))
            {
                touchStartPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }
            if (Input.GetMouseButton(0))
            {
                tapTime += Time.deltaTime;
            }
            if (Input.GetMouseButtonUp(0) || tapTime >= 0.1f)
            {
                touchEndPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                touchDirection = (touchEndPosition - touchStartPosition).normalized;
                playoneRun = true;
                if (touchDirection.y < touchDirection.x && touchDirection.y > -touchDirection.x)
                {
                    dir = new Vector2Int(0, 1); if (!GameEnd) NiuMove();
                }
                else if (touchDirection.y > touchDirection.x && touchDirection.y < -touchDirection.x)
                {
                    dir = new Vector2Int(0, -1); if (!GameEnd) NiuMove();
                }
                else if (touchDirection.x < touchDirection.y && touchDirection.x > -touchDirection.y)
                {
                    dir = new Vector2Int(1, 0); if (!GameEnd) NiuMove();
                }
                else if (touchDirection.x > touchDirection.y && touchDirection.x < -touchDirection.y)
                {
                    dir = new Vector2Int(-1, 0); if (!GameEnd) NiuMove();
                }
                BeginTime = true;//开始计时
                tapTime = 0;
                touchStartPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }
        }

        if (IsMove)
        {
            if (playoneRun && Niuniu.transform.position != dest)
            {
                //AudioManager1.Run();
                AudioManager.Instance.PlaySfx("run");
                playoneRun = false;
            }
            Niuniu.transform.DOMove(dest, Speed);
            if (Niuniu.transform.position == dest)
            {
                niuniu.GetComponent<Animator>().SetBool("UpRun", false);
                niuniu.GetComponent<Animator>().SetTrigger("UpStop");
                niuniu.GetComponent<Animator>().SetBool("DownRun", false);
                niuniu.GetComponent<Animator>().SetTrigger("DownStop");
                niuniu.GetComponent<Animator>().SetBool("SideRun", false);
                niuniu.GetComponent<Animator>().SetTrigger("SideStop");
                IsMove = false;
            }
        }
        if (GameEnd)
        {
            if (EndDisplay)
                EndDisplayDelay += Time.deltaTime;
            if (EndDisplayDelay > 1)
            {
                EndWindow.SetActive(true);
                var FailTimes = EndWindow.transform.GetChild(2).GetChild(0).gameObject;
                FailTimes.GetComponent<TextMeshProUGUI>().text = "你一共吃掉了" + grade + "米的草地";
                FailTimes.GetComponent<TextMeshProUGUI>().fontSize = 70;
            }
            if (playoneGameEnd)
            {
                //AudioManager2.Fail();
                AudioManager.Instance.PlaySfx("fail");
                AudioManager.Instance.musicSource.Stop();
                niuniu.GetComponent<Animator>().SetTrigger("End");
                EndDisplay = true;
                playoneGameEnd = false;
            }
        }
    }

    private void NiuMove()
    {
        var p = AllMap[NowMapNum].paths;
        var obj = AllObj[NowMapNum];
        if (dir.x == 1 && dir.y == 0)
        {
            niuniu.GetComponent<Animator>().SetBool("UpRun", true);
            dir.x = 0;
            int i = playerH;
            int j = playerW;
            obj.IsCage[i, j] = InitCage(i, j, p);

            for (; i < 6 && !obj.AllBoundary[i, j][0] && !obj.AllBoundary[i, j][4] && !obj.AllBoundary[i, j][6]
                && obj.IsCage[i, j] != 1 && obj.IsCage[i, j] != 3; i++)
            {
                if (obj.IsCage[i, j] == 2 && (playerH != i || playerW != j))
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);

                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
            }
            if (i == 6)
            {
                dir.x = 1; dir.y = 0;
                playerH = 0; playerW = j;
                NowMapNum++;
                if (AllMap.Count < 10)
                {
                    GetOneMap(nandu1str[Random.Range(0, nandu1str.Length)]);
                }
                else if (AllMap.Count < 20)
                {
                    GetOneMap(nandu2str[Random.Range(0, nandu2str.Length)]);
                }
                else
                {
                    GetOneMap(nandu3str[Random.Range(0, nandu3str.Length)]);
                }
                NiuMove();
                //冲过铁栏杆后在下一模块起点下生成栅栏防止倒退
                ground = Resources.Load<GameObject>("Prefabs/栅栏下");
                var boundary = Instantiate(ground, mapRoot.transform);
                boundary.transform.position = new Vector3(0, -interval / 2, 0) + AllObj[NowMapNum].Ground[0, 4].transform.position;
                AllObj[NowMapNum].AllBoundary[0, 4][1] = boundary;
                //清除之前的物体
                if (NowMapNum >= 3)
                {
                    //Debug.Log(1);
                    var uselessObj = AllObj[NowMapNum - 3];
                    foreach (var item in uselessObj.AllBoundary)
                    {
                        if (item != null)
                        {
                            foreach (var item1 in item)
                            {
                                if (item1 != null)
                                {
                                    Destroy(item1);
                                }
                            }
                        }
                    }
                    foreach (var item in uselessObj.Ground)
                    {
                        if (item != null)
                        {
                            Destroy(item);
                        }
                    }
                    foreach (var item in uselessObj.Horn)
                    {
                        if (item != null)
                        {
                            Destroy(item);
                        }
                    }
                }
            }
            else if (obj.AllBoundary[i, j][0])
            {
                if (obj.IsCage[i, j] == 2)
                {
                    AudioManager.Instance.PlaySfx("winthrough");
                    //AudioManager3.WinThrough();
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);
                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                playerH = i; playerW = j;
                dest = obj.Ground[i, j].transform.position;
                IsMove = true;
                obj.AllBoundary[i, j][0].GetComponent<Animator>().SetTrigger("Hit");
            }
            else if (obj.AllBoundary[i, j][4])//正面铁栅栏
            {
                p[i, j] = 1;
                obj.AllBoundary[i, j][4].GetComponent<SpriteRenderer>().sortingOrder = 4;
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                if (IsFengNiu)
                {
                    IsFengNiu = false;
                    obj.AllBoundary[i, j][4].GetComponent<Animator>().SetTrigger("BreakThrough");
                    obj.AllBoundary[i, j][4] = null;
                    dir.x = 1; dir.y = 0;
                    playerH = i; playerW = j;
                    if (!GameEnd)
                    {
                        NiuMove();
                        return;
                    }
                }
                else
                {
                    playerH = i; playerW = j;
                    dest = obj.Ground[i, j].transform.position;
                    IsMove = true;
                }
            }
            else if (obj.AllBoundary[i, j][6])//终点铁栅栏
            {
                //Debug.Log(i);
                //Debug.Log(j);
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (obj.IsCage[i, j] == 2)
                {
                    AudioManager.Instance.PlaySfx("winthrough");
                    //AudioManager3.WinThrough();
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);
                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }

                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                //遍历模块草地数，如果草地为0打开铁栅栏并且牛牛直接移动到下一模块
                int grasssum = 0;
                for (int m = 0; m < AllMap[NowMapNum].h; m++)
                {
                    for (int n = 0; n < AllMap[NowMapNum].w; n++)
                    {
                        if (p[m, n] == 1)
                        {
                            grasssum += obj.Ground[m, n].GetComponent<GrassEarth>().IsChange;
                        }
                        obj.IsCage[m, n] = InitCage(m, n, p);
                        if (obj.IsCage[m, n] == 3 && !GameEnd)
                        {
                            if (playerH == m && playerW == n)
                            {
                                GameEnd = true;
                                obj.Ground[m, n].GetComponent<Animator>().SetBool("AutoCatch", true);
                                if (obj.playoneCage[m, n])
                                {
                                    //AudioManager2.Cage();
                                    AudioManager.Instance.PlaySfx("cage");
                                    obj.playoneCage[m, n] = false;
                                }
                            }
                        }
                    }
                }
                if (grasssum == 0)//当前模块草地为0时打开下一模块栅栏
                {
                    for (int m = 0; m < AllMap[NowMapNum].h; m++)
                    {
                        for (int n = 0; n < AllMap[NowMapNum].w; n++)
                        {
                            //Debug.Log(NowMapNum);
                            if (obj.AllBoundary[m, n] != null)
                            {
                                if (obj.AllBoundary[m, n][6] != null)
                                {
                                    obj.AllBoundary[m, n][6].GetComponent<Animator>().SetTrigger("BreakThrough");
                                    obj.AllBoundary[m, n][6] = null;
                                }
                            }
                        }
                    }
                    dir.x = 1; dir.y = 0;
                    playerH = 0; playerW = j;
                    NowMapNum++;
                    if (AllMap.Count < 10)
                    {
                        GetOneMap(nandu1str[Random.Range(0, nandu1str.Length)]);
                    }
                    else if (AllMap.Count < 20)
                    {
                        GetOneMap(nandu2str[Random.Range(0, nandu2str.Length)]);
                    }
                    else
                    {
                        GetOneMap(nandu3str[Random.Range(0, nandu3str.Length)]);
                    }
                    NiuMove();
                    //冲过铁栏杆后在下一模块起点下生成栅栏防止倒退
                    ground = Resources.Load<GameObject>("Prefabs/栅栏下");
                    var boundary = Instantiate(ground, mapRoot.transform);
                    boundary.transform.position = new Vector3(0, -interval / 2, 0) + AllObj[NowMapNum].Ground[0, 4].transform.position;
                    AllObj[NowMapNum].AllBoundary[0, 4][1] = boundary;
                    //清除之前的物体
                    if (NowMapNum >= 3)
                    {
                        //Debug.Log(1);
                        var uselessObj = AllObj[NowMapNum - 3];
                        foreach (var item in uselessObj.AllBoundary)
                        {
                            if (item != null)
                            {
                                foreach (var item1 in item)
                                {
                                    if (item1 != null)
                                    {
                                        Destroy(item1);
                                    }
                                }
                            }
                        }
                        foreach (var item in uselessObj.Ground)
                        {
                            if (item != null)
                            {
                                Destroy(item);
                            }
                        }
                        foreach (var item in uselessObj.Horn)
                        {
                            if (item != null)
                            {
                                Destroy(item);
                            }
                        }
                    }
                    //return;
                }
                else//不为0时停下
                {
                    playerH = i; playerW = j;
                    dest = obj.Ground[i, j].transform.position;
                    IsMove = true;
                }
            }
            else if (obj.IsCage[i, j] == 1)
            {
                GameEnd = true;
                dest = obj.Ground[i, j].transform.position;
                playerH = i; playerW = j;
                IsMove = true;
                obj.Ground[i, j].GetComponent<Animator>().SetTrigger("Catch");
                niuniu.GetComponent<Animator>().SetTrigger("End");
                //AudioManager2.Cage();
                AudioManager.Instance.PlaySfx("cage");
            }
            else if (obj.IsCage[i, j] == 3)
            {
                GameEnd = true;
                dest = obj.Ground[i - 1, j].transform.position;
                playerH = i - 1; playerW = j;
                IsMove = true;
                niuniu.GetComponent<Animator>().SetTrigger("End");
                obj.Ground[i, j].GetComponent<Animator>().SetTrigger("Hit");
            }
        }
        else if (dir.x == -1 && dir.y == 0)
        {
            niuniu.GetComponent<Animator>().SetBool("DownRun", true);
            dir.x = 0;
            int i = playerH;
            int j = playerW;
            obj.IsCage[i, j] = InitCage(i, j, p);
            for (; !obj.AllBoundary[i, j][1] && !obj.AllBoundary[i, j][4]
    && obj.IsCage[i, j] != 1 && obj.IsCage[i, j] != 3; i--)
            {
                if (obj.IsCage[i, j] == 2 && (playerH != i || playerW != j))
                {
                    AudioManager.Instance.PlaySfx("winthrough");
                    //AudioManager3.WinThrough();
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);
                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
            }
            if (obj.AllBoundary[i, j][1])
            {
                if (obj.IsCage[i, j] == 2)
                {
                    AudioManager.Instance.PlaySfx("winthrough");
                    //AudioManager3.WinThrough();
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);
                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                playerH = i; playerW = j;
                dest = obj.Ground[i, j].transform.position;
                IsMove = true;
                obj.AllBoundary[i, j][1].GetComponent<Animator>().SetTrigger("Hit");
            }
            if (obj.AllBoundary[i, j][4])//正面铁栅栏
            {
                if (niuniu == niuniu_2)
                {
                    p[i, j] = 1;
                }
                obj.AllBoundary[i, j][4].GetComponent<SpriteRenderer>().sortingOrder = 4;
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                if (IsFengNiu)
                {
                    IsFengNiu = false;
                    obj.AllBoundary[i, j][4].GetComponent<Animator>().SetTrigger("BreakThrough");
                    obj.AllBoundary[i, j][4] = null;
                    dir.x = -1; dir.y = 0;
                    playerH = i + 1; playerW = j;
                    if (!GameEnd)
                    {
                        NiuMove();
                        return;
                    }
                }
                else
                {
                    playerH = i + 1; playerW = j;
                    dest = obj.Ground[i + 1, j].transform.position;
                    IsMove = true;
                }
            }
            if (obj.IsCage[i, j] == 1)
            {
                GameEnd = true;
                dest = obj.Ground[i, j].transform.position;
                playerH = i; playerW = j;
                IsMove = true;
                obj.Ground[i, j].GetComponent<Animator>().SetTrigger("Catch");
                niuniu.GetComponent<Animator>().SetTrigger("End");
                //AudioManager2.Cage();
                AudioManager.Instance.PlaySfx("cage");
            }
            if (obj.IsCage[i, j] == 3)
            {
                GameEnd = true;
                dest = obj.Ground[i + 1, j].transform.position;
                playerH = i + 1; playerW = j;
                IsMove = true;
                niuniu.GetComponent<Animator>().SetTrigger("End");
                obj.Ground[i, j].GetComponent<Animator>().SetTrigger("Hit");
            }
        }
        else if (dir.x == 0 && dir.y == -1)
        {
            if (IsFacingRight)
            {
                Niuniu.transform.Rotate(new Vector3(0, 180, 0));
                IsFacingRight = false;
            }
            niuniu.GetComponent<Animator>().SetBool("SideRun", true);
            dir.y = 0;
            int i = playerH;
            int j = playerW;
            obj.IsCage[i, j] = InitCage(i, j, p);
            for (; !obj.AllBoundary[i, j][2] && !obj.AllBoundary[i, j][5]
    && obj.IsCage[i, j] != 1 && obj.IsCage[i, j] != 3; j--)
            {
                if (obj.IsCage[i, j] == 2 && (playerH != i || playerW != j))
                {
                    AudioManager.Instance.PlaySfx("winthrough");
                    //AudioManager3.WinThrough();
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);
                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
            }
            if (obj.AllBoundary[i, j][2])
            {
                if (obj.IsCage[i, j] == 2)
                {
                    AudioManager.Instance.PlaySfx("winthrough");
                    //AudioManager3.WinThrough();
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);
                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                playerH = i; playerW = j;
                dest = obj.Ground[i, j].transform.position;
                IsMove = true;
                obj.AllBoundary[i, j][2].GetComponent<Animator>().SetTrigger("Hit");
            }
            if (obj.AllBoundary[i, j][5])//侧面铁栅栏
            {
                if (niuniu == niuniu_2)
                {
                    p[i, j] = 1;
                }
                obj.AllBoundary[i, j][5].GetComponent<SpriteRenderer>().sortingOrder = 4;
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                if (IsFengNiu)
                {
                    IsFengNiu = false;
                    obj.AllBoundary[i, j][5].GetComponent<Animator>().SetTrigger("BreakThrough");
                    obj.AllBoundary[i, j][5] = null;
                    dir.x = -1; dir.y = 0;
                    playerH = i; playerW = j + 1;
                    if (!GameEnd)
                    {
                        NiuMove();
                        return;
                    }
                }
                else
                {
                    playerH = i; playerW = j + 1;
                    dest = obj.Ground[i, j + 1].transform.position;
                    IsMove = true;
                }
            }
            if (obj.IsCage[i, j] == 1)
            {
                GameEnd = true;
                dest = obj.Ground[i, j].transform.position;
                playerH = i; playerW = j;
                IsMove = true;
                obj.Ground[i, j].GetComponent<Animator>().SetTrigger("Catch");
                niuniu.GetComponent<Animator>().SetTrigger("End");
                //AudioManager2.Cage();
                AudioManager.Instance.PlaySfx("cage");
            }
            if (obj.IsCage[i, j] == 3)
            {
                GameEnd = true;
                dest = obj.Ground[i, j + 1].transform.position;
                playerH = i; playerW = j + 1;
                IsMove = true;
                niuniu.GetComponent<Animator>().SetTrigger("End");
                obj.Ground[i, j].GetComponent<Animator>().SetTrigger("Hit");
            }
        }
        else if (dir.x == 0 && dir.y == 1)
        {
            if (!IsFacingRight)
            {
                Niuniu.transform.Rotate(new Vector3(0, 180, 0));
                IsFacingRight = true;
            }
            niuniu.GetComponent<Animator>().SetBool("SideRun", true);
            dir.y = 0;
            int i = playerH;
            int j = playerW;
            obj.IsCage[i, j] = InitCage(i, j, p);
            for (; !obj.AllBoundary[i, j][3] && !obj.AllBoundary[i, j][5]
    && obj.IsCage[i, j] != 1 && obj.IsCage[i, j] != 3; j++)
            {
                if (obj.IsCage[i, j] == 2 && (playerH != i || playerW != j))
                {
                    AudioManager.Instance.PlaySfx("winthrough");
                    //AudioManager3.WinThrough();
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);
                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
            }
            if (obj.AllBoundary[i, j][3])
            {
                if (obj.IsCage[i, j] == 2)
                {
                    AudioManager.Instance.PlaySfx("winthrough");
                    //AudioManager3.WinThrough();
                }
                if (p[i, j] == 9)
                {
                    p[i, j] = 1;
                    IsFengNiu = true;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                }
                if (p[i, j] == 11)//加时
                {
                    p[i, j] = 1;
                    AllTime += 5f;
                    obj.Horn[i, j].GetComponent<Animator>().SetTrigger("up");
                    DestroyHourglass(obj, i, j);
                }
                if (p[i, j] == 10)
                {
                    p[i, j] = 1;
                }
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                playerH = i; playerW = j;
                dest = obj.Ground[i, j].transform.position;
                IsMove = true;
                obj.AllBoundary[i, j][3].GetComponent<Animator>().SetTrigger("Hit");
            }
            if (obj.AllBoundary[i, j][5])//侧面铁栅栏
            {
                p[i, j] = 1;
                obj.AllBoundary[i, j][5].GetComponent<SpriteRenderer>().sortingOrder = 4;
                if (p[i, j] == 1)
                {
                    if (obj.Ground[i, j].GetComponent<GrassEarth>().IsChange == 1)
                    {
                        grade++;
                    }
                }
                obj.ChangeEarth(i, j, p);
                if (IsFengNiu)
                {
                    IsFengNiu = false;
                    obj.AllBoundary[i, j][5].GetComponent<Animator>().SetTrigger("BreakThrough");
                    obj.AllBoundary[i, j][5] = null;
                    dir.x = 1; dir.y = 0;
                    playerH = i; playerW = j;
                    if (!GameEnd)
                    {
                        NiuMove();
                        return;
                    }
                }
                else
                {
                    playerH = i; playerW = j;
                    dest = obj.Ground[i, j].transform.position;
                    IsMove = true;
                }
            }
            if (obj.IsCage[i, j] == 1)
            {
                GameEnd = true;
                dest = obj.Ground[i, j].transform.position;
                playerH = i; playerW = j;
                IsMove = true;
                obj.Ground[i, j].GetComponent<Animator>().SetTrigger("Catch");
                niuniu.GetComponent<Animator>().SetTrigger("End");
                //AudioManager2.Cage();
                AudioManager.Instance.PlaySfx("cage");
            }
            if (obj.IsCage[i, j] == 3)
            {
                GameEnd = true;
                dest = obj.Ground[i, j - 1].transform.position;
                playerH = i; playerW = j - 1;
                IsMove = true;
                niuniu.GetComponent<Animator>().SetTrigger("End");
                obj.Ground[i, j].GetComponent<Animator>().SetTrigger("Hit");
            }
        }
    }
    private MapObj InitEachMap(Map map)
    {
        var mapObj = new MapObj(map);
        var p = map.paths;
        //实例化物体
        for (int i = 0; i < map.h; i++)
        {
            for (int j = 0; j < map.w; j++)
            {
                if (p[i, j] == 1 || p[i, j] == 9 || p[i, j] == 8 || p[i, j] == 10 || p[i, j] == 11)
                {
                    if (p[i, j] == 9)
                    {
                        ground = Resources.Load<GameObject>("Prefabs/铁牛角");
                        var horn = Instantiate(ground, mapobject.transform);
                        horn.transform.position = new Vector3(j * interval, i * interval + 0.17f, 0) + mapRoot.transform.position;
                        horn.name = "铁牛角" + i + j;
                        mapObj.Horn[i, j] = horn;
                    }
                    else if (p[i, j] == 11)
                    {
                        ground = Resources.Load<GameObject>("Prefabs/沙漏");
                        var horn = Instantiate(ground, mapobject.transform);
                        horn.transform.position = new Vector3(j * interval, i * interval + 0.17f, 0) + mapRoot.transform.position;
                        horn.name = "沙漏" + i + j;
                        mapObj.Horn[i, j] = horn;
                    }
                    ground = Resources.Load<GameObject>("Prefabs/草地");
                    var grass = Instantiate(ground, mapobject.transform);
                    grass.transform.position = new Vector3(j * interval, i * interval, 0) + mapRoot.transform.position;
                    grass.name = "草地" + i + j;
                    mapObj.Ground[i, j] = grass;
                    mapObj.AllBoundary[i, j] = InitBoundary(i, j, p);
                }
                else if (p[i, j] == 2)
                {
                    playerH = i; playerW = j;
                    ground = Resources.Load<GameObject>("Prefabs/出生地");
                    var earth = Instantiate(ground, mapobject.transform);
                    earth.transform.position = new Vector3(j * interval, i * interval, 0) + mapRoot.transform.position;
                    earth.name = "土地" + i + j;
                    mapObj.Ground[i, j] = earth;
                    Niuniu = Resources.Load<GameObject>("Prefabs/牛牛");
                    Niuniu = Instantiate(Niuniu, mapobject.transform);
                    Niuniu.name = "Niuniu";
                    niuniu_1 = Niuniu.transform.GetChild(0);//普通牛
                    niuniu_2 = Niuniu.transform.GetChild(1);//犄角牛
                    niuniu = niuniu_1;//初始为普通牛
                    Niuniu.transform.position = new Vector3(j * interval, i * interval, 0) + mapRoot.transform.position;
                    Camera cam = Camera.main;//相机跟随
                    cam.AddComponent<CameraFollow>();
                    cam.GetComponent<CameraFollow>().niuniu = Niuniu.transform;
                    mapObj.AllBoundary[i, j] = InitBoundary(i, j, p);
                    //第一块地图起始点有下栅栏
                    if (map.num == 0)
                    {
                        ground = Resources.Load<GameObject>("Prefabs/栅栏下");
                        var boundary = Instantiate(ground, mapobject.transform);
                        boundary.transform.position = new Vector3(j * interval, -interval / 2 + i * interval, 0) + mapRoot.transform.position;
                        mapObj.AllBoundary[i, j][1] = boundary;
                    }
                }
                else if (p[i, j] == 3)
                {
                    ground = Resources.Load<GameObject>("Prefabs/一秒笼");
                    var cage1 = Instantiate(ground, mapobject.transform);
                    cage1.transform.position = new Vector3(j * interval, i * interval, 0) + mapRoot.transform.position;
                    cage1.name = "一秒笼" + i + j;
                    mapObj.Ground[i, j] = cage1;
                    mapObj.IsCage[i, j] = InitCage(i, j, p);
                    mapObj.AllBoundary[i, j] = InitBoundary(i, j, p);
                }
                else if (p[i, j] == 4)
                {
                    ground = Resources.Load<GameObject>("Prefabs/两秒笼");
                    var cage2 = Instantiate(ground, mapobject.transform);
                    cage2.transform.position = new Vector3(j * interval, i * interval, 0) + mapRoot.transform.position;
                    cage2.name = "两秒笼" + i + j;
                    mapObj.Ground[i, j] = cage2;
                    mapObj.IsCage[i, j] = InitCage(i, j, p);
                    mapObj.AllBoundary[i, j] = InitBoundary(i, j, p);
                }
                else if (p[i, j] == 5)
                {
                    ground = Resources.Load<GameObject>("Prefabs/三秒笼");
                    var cage3 = Instantiate(ground, mapobject.transform);
                    cage3.transform.position = new Vector3(j * interval, i * interval, 0) + mapRoot.transform.position;
                    cage3.name = "三秒笼" + i + j;
                    mapObj.Ground[i, j] = cage3;
                    mapObj.IsCage[i, j] = InitCage(i, j, p);
                    mapObj.AllBoundary[i, j] = InitBoundary(i, j, p);
                }
                else if (p[i, j] == 6)
                {
                    ground = Resources.Load<GameObject>("Prefabs/四秒笼");
                    var cage4 = Instantiate(ground, mapobject.transform);
                    cage4.transform.position = new Vector3(j * interval, i * interval, 0) + mapRoot.transform.position;
                    cage4.name = "四秒笼" + i + j;
                    mapObj.Ground[i, j] = cage4;
                    mapObj.IsCage[i, j] = InitCage(i, j, p);
                    mapObj.AllBoundary[i, j] = InitBoundary(i, j, p);
                }
                else if (p[i, j] == 7)
                {
                    ground = Resources.Load<GameObject>("Prefabs/五秒笼");
                    var cage5 = Instantiate(ground, mapobject.transform);
                    cage5.transform.position = new Vector3(j * interval, i * interval, 0) + mapRoot.transform.position;
                    cage5.name = "五秒笼" + i + j;
                    mapObj.Ground[i, j] = cage5;
                    mapObj.IsCage[i, j] = InitCage(i, j, p);
                    mapObj.AllBoundary[i, j] = InitBoundary(i, j, p);
                }
            }
        }
        return mapObj;
    }

    private void ReadtxtMap()
    {
        nandu1 = Resources.Load("endlessMap/nandu1") as TextAsset;
        nandu2 = Resources.Load("endlessMap/nandu2") as TextAsset;
        nandu3 = Resources.Load("endlessMap/nandu3") as TextAsset;
        nandu1str = nandu1.text.Split('/');
        nandu2str = nandu2.text.Split('/');
        nandu3str = nandu3.text.Split('/');
    }
    private void StartMap()
    {
        EndWindow = Resources.Load<GameObject>("Prefabs/EndWindow");
        EndWindow = Instantiate(EndWindow);
        EndWindow.SetActive(false);

        //NiuAudioManager = Resources.Load<GameObject>("Prefabs/AudioManager1");
        //NiuAudioManager = Instantiate(NiuAudioManager);
        //OtherAudioManager = Resources.Load<GameObject>("Prefabs/AudioManager2");
        //OtherAudioManager = Instantiate(OtherAudioManager);
        //OtherAudioManager_1 = Resources.Load<GameObject>("Prefabs/AudioManager3");
        //OtherAudioManager_1 = Instantiate(OtherAudioManager_1);
        //Gbgm = Resources.Load<GameObject>("Prefabs/Gbgm");
        //Gbgm = Instantiate(Gbgm);

        for (int i = 0; i < 4; i++)
        {
            GetOneMap(nandu1str[Random.Range(0, nandu1str.Length)]);
        }
    }

    private void GetOneMap(string mapT)
    {
        var oncemap = new Map(mapT, AllMap.Count);
        AllMap.Add(oncemap);
        var oncemapObj = InitEachMap(oncemap);
        AllObj.Add(oncemapObj);
        mapRoot.transform.position += new Vector3(0, oncemap.h * interval, 0);
    }
    List<GameObject> InitBoundary(int i, int j, int[,] p)
    {
        var Boundary = new List<GameObject> { null, null, null, null, null, null, null };//前四个正常栅栏上下左右，后两个分别为正侧面铁栅栏//最后一个
        if (j + 1 == p.GetLength(1) || p[i, j + 1] == 0)
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏右");
            var boundary = Instantiate(ground, mapobject.transform);
            boundary.transform.position = new Vector3(j * interval + interval / 2, i * interval, 0) + mapRoot.transform.position;
            Boundary[3] = boundary;
        }
        if (j == 0 || p[i, j - 1] == 0)
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏左");
            var boundary = Instantiate(ground, mapobject.transform);
            boundary.transform.position = new Vector3(j * interval - interval / 2, i * interval, 0) + mapRoot.transform.position;
            Boundary[2] = boundary;
        }
        if (p[i, j] == 10)//每段终点
        {
            ground = Resources.Load<GameObject>("Prefabs/正面铁栅栏");//暂代美术素材
            var boundary = Instantiate(ground, mapobject.transform);
            boundary.transform.position = new Vector3(j * interval - 0.13f, i * interval + 1.01f, 0) + mapRoot.transform.position;
            Boundary[6] = boundary;
        }
        else if (i + 1 == p.GetLength(0) || p[i + 1, j] == 0)
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏上");
            var boundary = Instantiate(ground, mapobject.transform);
            boundary.transform.position = new Vector3(j * interval, interval / 2 + i * interval, 0) + mapRoot.transform.position;
            Boundary[0] = boundary;
        }
        if (i == 0 && j == 4)//每段起点
        {

        }
        else if (i == 0 || p[i - 1, j] == 0)
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏下");
            var boundary = Instantiate(ground, mapobject.transform);
            boundary.transform.position = new Vector3(j * interval, -interval / 2 + i * interval, 0) + mapRoot.transform.position;
            Boundary[1] = boundary;
        }
        if (p[i, j] == 8 && i + 1 < p.GetLength(0) && p[i + 1, j] == 1)
        {
            ground = Resources.Load<GameObject>("Prefabs/正面铁栅栏");
            var boundary = Instantiate(ground, mapobject.transform);
            boundary.transform.position = new Vector3(j * interval - 0.13f, i * interval + 1.01f, 0) + mapRoot.transform.position;
            Boundary[4] = boundary;
        }
        if (p[i, j] == 8 && j + 1 < p.GetLength(1) && p[i, j + 1] == 1)
        {
            ground = Resources.Load<GameObject>("Prefabs/侧面铁栅栏");
            var boundary = Instantiate(ground, mapobject.transform);
            boundary.transform.position = new Vector3(j * interval + 1f, i * interval, 0) + mapRoot.transform.position;
            Boundary[5] = boundary;
        }
        return Boundary;
    }
    int InitCage(int i, int j, int[,] p)
    {
        int x = 0;
        if (p[i, j] == 3 || p[i, j] == 4 || p[i, j] == 5 || p[i, j] == 6 || p[i, j] == 7)
        {
            if (GameTime < p[i, j] - 2)
            {
                x = 3;
            }
            else if (GameTime > p[i, j] - 1)
            {
                x = 1;
            }
            else
            {
                x = 2;
            }
        }
        return x;
    }
    void DestroyHourglass(MapObj obj, int i, int j)
    {
        //Destroy(obj.Horn[i, j]);
    }
}
