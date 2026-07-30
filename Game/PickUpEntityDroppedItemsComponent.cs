// Decompiled with JetBrains decompiler
// Type: PickUpEntityDroppedItemsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;

#nullable disable
public class PickUpEntityDroppedItemsComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<PickUpEntityDroppedItemsComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.m_Entity.Userdata is Tuple<int, int> userdata)
    {
      int itemID = userdata.Item1;
      int num = userdata.Item2;
      if (itemID > 0 && num > 0)
      {
        GameEntry.Lua.ShowAwardItemTips(itemID, num);
        FightDataManager.AddDropAwardItems(itemID, num);
        QuestEvent.OnPickupDrop(itemID);
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
