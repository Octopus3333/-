using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BeginPanel : BasePanel
{
    public Button btn_Start;
    public Button btn_Setting;
    public Button btn_Exit;
    
    protected override void Init()
    {
        btn_Start.onClick.AddListener(() =>
        {
            //隐藏自己
            UIManager.Instance.HidePanel<BeginPanel>();
            //播放摄像机左转动画，播放完毕后，再显示选角面板
            Camera.main.GetComponent<CameraAnimator>().TurnLeft(() =>
            {
                UIManager.Instance.ShowPanel<ChooseHeroPanel>();
            });
        });
        
        btn_Setting.onClick.AddListener(() =>
        {
            //显示设置面板
            UIManager.Instance.ShowPanel<SettingPanel>();
        });
        
        btn_Exit.onClick.AddListener(() =>
        {
            //退出游戏
            Application.Quit();
        });
    }
}
