using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家数据
/// </summary>
public class PlayerData
{
   //当前拥有的金币数量
   public int haveMoney =100;
   //当前解锁的角色数量
   public List<int> buyHero = new List<int>();
}
