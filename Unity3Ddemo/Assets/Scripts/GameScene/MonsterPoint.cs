using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterPoint : MonoBehaviour
{
    //波次
    public int maxWave;
    //每波怪的数量
    public int monsterNumOneWave;
    //用于记录 当前波的怪物数量还有多少只
    private int nowNum;
    //创建怪物的id 允许有多个id 可以随机创建不同的怪物
    public List<int> monsterIDs;
    private int nowID;
    //单只怪物创建的间隔时间
    public float createOffsetTime;
    //波次间隔
    public float delayTime;
    //初始波怪物创建的时间间隔
    public float firstDelayTime;
    
    void Start()
    {
        Invoke("CreateWave",firstDelayTime);
        
        //记录出怪点
        GameLevelMgr.Instance.AddMonsterPoint(this);
        //更新最大波数
        GameLevelMgr.Instance.UpdateMaxNum(maxWave);
    }

    /// <summary>
    /// 开始创建一波怪物
    /// </summary>
    private void CreateWave()
    {
        //得到当前波次怪物的ID是什么
        nowID = monsterIDs[Random.Range(0, monsterIDs.Count)];
        //当前波怪物的数量
        nowNum = monsterNumOneWave;
        //创建怪物
        CreateMonster();
        //减少波数
        --maxWave;
        //通知关卡管理器出了一波怪
        GameLevelMgr.Instance.ChangeNowWaveNum(1);
    }

    /// <summary>
    /// 创建怪物的方法
    /// </summary>
    private void CreateMonster()
    {
        //直接创建怪物
        //取出怪物数据
        MonsterInfo info = GameDataMgr.Instance.monsterInfoList[nowID - 1];

        //创建怪物预设体
        GameObject obj = Instantiate(Resources.Load<GameObject>(info.res), this.transform.position, Quaternion.identity);
        //为创建出的怪物预设体 添加怪物脚本 进行初始化
        MonsterObject monsterObj = obj.AddComponent<MonsterObject>();
        monsterObj.InitInfo(info);
        
        //告诉管理其 添加至怪物列表
        GameLevelMgr.Instance.AddMonster(monsterObj);
        
        //创建完一只怪物后，减去要创建的怪物数量
        --nowNum;
        if (nowNum == 0)
        {
            if (maxWave > 0)
                Invoke("CreateWave",delayTime);
        }
        else
        {
            Invoke("CreateMonster",createOffsetTime);
        }
    }

    public bool CheckOver()
    {
        return nowNum == 0 && maxWave == 0;
    }
}
