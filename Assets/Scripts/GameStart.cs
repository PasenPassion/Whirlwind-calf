using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimeNum
{
    public static float time = 0;
}
public class GameStart : MonoBehaviour
{

    public EasyTransition.TransitionManager transitionManager;
    //地图从左上向右下生成，往右x越来越大，往下y越来越大
    public float interval = 0.5f;
    public int level;
    public static int MaxLevel = 1;
    public static int Playtimes = 0;
    public int mode;
    public float GameTime;
    //private GameObject mapAsset;
    private TextAsset maptxt;
    private char[,] mapT;
    private char[,] edsmap;
    //private int[,] map;
    private int w, h;
    private GameObject[,] Ground;
    private GameObject[,] Horn;
    //private GameObject[,,] BoundaryObj;
    public GameObject mapRoot;
    //MapData mapdata;
    private GameObject ground;
    private GameObject Niuniu;//存放两只牛的空物体，移动、景象和切换牛牛状态时用整个物体，调用动画时用子物体
    private Transform niuniu;//当前是哪种牛
    public bool IsFengNiu = false;
    private Transform niuniu_1;//普通牛
    private Transform niuniu_2;//犄角牛
    private GameObject txtNum;
    private GameObject ChooseGuanqia;
    private GameObject Intro;
    private GameObject EndWindow;
    private int playerX, playerY;//玩家位置
    private List<GameObject> Boundary;//1上2下3左4右，一个地图板块的总栅栏
    private List<GameObject>[,] AllBoundary;//总地图板块的总栅栏
    private int[,] IsCage;//1快2刚好3慢
    private float t = 0f;//当前时间
    private GameObject TextNumber;
    private float Speed = 0.2f;
    private bool GameEnd;
    //检测手指滑动判定滑动方向
    private Vector2 touchStartPosition;
    private Vector2 touchEndPosition;
    private Vector2 touchDirection;
    private Vector3 dest;
    private bool IsMove;
    private bool IsFacingRight = true;
    private bool playoneGameEnd = true;
    private bool playoneRun = true;
    private bool[,] playoneCage;
    private bool BeginTime = false;
    public int RunCount;
    private float EndDisplayDelay = 0;
    private bool EndDisplay = false;
    public enum Move
    {
        LEFT, RIGHT, UP, DOWN, NULL
    };
    Move Dir = Move.NULL;
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.PlayMusic("playbgm");
        MapInit();
    }

    void Update()
    {
        if (mapT == null)
            return;
        else
        {
            //GameObject bgm = GameObject.Find("bgm");
            //bgm.transform.GetChild(0).gameObject.SetActive(false);
            if (IsFengNiu)//切换牛牛状态
            {
                niuniu = niuniu_2;
            }
            else
                niuniu = niuniu_1;
            //烧脑模式不计算时间
            if (mode != 3)
            {
                if (BeginTime)
                    t += Time.deltaTime;//当前时间
                if (!GameEnd)
                    TimeNum.time = t;
                if (t > GameTime)
                    GameEnd = true;
            }
            else if (mode == 3)
            {
                if (0 == RunCount)
                    GameEnd = true;
            }

            //mapdata = mapAsset.GetComponent<MapData>();

            int grasssum = 0;
            //遍历地图更新笼子参数和草地剩余数量
            for (int i = 0; i < w; i++)
                for (int j = 0; j < h; j++)
                {
                    if (mapT[i, j] == '1')
                        grasssum += Ground[i, j].GetComponent<GrassEarth>().IsChange;
                    InitCage(i, j);
                    if (IsCage[i, j] == 3 && !GameEnd)
                    {
                        if (playerX == i && playerY == j)
                            GameEnd = true;
                        Ground[i, j].GetComponent<Animator>().SetBool("AutoCatch", true);
                        if (playoneCage[i, j])
                        {
                            //AudioManager2.Cage();
                            AudioManager.Instance.PlaySfx("cage");

                        }
                        playoneCage[i, j] = false;
                    }

                }
            if (grasssum == 0)
                GameEnd = true;


            if (!GameEnd)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    touchStartPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                }
                if (Input.GetMouseButtonUp(0))
                {
                    touchEndPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    touchDirection = (touchEndPosition - touchStartPosition).normalized;
                    playoneRun = true;
                    if (touchDirection.y < touchDirection.x && touchDirection.y > -touchDirection.x)
                    {
                        Dir = Move.RIGHT; if (!GameEnd) NiuMove();
                    }
                    else if (touchDirection.y > touchDirection.x && touchDirection.y < -touchDirection.x)
                    {
                        Dir = Move.LEFT; if (!GameEnd) NiuMove();
                    }
                    else if (touchDirection.x < touchDirection.y && touchDirection.x > -touchDirection.y)
                    {
                        Dir = Move.UP; if (!GameEnd) NiuMove();
                    }
                    else if (touchDirection.x > touchDirection.y && touchDirection.x < -touchDirection.y)
                    {
                        Dir = Move.DOWN; if (!GameEnd) NiuMove();
                    }
                    BeginTime = true;//开始计时
                }
            }

            if (IsMove)
            {
                //冲锋动画
                if (playoneRun && Niuniu.transform.position != dest)
                {
                    //AudioManager1.Run();
                    AudioManager.Instance.PlaySfx("run");
                    playoneRun = false;
                    if (mode == 3)
                        RunCount--;//烧脑模式移动扣步数
                }
                //Niuniu.transform.position = Vector3.MoveTowards(Niuniu.transform.position, dest, Time.deltaTime * Speed);
                Niuniu.transform.DOMove(dest, Speed);
                if (Niuniu.transform.position == dest)
                {
                    //撞击动画
                    //if(Dir == Move.UP)
                    niuniu.GetComponent<Animator>().SetBool("UpRun", false);
                    niuniu.GetComponent<Animator>().SetTrigger("UpStop");
                    niuniu.GetComponent<Animator>().SetBool("DownRun", false);
                    niuniu.GetComponent<Animator>().SetTrigger("DownStop");
                    niuniu.GetComponent<Animator>().SetBool("SideRun", false);
                    niuniu.GetComponent<Animator>().SetTrigger("SideStop");
                    //AnimatorStateInfo info = niuniu.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
                    //if ((info.normalizedTime > 0.95f) && info.IsName("背面撞击"))
                    //{
                    //    niuniu.GetComponent<Animator>().SetBool("UpStop", false);
                    //    niuniu.GetComponent<Animator>().SetBool("UpIdol", true);
                    //}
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
                    FailTimes.GetComponent<TextMeshProUGUI>().text = "你已经试了" + Playtimes + "次了";
                }
                if (grasssum == 0)
                {
                    //确保只播放一次胜利或失败音效
                    if (playoneGameEnd)
                    {
                        //AudioManager2.Win();
                        AudioManager.Instance.PlaySfx("win");
                        AudioManager.Instance.musicSource.Stop();
                        niuniu.GetComponent<Animator>().SetTrigger("Win");
                        Playtimes = 0;
                        if (mode == 1)
                        {
                            int scene = level + 1;
                            //当前记录的最高关卡
                            //有三个地方涉及存档，此处、主界面进入游戏时以及关卡选择
                            if (PlayerPrefs.HasKey("MaxLevel"))
                                MaxLevel = PlayerPrefs.GetInt("MaxLevel");
                            else
                                MaxLevel = 1;
                            if (scene > MaxLevel && MaxLevel < ChooseGuanQia.MaxGuanqiaCount)
                            {
                                //修正玩家玩到的最高关卡
                                PlayerPrefs.SetInt("MaxLevel", scene);
                                MaxLevel = scene;
                            }
                            else if (MaxLevel == ChooseGuanQia.MaxGuanqiaCount)
                            {
                                PlayerPrefs.SetInt("MaxLevel", MaxLevel);
                            }
                            if (level != ChooseGuanQia.MaxGuanqiaCount)
                                transitionManager.LoadScene(scene.ToString(), "Niuniu", 2.4f);
                            if (level == ChooseGuanQia.MaxGuanqiaCount)
                                transitionManager.LoadScene("主界面", "Niuniu", 2.4f);
                        }
                        else//其他模式只有样关
                            transitionManager.LoadScene("主界面", "Niuniu", 2.4f);
                    }

                    playoneGameEnd = false;
                }
                else
                {
                    if (playoneGameEnd)
                    {
                        //AudioManager2.Fail();
                        AudioManager.Instance.PlaySfx("fail");
                        AudioManager.Instance.musicSource.Stop();
                        niuniu.GetComponent<Animator>().SetTrigger("End");
                        Playtimes++;
                        EndDisplay = true;
                        playoneGameEnd = false;
                    }

                }
            }
        }

    }
    void Touch()
    {

        //触摸事件
        //if (!GameEnd)
        //{
        //    if (Input.touchCount > 0)
        //    {
        //        Touch touch = Input.GetTouch(0);
        //        if (touch.phase == TouchPhase.Began)
        //        {
        //            touchStartPosition = touch.position;
        //        }
        //        if (touch.phase == TouchPhase.Ended)
        //        {
        //            touchEndPosition = touch.position;
        //            touchDirection = (touchEndPosition - touchStartPosition).normalized;

        //            if (touchDirection.y < touchDirection.x && touchDirection.y > -touchDirection.x)
        //                Dir = Move.RIGHT;
        //            else if (touchDirection.y > touchDirection.x && touchDirection.y < -touchDirection.x)
        //                Dir = Move.LEFT;
        //            else if (touchDirection.x < touchDirection.y && touchDirection.x > -touchDirection.y)
        //                Dir = Move.UP;
        //            else if (touchDirection.x > touchDirection.y && touchDirection.x < -touchDirection.y)
        //                Dir = Move.DOWN;
        //        }
        //    }
        //}
    }
    //草地变土地动画
    void ChangeEarth(int i, int j)
    {
        if (mapT[i, j] == '1')
        {
            var grass = Ground[i, j].GetComponent<Animator>();
            grass.SetBool("ChangeEarth", true);
            grass.GetComponent<GrassEarth>().IsChange = 0;
        }
    }

    void MapInit()
    {
        //更新模式参数
        if (ChangeMode.GameMode == ChangeMode.Mode.classics)
        {
            mode = 1;
        }
        else if (ChangeMode.GameMode == ChangeMode.Mode.endless)
        {
            mode = 2;
        }
        else if (ChangeMode.GameMode == ChangeMode.Mode.brain)
        {
            mode = 3;
        }
        else if (ChangeMode.GameMode == ChangeMode.Mode.react)
        {
            mode = 4;
        }
        else if (ChangeMode.GameMode == ChangeMode.Mode.compete)
        {
            mode = 0;
        }
        if (mode == 1)
        {
            if (level == 1)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map01");*/
                GameTime = 1;
                maptxt = Resources.Load("maptxt/map01") as TextAsset; w = 9; h = 9;
            }
            else if (level == 2)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map02"); */
                GameTime = 2;
                maptxt = Resources.Load("maptxt/map02") as TextAsset; w = 9; h = 9;
            }
            else if (level == 3)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map03");*/
                GameTime = 3.5f;
                maptxt = Resources.Load("maptxt/map03") as TextAsset; w = 9; h = 9;
            }
            else if (level == 4)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map04");*/
                GameTime = 4f;
                maptxt = Resources.Load("maptxt/map04") as TextAsset; w = 9; h = 9;
            }
            else if (level == 5)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map05"); */
                GameTime = 3f;
                maptxt = Resources.Load("maptxt/map05") as TextAsset; w = 9; h = 9;
            }
            else if (level == 6)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map06"); */
                GameTime = 4f;
                maptxt = Resources.Load("maptxt/map06") as TextAsset; w = 9; h = 9;
            }
            else if (level == 7)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map07");*/
                GameTime = 4f;
                maptxt = Resources.Load("maptxt/map07") as TextAsset; w = 9; h = 9;
            }
            else if (level == 8)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map08"); */
                GameTime = 4.5f;
                maptxt = Resources.Load("maptxt/map08") as TextAsset; w = 9; h = 9;
            }
            else if (level == 9)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map09"); */
                GameTime = 4f;
                maptxt = Resources.Load("maptxt/map09") as TextAsset; w = 9; h = 9;
            }
            else if (level == 10)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map10"); */
                GameTime = 5.5f;
                maptxt = Resources.Load("maptxt/map10") as TextAsset; w = 9; h = 9;
            }
            else if (level == 11)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map11"); */
                GameTime = 5f;
                maptxt = Resources.Load("maptxt/map11") as TextAsset; w = 9; h = 9;
            }
            else if (level == 12)
            {
                /* mapAsset = Resources.Load<GameObject>("map/map12");*/
                GameTime = 5f;
                maptxt = Resources.Load("maptxt/map12") as TextAsset; w = 9; h = 9;
            }
            else if (level == 13)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map13"); */
                GameTime = 4f;
                maptxt = Resources.Load("maptxt/map13") as TextAsset; w = 9; h = 9;
            }
            else if (level == 14)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map14");*/
                GameTime = 5f;
                maptxt = Resources.Load("maptxt/map14") as TextAsset; w = 9; h = 9;
            }
        }
        else if (mode == 2)
        {
            //edsmap = RandomMap(9, 7, 5, 0);
            //edsmap[6, 4] = '2';
            //w = 7;
            //h = 9;
            //GameTime = 10f;
            //if (level == 1)
            //{ mapAsset = Resources.Load<GameObject>("map/map2_1"); GameTime = 5; }
        }
        else if (mode == 3)
        {
            if (level == 1)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map3_1");*/
                RunCount = 14;
                maptxt = Resources.Load("maptxt/map3_1") as TextAsset;
                w = 9; h = 9;
            }
            else if (level == 2)
            {
                /* mapAsset = Resources.Load<GameObject>("map/map3_2"); */
                RunCount = 8;
                maptxt = Resources.Load("maptxt/map3_2") as TextAsset;
                w = 9; h = 10;
            }
        }
        else if (mode == 4)
        {
            if (level == 1)
            {
                /*mapAsset = Resources.Load<GameObject>("map/map4_1");*/
                GameTime = 7;
                maptxt = Resources.Load("maptxt/map4_1") as TextAsset; w = 9; h = 9;
            }
        }


        //NiuAudioManager = Resources.Load<GameObject>("Prefabs/AudioManager1");
        //NiuAudioManager = Instantiate(NiuAudioManager);
        //OtherAudioManager = Resources.Load<GameObject>("Prefabs/AudioManager2");
        //OtherAudioManager = Instantiate(OtherAudioManager);
        //OtherAudioManager_1 = Resources.Load<GameObject>("Prefabs/AudioManager3");
        //OtherAudioManager_1 = Instantiate(OtherAudioManager_1);
        //Gbgm = Resources.Load<GameObject>("Prefabs/Gbgm");
        //Gbgm = Instantiate(Gbgm);
        ChooseGuanqia = Resources.Load<GameObject>("Prefabs/ChooseGuanqia");
        ChooseGuanqia = Instantiate(ChooseGuanqia);
        ChooseGuanqia.GetComponent<ChooseGuanQia>().gameStart = this.gameObject;
        ChooseGuanqia.SetActive(false);

        if (mode == 1)
        {
            //经典模式才有关卡选择
            //ChooseGuanqia = Resources.Load<GameObject>("Prefabs/ChooseGuanqia");
            //ChooseGuanqia = Instantiate(ChooseGuanqia);
            if (level >= 4)
            {
                Intro = Resources.Load<GameObject>("Prefabs/Intro");
                Intro = Instantiate(Intro);
                if (level == 4 || level == 12)
                    Intro.SetActive(true);
                if (level >= 4 && level < 12)
                    Intro.transform.GetChild(0).GetChild(0).GetChild(1).gameObject.SetActive(true);//cage
                else if (level >= 12)
                {
                    Intro.transform.GetChild(0).GetChild(0).GetChild(2).gameObject.SetActive(true);//切换Button
                    Intro.transform.GetChild(0).GetChild(0).GetChild(0).gameObject.SetActive(true);//horn
                }
            }
        }
        else//其他模式教程默认存在
        {
            Intro = Resources.Load<GameObject>("Prefabs/Intro");
            Intro = Instantiate(Intro);
            Intro.transform.GetChild(0).GetChild(0).GetChild(2).gameObject.SetActive(true);//切换Button
            Intro.transform.GetChild(0).GetChild(0).GetChild(0).gameObject.SetActive(true);//horn
        }
        //倒计时
        if (mode != 3)
        {
            TextNumber = Resources.Load<GameObject>("Prefabs/TextNum");
            txtNum = Instantiate(TextNumber);
            txtNum.transform.position = new Vector3(0, 1.5f, 0);
            txtNum.GetComponent<TextNum>().GameTime = GameTime;
        }
        //失败弹窗
        EndWindow = Resources.Load<GameObject>("Prefabs/EndWindow");
        EndWindow = Instantiate(EndWindow);
        EndWindow.SetActive(false);

        //文本载入地图

        AllBoundary = new List<GameObject>[w, h];
        IsCage = new int[w, h];
        playoneCage = new bool[w, h];
        Ground = new GameObject[w, h];
        Horn = new GameObject[w, h];
        mapT = new char[w, h];
        if (mode == 2)
        {
            for (int i = 0; i < w; i++)
            {
                for (int j = 0; j < h; j++)
                {
                    mapT[i, j] = edsmap[j, i];
                }
            }
        }
        else
        {
            string[] mapT0 = maptxt.text.Split('\n');
            for (int i = 0; i < w; i++)
            {
                for (int j = 0; j < h; j++)
                {
                    mapT[i, j] = mapT0[j][i];
                }
            }
        }
        for (int i = 0; i < w; i++)
        {
            for (int j = 0; j < h; j++)
            {
                AllBoundary[i, j] = new List<GameObject> { };
                playoneCage[i, j] = true;
                if (mapT[i, j] == '1' || mapT[i, j] == '9' || mapT[i, j] == '8')
                {
                    if (mapT[i, j] == '9')
                    {
                        ground = Resources.Load<GameObject>("Prefabs/铁牛角");
                        var horn = Instantiate(ground, mapRoot.transform);
                        horn.transform.position = new Vector3(i * interval, -j * interval - 0.17f, 0) + mapRoot.transform.position;
                        horn.name = "铁牛角" + i + j;
                        Horn[i, j] = horn;
                    }
                    ground = Resources.Load<GameObject>("Prefabs/草地");
                    var grass = Instantiate(ground, mapRoot.transform);
                    grass.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
                    grass.name = "草地" + i + j;
                    Ground[i, j] = grass;
                    InitBoundary(i, j);
                }
                else if (mapT[i, j] == '2')
                {
                    playerX = i; playerY = j;
                    ground = Resources.Load<GameObject>("Prefabs/出生地");
                    var earth = Instantiate(ground, mapRoot.transform);
                    earth.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
                    earth.name = "土地" + i + j;
                    Ground[i, j] = earth;
                    Niuniu = Resources.Load<GameObject>("Prefabs/牛牛");
                    Niuniu = Instantiate(Niuniu, mapRoot.transform);
                    Niuniu.name = "Niuniu";
                    niuniu_1 = Niuniu.transform.GetChild(0);//普通牛
                    niuniu_2 = Niuniu.transform.GetChild(1);//犄角牛
                    niuniu = niuniu_1;//初始为普通牛
                    Niuniu.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
                    InitBoundary(i, j);
                }
                else if (mapT[i, j] == '3')
                {
                    ground = Resources.Load<GameObject>("Prefabs/一秒笼");
                    var cage1 = Instantiate(ground, mapRoot.transform);
                    cage1.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
                    cage1.name = "一秒笼" + i + j;
                    Ground[i, j] = cage1;
                    InitCage(i, j);
                    InitBoundary(i, j);
                }
                else if (mapT[i, j] == '4')
                {
                    ground = Resources.Load<GameObject>("Prefabs/两秒笼");
                    var cage2 = Instantiate(ground, mapRoot.transform);
                    cage2.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
                    cage2.name = "两秒笼" + i + j;
                    Ground[i, j] = cage2;
                    InitCage(i, j);
                    InitBoundary(i, j);
                }
                else if (mapT[i, j] == '5')
                {
                    ground = Resources.Load<GameObject>("Prefabs/三秒笼");
                    var cage3 = Instantiate(ground, mapRoot.transform);
                    cage3.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
                    cage3.name = "三秒笼" + i + j;
                    Ground[i, j] = cage3;
                    InitCage(i, j);
                    InitBoundary(i, j);
                }
                else if (mapT[i, j] == '6')
                {
                    ground = Resources.Load<GameObject>("Prefabs/四秒笼");
                    var cage4 = Instantiate(ground, mapRoot.transform);
                    cage4.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
                    cage4.name = "四秒笼" + i + j;
                    Ground[i, j] = cage4;
                    InitCage(i, j);
                    InitBoundary(i, j);
                }
                else if (mapT[i, j] == '7')
                {
                    ground = Resources.Load<GameObject>("Prefabs/五秒笼");
                    var cage5 = Instantiate(ground, mapRoot.transform);
                    cage5.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
                    cage5.name = "五秒笼" + i + j;
                    Ground[i, j] = cage5;
                    InitCage(i, j);
                    InitBoundary(i, j);
                }

            }
        }

        #region 原先的初始化代码
        //var mapdata = mapAsset.GetComponent<MapData>();
        //mapdata.load();
        //map = mapdata.map;
        //AllBoundary = new List<GameObject>[mapdata.w, mapdata.h];
        //IsCage = new int[mapdata.w, mapdata.h];
        //playoneCage = new bool[mapdata.w, mapdata.h];
        //Ground = new GameObject[mapdata.w, mapdata.h];
        //Horn = new GameObject[mapdata.w, mapdata.h];
        //for (int i = 0; i < mapdata.w; i++)
        //    for (int j = 0; j < mapdata.h; j++)
        //    {
        //        AllBoundary[i, j] = new List<GameObject> { };
        //        playoneCage[i, j] = true;
        //        if (map[i, j] == 1||map[i,j]==9||map[i,j]==8)
        //        {
        //            if(map[i,j]==9)
        //            {
        //                ground = Resources.Load<GameObject>("Prefabs/铁牛角");
        //                var horn= Instantiate(ground, mapRoot.transform);
        //                horn.transform.position = new Vector3(i * interval, -j * interval-0.17f, 0) + mapRoot.transform.position;
        //                horn.name = "铁牛角" + i + j;
        //                Horn[i, j] = horn;
        //            }
        //            ground = Resources.Load<GameObject>("Prefabs/草地");
        //            var grass = Instantiate(ground, mapRoot.transform);
        //            grass.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
        //            grass.name = "草地" + i + j;
        //            Ground[i, j] = grass;
        //            InitBoundary(i, j);
        //        }
        //        else if (map[i, j] == 2)
        //        {
        //            playerX = i; playerY = j;
        //            ground = Resources.Load<GameObject>("Prefabs/出生地");
        //            var earth = Instantiate(ground, mapRoot.transform);
        //            earth.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
        //            earth.name = "土地" + i + j;
        //            Ground[i, j] = earth;
        //            Niuniu = Resources.Load<GameObject>("Prefabs/牛牛");
        //            Niuniu=Instantiate(Niuniu,mapRoot.transform);
        //            Niuniu.name = "Niuniu";
        //            niuniu_1 = Niuniu.transform.GetChild(0);//普通牛
        //            niuniu_2 = Niuniu.transform.GetChild(1);//犄角牛
        //            niuniu = niuniu_1;//初始为普通牛
        //            Niuniu.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
        //            InitBoundary(i, j);
        //        }
        //        else if (map[i, j] == 3)
        //        {
        //            ground = Resources.Load<GameObject>("Prefabs/一秒笼");
        //            var cage1 = Instantiate(ground, mapRoot.transform);
        //            cage1.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
        //            cage1.name = "一秒笼" + i + j;
        //            Ground[i, j] = cage1;
        //            InitCage(i, j);
        //            InitBoundary(i, j);
        //        }
        //        else if (map[i, j] == 4)
        //        {
        //            ground = Resources.Load<GameObject>("Prefabs/两秒笼");
        //            var cage2 = Instantiate(ground, mapRoot.transform);
        //            cage2.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
        //            cage2.name = "两秒笼" + i + j;
        //            Ground[i, j] = cage2;
        //            InitCage(i, j);
        //            InitBoundary(i, j);
        //        }
        //        else if (map[i, j] == 5)
        //        {
        //            ground = Resources.Load<GameObject>("Prefabs/三秒笼");
        //            var cage3 = Instantiate(ground, mapRoot.transform);
        //            cage3.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
        //            cage3.name = "三秒笼" + i + j;
        //            Ground[i, j] = cage3;
        //            InitCage(i, j);
        //            InitBoundary(i, j);
        //        }
        //        else if (map[i, j] == 6)
        //        {
        //            ground = Resources.Load<GameObject>("Prefabs/四秒笼");
        //            var cage4 = Instantiate(ground, mapRoot.transform);
        //            cage4.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
        //            cage4.name = "四秒笼" + i + j;
        //            Ground[i, j] = cage4;
        //            InitCage(i, j);
        //            InitBoundary(i, j);
        //        }
        //        else if (map[i, j] == 7)
        //        {
        //            ground = Resources.Load<GameObject>("Prefabs/五秒笼");
        //            var cage5 = Instantiate(ground, mapRoot.transform);
        //            cage5.transform.position = new Vector3(i * interval, -j * interval, 0) + mapRoot.transform.position;
        //            cage5.name = "五秒笼" + i + j;
        //            Ground[i, j] = cage5;
        //            InitCage(i, j);
        //            InitBoundary(i, j);
        //        }
        //    }
        #endregion
    }
    void NiuMove()
    {
        if (Dir == Move.UP)
        {
            //牛牛动画
            niuniu.GetComponent<Animator>().SetBool("UpRun", true);
            Dir = Move.NULL;
            int i = playerX;//不变的那一轴
            int j = playerY;
            InitCage(i, j);

            for (; !AllBoundary[i, j][0] && !AllBoundary[i, j][4] && IsCage[i, j] != 1 && IsCage[i, j] != 3; j--)
            {
                if (IsCage[i, j] == 2 && (playerX != i || playerY != j))
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");
                }
                if (mapT[i, j] == '9')
                {
                    mapT[i, j] = '1';
                    IsFengNiu = true;
                    Horn[i, j].GetComponent<Animator>().SetTrigger("up");DestroyHorn(i,j);
                }
                ChangeEarth(i, j);
            }
            if (AllBoundary[i, j][0])
            {
                //笼子、铁牛角可能是路径的最后一格
                if (IsCage[i, j] == 2)
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");

                }
                if (mapT[i, j] == '9')
                {
                    mapT[i, j] = '1';
                    IsFengNiu = true;
                    Horn[i, j].GetComponent<Animator>().SetTrigger("up");DestroyHorn(i,j);
                }
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                ChangeEarth(i, j);
                //BoundaryObj[i, j, 0].GetComponent<Animator>().SetTrigger("Hit");
                AllBoundary[i, j][0].GetComponent<Animator>().SetTrigger("Hit");
                //AudioManager1.Collide();
                
                //撞击栅栏动画

            }
            if (AllBoundary[i, j][4])
            {//往上能冲撞到正面铁栅栏所在格
                mapT[i, j] = '1';
                AllBoundary[i, j][4].GetComponent<SpriteRenderer>().sortingOrder = 4;
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                ChangeEarth(i, j);
                if (IsFengNiu)
                {
                    IsFengNiu = false;
                    AllBoundary[i, j][4].GetComponent<Animator>().SetTrigger("BreakThrough");
                    AllBoundary[i, j][4] = null;
                    Dir = Move.UP;
                    if (!GameEnd)
                        NiuMove();
                }
            }
            if (IsCage[i, j] == 1)
            {
                GameEnd = true;
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                Ground[i, j].GetComponent<Animator>().SetTrigger("Catch");
                niuniu.GetComponent<Animator>().SetTrigger("End");
                //AudioManager2.Cage();
                AudioManager.Instance.PlaySfx("cage");
                //笼子抓住动画
            }
            if (IsCage[i, j] == 3)
            {
                GameEnd = true;
                dest = new Vector3(interval * i, -interval * (j + 1), 0) + mapRoot.transform.position;
                //超过时间后只能冲撞到上一格
                playerX = i; playerY = j + 1;
                IsMove = true;
                niuniu.GetComponent<Animator>().SetTrigger("End");
                Ground[i, j].GetComponent<Animator>().SetTrigger("Hit");
                //AudioManager1.Collide();
                
                //撞笼子动画

            }
        }
        else if (Dir == Move.DOWN)
        {
            //牛牛动画
            niuniu.GetComponent<Animator>().SetBool("DownRun", true);
            Dir = Move.NULL;
            int i = playerX;//不变的那一轴
            int j = playerY;
            InitCage(i, j);
            for (; !AllBoundary[i, j][1] && !AllBoundary[i, j][4] && IsCage[i, j] != 1 && IsCage[i, j] != 3; j++)
            {
                if (IsCage[i, j] == 2 && (playerX != i || playerY != j))
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");

                }
                if (mapT[i, j] == '9')
                {
                    mapT[i, j] = '1';
                    IsFengNiu = true;
                    Horn[i, j].GetComponent<Animator>().SetTrigger("up");DestroyHorn(i,j);
                }
                ChangeEarth(i, j);
            }
            if (AllBoundary[i, j][1])
            {
                //笼子可能是路径的最后一格
                if (IsCage[i, j] == 2)
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");

                }
                if (mapT[i, j] == '9')
                {
                    mapT[i, j] = '1';
                    IsFengNiu = true;
                    Horn[i, j].GetComponent<Animator>().SetTrigger("up");DestroyHorn(i,j);
                }
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                ChangeEarth(i, j);
                //BoundaryObj[i, j, 1].GetComponent<Animator>().SetTrigger("Hit");
                AllBoundary[i, j][1].GetComponent<Animator>().SetTrigger("Hit");
                //AudioManager1.Collide();
                
                //撞击栅栏动画
            }
            if (AllBoundary[i, j][4])
            {//普通牛向下跑只能冲撞到正面栅栏门所在的上一格，犄角牛能一路穿到底
                if (niuniu == niuniu_2)
                    mapT[i, j] = '1';
                AllBoundary[i, j][4].GetComponent<SpriteRenderer>().sortingOrder = 4;
                dest = new Vector3(interval * i, -interval * (j - 1), 0) + mapRoot.transform.position;
                playerX = i; playerY = j - 1;
                IsMove = true;
                ChangeEarth(i, j);
                if (IsFengNiu)
                {
                    IsFengNiu = false;
                    AllBoundary[i, j][4].GetComponent<Animator>().SetTrigger("BreakThrough");
                    AllBoundary[i, j][4] = null;
                    Dir = Move.DOWN;
                    if (!GameEnd)
                        NiuMove();
                }
            }
            if (IsCage[i, j] == 1)
            {
                GameEnd = true;
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                Ground[i, j].GetComponent<Animator>().SetTrigger("Catch");
                niuniu.GetComponent<Animator>().SetTrigger("End");
                //AudioManager2.Cage();
                AudioManager.Instance.PlaySfx("cage");
                //笼子抓住动画
            }
            if (IsCage[i, j] == 3)
            {
                GameEnd = true;
                dest = new Vector3(interval * i, -interval * (j - 1), 0) + mapRoot.transform.position;
                //超过时间后只能冲撞到上一格
                playerX = i; playerY = j - 1;
                IsMove = true;
                niuniu.GetComponent<Animator>().SetTrigger("End");
                Ground[i, j].GetComponent<Animator>().SetTrigger("Hit");
                //AudioManager1.Collide();
                
                //撞笼子动画

            }
        }
        else if (Dir == Move.LEFT)
        {
            if (IsFacingRight)
            {
                //transform.Rotate(Vector3);也可以，这个方法是旋转了多少度，要镜像变的是y
                Niuniu.transform.Rotate(new Vector3(0, 180, 0));
                //transform.Rotation=Quaternion.Euler(Vector3);这个方法是转到指定度数
                //缩放的方式来镜像(变的是scaleX)
                //Vector3 localScale = niuniu.transform.localScale;
                //localScale.x *= -1f;
                //Niuniu.transform.localScale = localScale;
                IsFacingRight = false;
            }
            //牛牛动画
            niuniu.GetComponent<Animator>().SetBool("SideRun", true);
            Dir = Move.NULL;
            int i = playerX;
            int j = playerY;//不变的那一轴
            InitCage(i, j);
            for (; !AllBoundary[i, j][2] && !AllBoundary[i, j][5] && IsCage[i, j] != 1 && IsCage[i, j] != 3; i--)
            {
                if (IsCage[i, j] == 2 && (playerX != i || playerY != j))
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");

                }
                if (mapT[i, j] == '9')
                {
                    mapT[i, j] = '1';
                    IsFengNiu = true;
                    Horn[i, j].GetComponent<Animator>().SetTrigger("up");DestroyHorn(i,j);
                }
                ChangeEarth(i, j);
            }
            if (AllBoundary[i, j][2])
            {
                //笼子可能是路径的最后一格
                if (IsCage[i, j] == 2)
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");

                }
                if (mapT[i, j] == '9')
                {
                    mapT[i, j] = '1';
                    IsFengNiu = true;
                    Horn[i, j].GetComponent<Animator>().SetTrigger("up");DestroyHorn(i,j);
                }
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                ChangeEarth(i, j);
                //BoundaryObj[i, j, 2].GetComponent<Animator>().SetTrigger("Hit");
                AllBoundary[i, j][2].GetComponent<Animator>().SetTrigger("Hit");
                //AudioManager1.Collide();
                
                //撞击栅栏动画

            }
            if (AllBoundary[i, j][5])
            {//往左能冲撞到侧面铁栅栏所在格的上一格,犄角牛能穿到底
                if (niuniu == niuniu_2)
                    mapT[i, j] = '1';
                AllBoundary[i, j][5].GetComponent<SpriteRenderer>().sortingOrder = 1;
                dest = new Vector3(interval * (i + 1), -interval * j, 0) + mapRoot.transform.position;
                playerX = i + 1; playerY = j;
                IsMove = true;
                ChangeEarth(i, j);
                if (IsFengNiu)
                {
                    IsFengNiu = false;
                    AllBoundary[i, j][5].GetComponent<Animator>().SetTrigger("BreakThrough");
                    AllBoundary[i, j][5] = null;
                    Dir = Move.LEFT;
                    if (!GameEnd)
                        NiuMove();
                }
            }
            if (IsCage[i, j] == 1)
            {
                GameEnd = true;
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                Ground[i, j].GetComponent<Animator>().SetTrigger("Catch");
                niuniu.GetComponent<Animator>().SetTrigger("End");
                //AudioManager2.Cage();
                AudioManager.Instance.PlaySfx("cage");
                //笼子抓住动画
            }
            if (IsCage[i, j] == 3)
            {
                GameEnd = true;
                dest = new Vector3(interval * (i + 1), -interval * j, 0) + mapRoot.transform.position;
                //超过时间后只能冲撞到上一格
                playerX = i + 1; playerY = j;
                IsMove = true;
                niuniu.GetComponent<Animator>().SetTrigger("End");
                Ground[i, j].GetComponent<Animator>().SetTrigger("Hit");
                //AudioManager1.Collide();
                
                //撞笼子动画

            }
        }
        else if (Dir == Move.RIGHT)
        {
            if (!IsFacingRight)
            {
                Niuniu.transform.Rotate(new Vector3(0, 180, 0));
                //    Vector3 localScale = niuniu.transform.localScale;
                //    localScale.x *= -1f;
                //    Niuniu.transform.localScale = localScale;
                IsFacingRight = true;
            }
            //牛牛动画
            niuniu.GetComponent<Animator>().SetBool("SideRun", true);
            Dir = Move.NULL;
            int i = playerX;
            int j = playerY;//不变的那一轴
            InitCage(i, j);
            for (; !AllBoundary[i, j][3] && !AllBoundary[i, j][5] && IsCage[i, j] != 1 && IsCage[i, j] != 3; i++)
            {
                if (IsCage[i, j] == 2 && (playerX != i || playerY != j))
                //顺利通过笼子格触发音效，从笼子格开始移动不会触发音效
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");

                }
                if (mapT[i, j] == '9')
                {
                    mapT[i, j] = '1';
                    IsFengNiu = true;
                    Horn[i, j].GetComponent<Animator>().SetTrigger("up");DestroyHorn(i,j);
                }
                ChangeEarth(i, j);
            }
            if (AllBoundary[i, j][3])
            {
                //笼子可能是路径的最后一格
                if (IsCage[i, j] == 2)
                {
                    //AudioManager3.WinThrough();
                    AudioManager.Instance.PlaySfx("winthrough");

                }
                if (mapT[i, j] == '9')
                {
                    mapT[i, j] = '1';
                    IsFengNiu = true;
                    Horn[i, j].GetComponent<Animator>().SetTrigger("up");DestroyHorn(i,j);
                }
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                ChangeEarth(i, j);
                //BoundaryObj[i, j, 3].GetComponent<Animator>().SetTrigger("Hit");
                AllBoundary[i, j][3].GetComponent<Animator>().SetTrigger("Hit");
                //AudioManager1.Collide();
                
                //撞击栅栏动画

            }
            if (AllBoundary[i, j][5])
            {//往右能冲撞到侧面铁栅栏所在格
                mapT[i, j] = '1';
                AllBoundary[i, j][5].GetComponent<SpriteRenderer>().sortingOrder = 4;
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                ChangeEarth(i, j);
                if (IsFengNiu)
                {
                    IsFengNiu = false;
                    AllBoundary[i, j][5].GetComponent<Animator>().SetTrigger("BreakThrough");
                    AllBoundary[i, j][5] = null;
                    Dir = Move.RIGHT;
                    if (!GameEnd)
                        NiuMove();
                }
            }
            if (IsCage[i, j] == 1)
            {
                GameEnd = true;
                dest = new Vector3(interval * i, -interval * j, 0) + mapRoot.transform.position;
                playerX = i; playerY = j;
                IsMove = true;
                Ground[i, j].GetComponent<Animator>().SetTrigger("Catch");
                niuniu.GetComponent<Animator>().SetTrigger("End");
                //AudioManager2.Cage();
                AudioManager.Instance.PlaySfx("cage");
                //笼子抓住动画
            }
            if (IsCage[i, j] == 3)
            {
                GameEnd = true;
                dest = new Vector3(interval * (i - 1), -interval * j, 0) + mapRoot.transform.position;
                //超过时间后只能冲撞到上一格
                playerX = i - 1; playerY = j;
                IsMove = true;
                niuniu.GetComponent<Animator>().SetTrigger("End");
                Ground[i, j].GetComponent<Animator>().SetTrigger("Hit");
                //AudioManager1.Collide();
                
                //撞笼子动画

            }
        }
    }
    void InitBoundary(int i, int j)
    {
        //var mapdata = mapAsset.GetComponent<MapData>();
        Boundary = new List<GameObject> { null, null, null, null, null, null };//前四个正常栅栏上下左右，后两个分别为正侧面铁栅栏
        if (i + 1 == w)
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏右");
            var boundary = Instantiate(ground, mapRoot.transform);
            boundary.transform.position = new Vector3(i * interval + interval / 2, -j * interval, 0) + mapRoot.transform.position;
            Boundary[3] = boundary;
            //BoundaryObj[i, j, 3] = boundary;
        }
        else if (mapT[i + 1, j] == '0')
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏右");
            var boundary = Instantiate(ground, mapRoot.transform);
            boundary.transform.position = new Vector3(i * interval + interval / 2, -j * interval, 0) + mapRoot.transform.position;
            Boundary[3] = boundary;
            //BoundaryObj[i, j, 3] = boundary;
        }
        if (i == 0)
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏左");
            var boundary = Instantiate(ground, mapRoot.transform);
            boundary.transform.position = new Vector3(i * interval - interval / 2, -j * interval, 0) + mapRoot.transform.position;
            Boundary[2] = boundary;
            //BoundaryObj[i, j, 2] = boundary;
        }
        else if (mapT[i - 1, j] == '0')
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏左");
            var boundary = Instantiate(ground, mapRoot.transform);
            boundary.transform.position = new Vector3(i * interval - interval / 2, -j * interval, 0) + mapRoot.transform.position;
            Boundary[2] = boundary;
            //BoundaryObj[i, j, 2] = boundary;
        }
        if (j == 0)
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏上");
            var boundary = Instantiate(ground, mapRoot.transform);
            boundary.transform.position = new Vector3(i * interval, interval / 2 - j * interval, 0) + mapRoot.transform.position;
            Boundary[0] = boundary;
            //BoundaryObj[i, j, 0] = boundary;
        }
        else if (mapT[i, j - 1] == '0')
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏上");
            var boundary = Instantiate(ground, mapRoot.transform);
            boundary.transform.position = new Vector3(i * interval, interval / 2 - j * interval, 0) + mapRoot.transform.position;
            Boundary[0] = boundary;
            //BoundaryObj[i, j, 0] = boundary;
        }
        if (j + 1 == h)
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏下");
            var boundary = Instantiate(ground, mapRoot.transform);
            boundary.transform.position = new Vector3(i * interval, -interval / 2 - j * interval, 0) + mapRoot.transform.position;
            Boundary[1] = boundary;
            //BoundaryObj[i, j, 1] = boundary;
        }
        else if (mapT[i, j + 1] == '0')
        {
            ground = Resources.Load<GameObject>("Prefabs/栅栏下");
            var boundary = Instantiate(ground, mapRoot.transform);
            boundary.transform.position = new Vector3(i * interval, -interval / 2 - j * interval, 0) + mapRoot.transform.position;
            Boundary[1] = boundary;
            //BoundaryObj[i, j, 1] = boundary;
        }
        //侧面铁栅栏默认生成在该格右边，正面铁栅栏默认生成在该格上边
        if (mapT[i, j] == '8' && j - 1 >= 0)
        {
            if (mapT[i, j - 1] == '1')
            {
                ground = Resources.Load<GameObject>("Prefabs/正面铁栅栏");
                var boundary = Instantiate(ground, mapRoot.transform);
                boundary.transform.position = new Vector3(i * interval - 0.13f, -j * interval + 1.01f, 0) + mapRoot.transform.position;
                Boundary[4] = boundary;
                //BoundaryObj[i, j, 3] = boundary;
            }
        }
        if (mapT[i, j] == '8' && i + 1 < w)
        {
            if (mapT[i + 1, j] == '1')
            {
                ground = Resources.Load<GameObject>("Prefabs/侧面铁栅栏");
                var boundary = Instantiate(ground, mapRoot.transform);
                boundary.transform.position = new Vector3(i * interval + 1f, -j * interval, 0) + mapRoot.transform.position;
                Boundary[5] = boundary;
                //BoundaryObj[i, j, 3] = boundary;
            }
        }
        AllBoundary[i, j] = Boundary;
    }
    void InitCage(int i, int j)
    {

        if (mapT[i, j] == '3' || mapT[i, j] == '4' || mapT[i, j] == '5' || mapT[i, j] == '6' || mapT[i, j] == '7')
        {
            if (t > GameTime - (mapT[i, j] - '0') + 2)//超时
            {
                IsCage[i, j] = 3;
                return;
            }
            else if (t <= GameTime - (mapT[i, j] - '0') + 1)//早于规定时间
            {
                IsCage[i, j] = 1;
                return;
            }
            else//刚好
            {
                IsCage[i, j] = 2;
                if (level == 4)
                    Ground[i, j].GetComponent<Animator>().SetBool("passible", true);
                if (GameEnd)
                    Ground[i, j].GetComponent<Animator>().SetBool("passible", false);
                return;
            }
        }
    }
    public void DisplayChooseGuanqia()
    {
        AudioManager.Instance.PlaySfx("icon");
        gameObject.SetActive(false);
        ChooseGuanqia.SetActive(true);
        ChooseGuanqia.GetComponent<Animator>().Play("appear");
    }
    public void DisplayIntro()
    {
        Intro.SetActive(true);
        Intro.transform.GetChild(0).GetChild(0).GetComponent<Animator>().Play("appear");
    }
    void DestroyHorn(int i,int j)
    {
        //Destroy(Horn[i, j]);
    }
}

