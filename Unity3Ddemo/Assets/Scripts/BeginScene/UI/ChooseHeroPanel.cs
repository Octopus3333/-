using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChooseHeroPanel : BasePanel
{
    public Button btn_Left;
    public Button btn_Right;
    public Button btn_Back;
    public Button btn_Start;
    public Button btn_UnLock;
    public Text txt_UnLock;
    //左上角金钱数
    public Text txt_MoneyValue;
    //角色名字信息
    public Text txt_RoleName;
    //角色预设体需要创建在的位置
    private Transform heroPos;
    
    //当前场景中显示的对象
    private GameObject heroObj;
    //当前使用的数据
    private RoleInfo nowRoleData;
    //当前使用数据的索引
    private int nowIndex ;
    
    protected override void Init()
    {
        //找到场景中放置角色对象预设体的位置
        heroPos = GameObject.Find("HeroPos").transform;
        //更新左上角玩家拥有的钱
        
        txt_MoneyValue.text = GameDataMgr.Instance.playerData.haveMoney.ToString();
        
        btn_Left.onClick.AddListener(() =>
        {
            --nowIndex;
            if(nowIndex < 0)
                nowIndex = GameDataMgr.Instance.roleInfoList.Count-1;
            //模型更新
            ChangeHero();
        });
        
        btn_Right.onClick.AddListener(() =>
        {
            ++nowIndex;
            if(nowIndex >= GameDataMgr.Instance.roleInfoList.Count)
                nowIndex = 0;
            //模型更新
            ChangeHero();
        });
        
        btn_Back.onClick.AddListener(() =>
        {
            //隐藏自己
            UIManager.Instance.HidePanel<ChooseHeroPanel>();
            //播放摄像机左转动画，播放完毕后，再显示选角面板
            Camera.main.GetComponent<CameraAnimator>().TurnRight(() =>
            {
                UIManager.Instance.ShowPanel<BeginPanel>();
            });
        });
        
        btn_Start.onClick.AddListener(() =>
        {
            //记录自己当前选择的角色（因为面板会动态删除）
            GameDataMgr.Instance.nowSelRole = nowRoleData;
            //隐藏自己
            UIManager.Instance.HidePanel<ChooseHeroPanel>();
            //显示场景选择面板
            UIManager.Instance.ShowPanel<ChooseScenePanel>();
        });
        
        btn_UnLock.onClick.AddListener(() =>
        {
            PlayerData data = GameDataMgr.Instance.playerData;
            if (data.haveMoney >= nowRoleData.lockMoney)
            {
                //减去花费
                data.haveMoney -= nowRoleData.lockMoney ;
                //更新现有金钱
                txt_MoneyValue.text = data.haveMoney.ToString();
                //记录购买角色的id
                data.buyHero.Add(nowRoleData.id);
                //保存数据
                GameDataMgr.Instance.SavePlayerData();
                //更新解锁按钮
                UpdateLockBtn();
                //提示面版 显示购买成功
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("购买成功");
            }
            else
            {
                //提示面板 显示购买失败
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("金钱不足");
            }
        });
        
        //初始模型显示
        ChangeHero();
    }

    /// <summary>
    /// 更新场景上显示的模型
    /// </summary>
    private void ChangeHero()
    {
        if (heroObj != null)
        {
            Destroy(heroObj);
            heroObj = null;
        }
        //根据索引值 取出一条数据
        nowRoleData = GameDataMgr.Instance.roleInfoList[nowIndex];
        //实例化对象 并记录下来 用于下次切换时删除
        heroObj =Instantiate(Resources.Load<GameObject>(nowRoleData.res), heroPos.position, heroPos.rotation);
        //由于预设体上挂载了playerObject脚本 会导致选择角色时角色也会受到玩家输入的控制 所以要在角色选择场景删除playerObject脚本
        Destroy(heroObj.GetComponent<PlayerObject>());
        //根据解锁相关数据 来决定是否显示解锁按钮 和 角色信息
        UpdateLockBtn();
        txt_RoleName.text = nowRoleData.tips;
    }
    
    /// <summary>
    /// 更新解锁按钮的显示情况
    /// </summary>
    private void UpdateLockBtn()
    {
        //如果该 角色需要解锁 并且没有解锁的话 就应该显示解锁按钮 并且隐藏开始按钮
        if (nowRoleData.lockMoney > 0 && !GameDataMgr.Instance.playerData.buyHero.Contains(nowRoleData.id))
        {
            //角色没解锁 显示解锁按钮 和 解锁信息
            btn_UnLock.gameObject.SetActive(true);
            txt_UnLock.text ="$"+nowRoleData.lockMoney;
            //角色已解锁 隐藏开始按钮
            btn_Start.gameObject.SetActive(false);
        }
        else
        {
            btn_UnLock.gameObject.SetActive(false);
            btn_Start.gameObject.SetActive(true);
        }
    }

    public override void HideMe(UnityAction callback)
    {
        base.HideMe(callback);
        if (heroObj != null)
        {
            DestroyImmediate(heroObj);
            heroObj = null;
        }
    }
}
