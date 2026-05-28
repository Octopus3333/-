using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerObject : MonoBehaviour
{
    //炮台头部 用于旋转 指向目标
    public Transform head;

    //开火点 用于释放攻击特效的位置
    public Transform gunPoint;

    //炮台旋转速度
    private float roundSpeed = 20;

    //炮台关联的数据
    public TowerInfo info;

    //当前要攻击的单体目标
    private MonsterObject targetObj;
    
    private List<MonsterObject> targetObjs;
    //用于计时 用于判断攻击间隔时间
    private float nowTime;

    //用于记录怪物位置
    private Vector3 monsterPos;
    
    //初始化炮台数据
    public void InitInfo(TowerInfo info)
    {
        this.info = info;
    }

    void Update()
    {
        //单体攻击
        if (info.atkType == 1)
        {
            //没有目标 或 目标死亡 或 目标超出攻击距离 
            if (targetObj is null || targetObj.isDead ||
                Vector3.Distance(transform.position, targetObj.transform.position) > info.atkRange)
            {
                targetObj = GameLevelMgr.Instance.FindMonster(this.transform.position, info.atkRange);
            }

            //如果没有找到任何可以攻击的对象 炮台则不旋转
            if (targetObj is null)
                return;

            //得到怪物位置 偏移y的目标是希望 炮台头部不要上下倾斜
            monsterPos = targetObj.transform.position;
            monsterPos.y = head.transform.position.y;
            //让炮台的头部 旋转起来
            head.rotation = Quaternion.Slerp(head.rotation, Quaternion.LookRotation(monsterPos - head.position),
                Time.deltaTime * roundSpeed);

            //判断 两个对象的夹角 小于一定范围时 才能让目标受伤 并且攻击条件要满足
            if (Vector3.Angle(head.forward, monsterPos - head.position) < 5 && Time.time - nowTime >= info.offsetTime)
            {
                //让目标受伤
                targetObj.Wound(info.atk);
                //播放音效
                GameDataMgr.Instance.PlayerSound("Music/Tower");
                //创建开火特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(info.eff), gunPoint.position,
                    gunPoint.rotation);
                Destroy(effObj, 0.2f);
                //记录开火时间
                nowTime = Time.time;
            }
        }
        //群体攻击
        else
        {
            targetObjs = GameLevelMgr.Instance.FindMonsters(this.transform.position, info.atkRange);
            if (targetObjs.Count > 0 && Time.time - nowTime >= info.offsetTime)
            {
                //播放音效
                GameDataMgr.Instance.PlayerSound("Music/Tower");
                //创建开火特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(info.eff), gunPoint.position, gunPoint.rotation);
                Destroy(effObj, 0.2f);
                //让目标们受伤
                for (int i = 0; i < targetObjs.Count; i++)
                {
                    targetObjs[i].Wound(info.atk);
                }
                //记录开火时间
                nowTime = Time.time;
            }
        }
    }
}