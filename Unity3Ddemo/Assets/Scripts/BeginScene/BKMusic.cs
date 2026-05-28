using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BKMusic : MonoBehaviour
{
    private static BKMusic instance;
    public static BKMusic Instance => instance;

    private AudioSource bkSource;
    
    void Awake()
    {
        instance = this;
        
        bkSource = GetComponent<AudioSource>();
        
        //通过数据 设置 音乐的大小和开关
        //得到音乐的数据
        MusicData data = GameDataMgr.Instance.musicData;
        //得到之后可以设置其开关和大小
        SetIsOpen(data.musicOpen);
        ChangeValue(data.musicValue);
    }
    
    //开关背景音乐的方法
    public void SetIsOpen(bool isOpen)
    {
        //开启音乐（非静音状态）
        bkSource.mute = !isOpen;
    }
    
    //调整背景音乐大小的方法
    public void ChangeValue(float value)
    {
        bkSource.volume = value;
    }
}
