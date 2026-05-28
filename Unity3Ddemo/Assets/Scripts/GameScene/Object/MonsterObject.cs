using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MonsterObject : MonoBehaviour
{
    //动画相关
    private Animator animator;
    //位移相关 寻路组件
    private NavMeshAgent agent ;
    //一些不变的怪物基础数据
    private MonsterInfo monsterInfo;
    //当前血量
    private int hp;
    //怪物死亡标识
    public bool isDead = false;
    //怪物上一次攻击的时间
    private float frontTime;
    
    void Awake()
    {
        agent = this.GetComponent<NavMeshAgent>();
        animator = this.GetComponent<Animator>();
    }

    public void InitInfo(MonsterInfo info)
    {
        monsterInfo = info;
        //状态机加载
        animator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(info.animator);
        //要变的血量
        hp = info.hp;
        //速度初始化
        //速度和加速度赋值 赋值一样是希望没有明显的加速运动 而是一个匀速运动初始化
        agent.speed = agent.acceleration = info.moveSpeed;
        //旋转速度
        agent.angularSpeed = info.roundSpeed;
    }

    /// <summary>
    /// 受伤方法
    /// </summary>
    /// <param name="dmg"></param>
    public void Wound(int dmg)
    {
        if(isDead)
            return;
        
        hp -= dmg;
        animator.SetTrigger("Wound");

        if (hp <= 0)
        {
            //死亡
            Dead();
        }
        else
        {
            //播放受伤音效
            GameDataMgr.Instance.PlayerSound("Music/Wound");
        }
    }

    public void Dead()
    {
        isDead = true;
        //停止移动
        //agent.isStopped = true;
        agent.enabled = false;
        //播放死亡动画
        animator.SetBool("Dead",true);
        //播放音效
        GameDataMgr.Instance.PlayerSound("Music/Dead");
        //玩家获得金币
        GameLevelMgr.Instance.player.AddMoney(500);
    }

    /// <summary>
    /// 死亡触发的事件
    /// </summary>
    public void DeadEvent()
    {
        //怪物死亡时从怪物列表移除怪物
        GameLevelMgr.Instance.RemoveMonster(this);
        //死亡动画播放完毕后移除对象
        Destroy(this.gameObject);
        
        //怪物死亡时 检测 游戏是否胜利 并显示结束界面
        if (GameLevelMgr.Instance.CheckOver())
        {
            GameOverPanel panel = UIManager.Instance.ShowPanel<GameOverPanel>();
            panel.InitInfo((int)(GameLevelMgr.Instance.player.money),true);
        }
    }

    /// <summary>
    /// 怪物生成触发的事件
    /// </summary>
    public void BornOver()
    {
        //生成动画结束后 让怪物朝目标点移动
        agent.SetDestination(MainTowerObject.Instance.transform.position);
        //播放移动动画
        animator.SetBool("Run",true);
    }
    
    void Update()
    {
        //检测攻击
        if(isDead)
            return;
        
        //根据速度 决定动画播放什么
        animator.SetBool("Run",agent.velocity != Vector3.zero);
        //检测和目标点达到一定距离 兵且 到达攻击时间间隔时 就攻击
        if (Vector3.Distance(this.transform.position, MainTowerObject.Instance.transform.position) < 5 && Time.time-frontTime >= monsterInfo.atkOffset)
        {
            //记录该次攻击的时间
            frontTime = Time.time;
            animator.SetTrigger("Atk");
        }
    }

    /// <summary>
    /// 伤害检测事件
    /// </summary>
    public void AtkEvent()
    {
        //范围检测 进行伤害判定
        Collider[] colliders=Physics.OverlapSphere(this.transform.position + this.transform.forward + this.transform.up,1, 1<<LayerMask.NameToLayer("MainTower"));
        //播放音效
        GameDataMgr.Instance.PlayerSound("Music/Eat");
        for (int i = 0; i < colliders.Length; i++)
        {
            if (MainTowerObject.Instance.gameObject == colliders[i].gameObject)
            {
                MainTowerObject.Instance.Wound(monsterInfo.atk);
            }
        }
    }
}
