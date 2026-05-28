using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObject : MonoBehaviour
{
    private Animator animator;
    private int atk;
    public int money;
    private float roundSpeed = 50;
    
    //持枪对象需要的开火点
    public Transform gunPoint;
    
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    //初始化玩家基础属性方法
    public void InitPlayerInfo(int atk, int money)
    {
        this.atk = atk;
        this.money = money;
        //更新界面上的钱的数量
        UpdataMoney();
    }
    
    void Update()
    {
        //移动变化 动作变化
        animator.SetFloat("VSpeed", Input.GetAxis("Vertical"));
        animator.SetFloat("HSpeed", Input.GetAxis("Horizontal"));
        //旋转
        this.transform.Rotate(Vector3.up, Input.GetAxis("Mouse X") * roundSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            animator.SetLayerWeight(1, 1);
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            animator.SetLayerWeight(1, 0);
        }

        if (Input.GetKeyDown(KeyCode.Space))
            animator.SetTrigger("Roll");

        if (Input.GetMouseButtonDown(0))
            animator.SetTrigger("Fire");
    }
    
    /// <summary>
    /// 用于处理刀武器攻击动作的伤害检测事件
    /// </summary>
    public void KnifeEvent()
    {
        //进行伤害检测
        Collider[] colliders = Physics.OverlapSphere(this.transform.position + this.transform.forward + this.transform.up, 1,1 << LayerMask.NameToLayer("Monster"));
        //播放音效
        GameDataMgr.Instance.PlayerSound("Music/Knife");
        
        for (int i = 0; i < colliders.Length; i++)
        {
            //得到碰撞到地对象上地怪物脚本 让其受伤
            MonsterObject monster = colliders[i].gameObject.GetComponent<MonsterObject>();
            if (monster != null && !monster.isDead)
            {
                monster.Wound(this.atk);
                break;
            }
        }
    }

    /// <summary>
    /// 用于处理枪攻击动作的伤害检测事件
    /// </summary>
    public void ShootEvent()
    {
        //进行射线检测
        //需要有开火点
        RaycastHit[] hits = Physics.RaycastAll(new Ray(gunPoint.position,gunPoint.forward), 1000, 1 << LayerMask.NameToLayer("Monster"));
        //播放音效
        GameDataMgr.Instance.PlayerSound("Music/Gun");
        for (int i = 0; i < hits.Length; i++)
        {
            //得到碰撞到地对象上地怪物脚本 让其受伤
            MonsterObject monster = hits[i].collider.gameObject.GetComponent<MonsterObject>();
            if (monster != null && !monster.isDead)
            {
                //进行打击特效的创建
                GameObject effObj = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.nowSelRole.hitEff));
                effObj.transform.position = hits[i].point;
                effObj.transform.rotation = Quaternion.LookRotation(hits[i].normal);
                Destroy(effObj, 1);
                
                monster.Wound(this.atk);
                break;
            }
        }
    }
    

    public void UpdataMoney()
    {
        UIManager.Instance.GetPanel<GamePanel>().UpdateMoney(money);
    }
    /// <summary>
    /// 提供给外部获得金钱的方法
    /// </summary>
    /// <param name="money"></param>
    public void AddMoney(int money)
    {
        this.money += money;
        UIManager.Instance.GetPanel<GamePanel>().UpdateMoney(money);
    }
}
