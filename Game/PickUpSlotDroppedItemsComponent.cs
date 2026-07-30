// Decompiled with JetBrains decompiler
// Type: PickUpSlotDroppedItemsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Quest;

#nullable disable
public class PickUpSlotDroppedItemsComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<PickUpSlotDroppedItemsComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.m_Entity.Userdata is Tuple<int, int> userdata)
    {
      int itemID = userdata.Item1;
      int amount = userdata.Item2;
      if (itemID > 0 && amount > 0)
      {
        GameEntry.Lua.ShowAwardItemTips(itemID, amount);
        QuestEvent.OnPickupDrop(itemID);
      }
    }
    else
      LogManager.LogError($"实体{this.m_Entity.ExcelID}的UserData不是 Tuple<int,int>");
    return true;
  }
}
