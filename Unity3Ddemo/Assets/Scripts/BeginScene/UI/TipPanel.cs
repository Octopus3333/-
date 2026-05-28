using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class TipPanel : BasePanel
{
    public Button btn_Sure; 
    public Text txt_Info;
    protected override void Init()
    {
        btn_Sure.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<TipPanel>();
        });
    }

    /// <summary>
    /// 改变提示内容的方法
    /// </summary>
    /// <param name="info"></param>
    public void ChangeInfo(string info)
    {
        txt_Info.text = info;
    }
}
