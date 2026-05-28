using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    public Image img_HP;
    public Text txt_HP;
    public Text txt_Wave;
    public Text txt_Money;
    public Button btn_Quit;
    
    //hp条的初始宽 可以在外部控制其宽度
    public float hpW = 500;
    
    //建造防御塔组合控件的父对象 主要用于控制显隐
    public Transform botTrans;
    //管理建造防御塔复合控件
    public List<TowerBtn> towerBtns = new List<TowerBtn>();
    
    //当前进入和选中的造塔点
    private TowerPoint nowSelTowerPoint;
    //用来标识 是否检测 造塔输入的
    private bool checkInput;
    
    protected override void Init()
    {
        btn_Quit.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<GamePanel>();
            SceneManager.LoadScene("BeginScene");
        });
        
        //正常情况下隐藏建造防御塔的UI
        botTrans.gameObject.SetActive(false);
        
        //隐藏并锁定鼠标
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    /// <summary>
    /// 更新安全区域血量的方法
    /// </summary>
    /// <param name="hp">当前血量</param>
    /// <param name="maxHP">最大血量</param>
    public void UpdateTowerHp(int hp, int maxHP)
    {
        txt_HP.text = hp + "/" + maxHP;
        //更新血条长度
        (img_HP.transform as RectTransform).sizeDelta = new Vector2((float)hp/maxHP*hpW, 45);
    }

    /// <summary>
    /// 更新波次的方法
    /// </summary>
    /// <param name="nowWave">现在波次</param>
    /// <param name="maxWave">最大波次</param>
    public void UpdateWaveNum(int nowWave, int maxWave)
    {
        txt_Wave.text = nowWave + "/" + maxWave;
    }

    /// <summary>
    /// 更新金币数量
    /// </summary>
    /// <param name="money"></param>
    public void UpdateMoney(int money)
    {
        txt_Money.text = money.ToString();
    }

    /// <summary>
    /// 更新当前选中的造塔点 界面的一些变化
    /// </summary>
    public void UpdateSelTower(TowerPoint point)
    {
        //根据造塔点的信息 决定 界面上显示的内容
        nowSelTowerPoint = point;
        //如果传入数据为空
        if (nowSelTowerPoint == null)
        {
            
            checkInput = false;
            //隐藏下方造塔按钮
            botTrans.gameObject.SetActive(false);
        }
        else
        { 
            checkInput = true;
            //显示下方造塔按钮
            botTrans.gameObject.SetActive(true);
            //如果没有造过塔
            if (nowSelTowerPoint.nowTowerInfo == null)
            {
                for (int i = 0; i < towerBtns.Count; i++)
                {
                    towerBtns[i].gameObject.SetActive(true);
                    towerBtns[i].InitInfo(nowSelTowerPoint.chooseIDs[i],"数字键"+(i+1));
                }
            }
            //如果造过塔
            else
            {
                for (int i = 0; i < towerBtns.Count; i++)
                {
                    towerBtns[i].gameObject.SetActive(false);
                }
                towerBtns[1].gameObject.SetActive(true);
                towerBtns[1].InitInfo(nowSelTowerPoint.nowTowerInfo.nextLev,"空格键");
            }
        }
    }

    protected override void Update()
    {
        base.Update();
        
        //主要用于 造塔点 键盘输入造塔
        if(!checkInput)
            return;
        
        //若未造塔 检测数字键1 2 3 去建造
        if (nowSelTowerPoint.nowTowerInfo == null)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                nowSelTowerPoint.CreatTower(nowSelTowerPoint.chooseIDs[0]);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                nowSelTowerPoint.CreatTower(nowSelTowerPoint.chooseIDs[1]);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                nowSelTowerPoint.CreatTower(nowSelTowerPoint.chooseIDs[2]);
            }
        }
        //造过塔 检测空格键 升级
        else
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                nowSelTowerPoint.CreatTower(nowSelTowerPoint.nowTowerInfo.nextLev);
            }
        }
    }
}