using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainTowerObject : MonoBehaviour
{
    private int hp;
    private int maxHp;

    private bool isDead;
    
    //单例模式 使位置能够被别人快速获取到
    private static MainTowerObject instance;
    public static MainTowerObject Instance => instance;
    
    void Awake()
    {
        instance = this;
    }
    
    //基地收到伤害
    //更新血量
    //能被外部快速获取到位置

    /// <summary>
    /// 更新血量
    /// </summary>
    /// <param name="hp"></param>
    /// <param name="maxHp"></param>
    public void UpDataHp(int hp, int maxHp)
    {
        this.hp = hp;
        this.maxHp = maxHp;
        UIManager.Instance.GetPanel<GamePanel>().UpdateTowerHp(hp ,maxHp);
    }
    
    //基地受伤
    public void Wound(int dmg)
    {
        if(isDead)
            return;
        //受到伤害
        hp -= dmg;
        if (hp <= 0)
        {
            hp = 0;
            isDead = true;
            //游戏结束（失败）
            GameOverPanel panel = UIManager.Instance.ShowPanel<GameOverPanel>();
            panel.InitInfo((int)(GameLevelMgr.Instance.player.money * 0.5f),false);
        }
        
        //更新血量
        UpDataHp(hp,maxHp);
    }

    private void OnDestroy()
    {
        instance = null;
    }
    
}
