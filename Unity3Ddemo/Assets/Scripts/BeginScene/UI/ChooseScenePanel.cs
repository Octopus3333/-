using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseScenePanel : BasePanel
{
    public Button btn_Left;
    public Button btn_Right;
    public Button btn_Start;
    public Button btn_Back;
    public Text txt_Info;
    public Image img_Scene;
    
    //记录当前数据索引
    private int nowIndex;
    //记录当前选择的数据
    private SceneInfo nowSceneInfo;
    
    protected override void Init()
    {
       btn_Left.onClick.AddListener(() =>
       {
           --nowIndex;
           if(nowIndex < 0)
               nowIndex = GameDataMgr.Instance.sceneInfoList.Count - 1;
           ChangeScene();
       });
       
       btn_Right.onClick.AddListener(() =>
       {
           ++nowIndex;
           if(nowIndex >= GameDataMgr.Instance.sceneInfoList.Count)
               nowIndex = 0;
           ChangeScene();
       });
       
       btn_Start.onClick.AddListener(() =>
       {
           UIManager.Instance.HidePanel<ChooseScenePanel>();
           //切换场景 使用异步加载 防止 同步加载 导致 开始场景 加载还没结束 就执行 关卡初始化导致报空
           AsyncOperation ao = SceneManager.LoadSceneAsync(nowSceneInfo.sceneName);
           //进行关卡初始化
           ao.completed += (obj) =>
           {
               GameLevelMgr.Instance.InitInfo(nowSceneInfo);
           };
       });
       
       btn_Back.onClick.AddListener(() =>
       {
           UIManager.Instance.HidePanel<ChooseScenePanel>();
           UIManager.Instance.ShowPanel<ChooseHeroPanel>();
       });
       
       //一打开场景选择面板 就需要初始化一次
       ChangeScene();
    }

    /// <summary>
    /// 切换界面显示的场景信息
    /// </summary>
    public void ChangeScene()
    {
        //取出数据
        nowSceneInfo = GameDataMgr.Instance.sceneInfoList[nowIndex];
        //更新图片 和 文字信息
        img_Scene.sprite = Resources.Load<Sprite>(nowSceneInfo.imgRes);
        txt_Info.text = "名称：\n" + nowSceneInfo.name + "\n" + "描述\n" + nowSceneInfo.tips;
    }
}