using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Button btn_Close;
    public Toggle tog_Music;
    public Toggle tog_Sound;
    public Slider slider_Music;
    public Slider slider_Sound;
    
    protected override void Init()
    {
        //初始化面板显示内容 根据本地存储的设置数据来初始化
        MusicData data = GameDataMgr.Instance.musicData;
        //初始化开关控件状态
        tog_Music.isOn = data.musicOpen;
        tog_Sound.isOn = data.soundOpen;
        //初始化拖动条的值大小
        slider_Music.value = data.musicValue;
        slider_Sound.value = data.soundValue;
        
        btn_Close.onClick.AddListener((() =>
        {
            //为了节约性能 只有当设置完成后 关闭面板时 才会去记录数据 真正的写到硬盘上（文件中）
            GameDataMgr.Instance.SaveMusicData();
            
            UIManager.Instance.HidePanel<SettingPanel>();
            
        } ));
        
        tog_Music.onValueChanged.AddListener((arg0 =>
        {
            //让背景音乐开关状态进行改变
            BKMusic.Instance.SetIsOpen(arg0);
            //记录开关状态数据
            GameDataMgr.Instance.musicData.musicOpen = arg0;
        } ));
        
        tog_Sound.onValueChanged.AddListener((arg0 =>
        {
            //让背景音效开关状态进行改变
            
            //记录开关状态数据
            GameDataMgr.Instance.musicData.soundOpen = arg0;
        } ));
        
        slider_Music.onValueChanged.AddListener((arg0 =>
        {
            //让背景音乐大小进行改变
            BKMusic.Instance.ChangeValue(arg0);
            //记录大小改变数据
            GameDataMgr.Instance.musicData.musicValue = arg0;
        } ));
        
        slider_Sound.onValueChanged.AddListener((arg0 =>
        {
            //让背景音效大小进行改变
            
            //记录大小改变数据
            GameDataMgr.Instance.musicData.soundValue = arg0;
        } ));
    }
}
