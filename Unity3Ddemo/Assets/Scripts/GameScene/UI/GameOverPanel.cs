using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverPanel : BasePanel
{
    public Text txt_Win;
    public Text txt_Info;
    public Text txt_Money;
    public Button btn_Sure;
    
    protected override void Init()
    {
        btn_Sure.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<GameOverPanel>();
            UIManager.Instance.HidePanel<GamePanel>();
            //清空当前关卡的数据
            GameLevelMgr.Instance.Clear();
            //切换场景
            SceneManager.LoadScene("BeginScene");
        } );
    }

    public void InitInfo(int money, bool isWin)
    {
        //更新面板文字
        txt_Win.text = isWin ? "胜利" : "失败";
        txt_Info.text = isWin ? "获得胜利奖励" : "获得失败奖励";
        txt_Money.text = "$" + money;
        
        //根据奖励 更新玩家数据
        GameDataMgr.Instance.playerData.haveMoney += money;
        GameDataMgr.Instance.SavePlayerData();
    }

    public override void ShowMe()
    {
        base.ShowMe();
        //显示并解锁鼠标
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
