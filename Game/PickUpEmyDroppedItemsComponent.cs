// Decompiled with JetBrains decompiler
// Type: PickUpEmyDroppedItemsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Protos;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;

#nullable disable
public class PickUpEmyDroppedItemsComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<PickUpEmyDroppedItemsComponent>();
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.m_Entity.Userdata is Tuple<int, int> userdata)
    {
      if (LevelManager.InCity)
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
      {
        int itemID = userdata.Item1;
        int num = userdata.Item2;
        if (itemID > 0 && num > 0)
        {
          if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
          {
            RoomManagerDemo.SendActionSubMsg<C_PickDrop>(new C_PickDrop()
            {
              NetworkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId((BeUnit) this.m_Entity)
            });
            GameEntry.Lua.ShowAwardItemTips(itemID, num);
            FightDataManager.AddDropAwardItems(itemID, num);
            QuestEvent.OnPickupDrop(itemID);
          }
          else
          {
            GameEntry.Lua.ShowAwardItemTips(itemID, num);
            FightDataManager.AddDropAwardItems(itemID, num);
            QuestEvent.OnPickupDrop(itemID);
          }
        }
      }
    }
    return true;
  }
}
