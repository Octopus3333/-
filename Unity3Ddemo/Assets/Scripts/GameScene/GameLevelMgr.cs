using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLevelMgr 
{
    private static GameLevelMgr instanc = new GameLevelMgr();
    public static GameLevelMgr Instance => instanc;

    public PlayerObject player;
    
    //所有出怪点
    private List<MonsterPoint> points = new List<MonsterPoint>();
    
    //记录还有多少波怪物
    private int nowWaveNum = 0;
    //记录一共有多少波怪物
    private int maxWaveNum = 0;
    
    //记录当前场景上的怪物列表
    private List<MonsterObject> monsterList = new List<MonsterObject>();
    
    //单例模式 + 构造函数防止GameLevelMgr在外部被实例化
    private GameLevelMgr()
    {
        
    }
    
    //切换到游戏场景时 动态创建玩家
    public void InitInfo(SceneInfo info)
    {
        //显示游戏界面
        UIManager.Instance.ShowPanel<GamePanel>();
        //玩家的创建
        //获取之前记录的当前选中的角色数据
        RoleInfo roleInfo = GameDataMgr.Instance.nowSelRole;
        //获取玩家出生位置
        Transform heroPos = GameObject.Find("HeroBornPos").transform;
        //传入角色资源路径 在出生点实例化角色预设体
        GameObject heroObj = GameObject.Instantiate(Resources.Load<GameObject>(roleInfo.res),heroPos.position,heroPos.rotation);
        //对角色对象进行初始化
        player = heroObj.GetComponent<PlayerObject>(); 
        //对角色基础属性初始化
        player.InitPlayerInfo(roleInfo.atk,info.money);
        //让摄像机 看向 动态创建出的角色
        Camera.main.GetComponent<CameraMove>().SetTarget(heroObj.transform);
        
        //初始化基地血量
        MainTowerObject.Instance.UpDataHp(info.towerHp,info.towerHp);
    }
    
    //通过游戏管理器 判断 游戏是否胜利
    
    /// <summary>
    /// 用于记录出怪点的方法
    /// </summary>
    /// <param name="point"></param>
    public void AddMonsterPoint(MonsterPoint point)
    {
        points.Add(point);
    }

    /// <summary>
    /// 更新一共有多少波怪
    /// </summary>
    public void UpdateMaxNum(int num)
    {
        maxWaveNum += num;
        nowWaveNum = maxWaveNum;
        //更新界面
        UIManager.Instance.GetPanel<GamePanel>().UpdateWaveNum(nowWaveNum,maxWaveNum);
    }

    public void ChangeNowWaveNum(int num)
    {
        nowWaveNum -= num;
        //更新界面
        UIManager.Instance.GetPanel<GamePanel>().UpdateWaveNum(nowWaveNum,maxWaveNum);
    }
    
    public bool CheckOver()
    {
        for (int i = 0; i < points.Count; i++)
        {
            if(!points[i].CheckOver())
                return false;
        }

        if (monsterList.Count > 0)
            return false;
        
        Debug.Log("游戏胜利");
        return true;
    }

    /// <summary>
    /// 用于记录怪物到怪物列表
    /// </summary>
    /// <param name="obj"></param>
    public void AddMonster(MonsterObject obj)
    {
        monsterList.Add(obj);
    }
    
    public void RemoveMonster(MonsterObject obj)
    {
        monsterList.Remove(obj);
    }

    /// <summary>
    /// 防御塔寻找单体目标的方法
    /// </summary>
    /// <param name="pos">防御塔位置</param>
    /// <param name="range">防御塔攻击范围</param>
    /// <returns></returns>
    public MonsterObject FindMonster(Vector3 pos, int range)
    {
        //在怪物列表中 找到满足距离条件的单体怪物 返回出去 用于防御塔寻找目标
        for (int i = 0; i < monsterList.Count; i++)
        {
            if (!monsterList[i].isDead && Vector3.Distance(pos, monsterList[i].transform.position) <= range)
            {
                return monsterList[i];
            }
        }
        return null;
    }
    
    
    /// <summary>
    /// 寻找满足条件的所有怪物的方法
    /// </summary>
    /// <param name="pos"></param>
    /// <param name="range"></param>
    /// <returns></returns>
    public List<MonsterObject> FindMonsters(Vector3 pos, int range)
    {
        //去寻找满足条件的所有怪物 并且把它们记录在一个列表中
        List<MonsterObject> list = new List<MonsterObject>();
        for (int i = 0; i < monsterList.Count; i++)
        {
            if (!monsterList[i].isDead && Vector3.Distance(pos, monsterList[i].transform.position) <= range)
            {
                list.Add(monsterList[i]);
            }
        }
        return list;
    }
    
    /// <summary>
    /// 清空当前关卡记录的数据 避免影响下一次切关卡
    /// </summary>
    public void Clear()
    {
        points.Clear();
        monsterList.Clear();
        nowWaveNum = maxWaveNum = 0;
        player = null;
    }
}