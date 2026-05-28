using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 数据管理器
/// </summary>
public class GameDataMgr 
{
    private static GameDataMgr instance = new GameDataMgr();
    //记录选择的角色数据 用于之后在游戏场景中创建
    public RoleInfo nowSelRole;
    public static GameDataMgr Instance => instance;
    //音乐音效相关数据
    public MusicData musicData;
    //玩家相关数据
    public PlayerData playerData;
    //所有角色相关数据
    public List<RoleInfo> roleInfoList;
    //所有场景相关数据
    public List<SceneInfo> sceneInfoList;
    //所有的怪物数据
    public List<MonsterInfo> monsterInfoList;
    //所有防御塔数据
    public List<TowerInfo> towerInfoList;
    
    private GameDataMgr()
    {
        //初始化一些默认数据
        musicData = JsonMgr.Instance.LoadData<MusicData>("MusicData");
        //初始化玩家数据
        playerData = JsonMgr.Instance.LoadData<PlayerData>("PlayerData");
        //读取角色数据
        roleInfoList = JsonMgr.Instance.LoadData<List<RoleInfo>>("RoleInfo");
        //读取场景数据
        sceneInfoList = JsonMgr.Instance.LoadData<List<SceneInfo>>("SceneInfo");
        //读取怪物数据
        monsterInfoList = JsonMgr.Instance.LoadData<List<MonsterInfo>>("MonsterInfo");
        //读取塔数据
        towerInfoList = JsonMgr.Instance.LoadData<List<TowerInfo>>("TowerInfo");
        
    }

    /// <summary>
    /// 存储音乐音效数据
    /// </summary>
    public void SaveMusicData()
    {
        JsonMgr.Instance.SaveData(musicData,"MusicData");
    }

    /// <summary>
    /// 存储玩家数据
    /// </summary>
    public void SavePlayerData()
    {
        JsonMgr.Instance.SaveData(playerData, "PlayerData");
    }

    /// <summary>
    /// 播放音效的方法
    /// </summary>
    /// <param name="resName"></param>
    public void PlayerSound(string resName)
    {
        GameObject musicObj = new GameObject();
        AudioSource a = musicObj.AddComponent<AudioSource>();
        a.clip = Resources.Load<AudioClip>(resName);
        a.volume = musicData.soundValue;
        a.mute = !musicData.soundOpen;
        a.Play();
        
        GameObject.Destroy(musicObj,1);
    }
}
