// Decompiled with JetBrains decompiler
// Type: SlotMachineRewardDropEntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Google.Protobuf;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPSData;
using XLua;

#nullable disable
public class SlotMachineRewardDropEntityComponent : CommonComponentBase
{
  public SharedPInt m_Rare;
  private bool init;

  public override void OnAwake(int uid) => this.m_Rare?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    SlotMachineRewardDropEntityComponent dropEntityComponent = ReferencePool.Acquire<SlotMachineRewardDropEntityComponent>();
    dropEntityComponent.m_Rare = this.m_Rare?.Copy();
    return (IComponent) dropEntityComponent;
  }

  public override void Clear()
  {
    SharedPInt rare = this.m_Rare;
    if (rare == null)
      return;
    ((IReference) rare).Release();
  }

  public override bool OnEnter()
  {
    if (!this.init)
    {
      this.init = true;
      GlobalEvent.AddEvent("GamblePlayResponseEvent", new EventHandle(this.ReceiveGamblePlayMsg));
    }
    int machineLotteryChances = Singleton<ItemDropManager>.instance.GetSlotMachineLotteryChances();
    if (machineLotteryChances <= 0)
      return false;
    NetworkManager.SendProtoMessage((IMessage) new GamblePlayRequest()
    {
      PlayTimes = machineLotteryChances
    });
    return true;
  }

  private void ReceiveGamblePlayMsg(object[] objects)
  {
    if (LinqExtensions.IsNullOrEmpty<object>((IList<object>) objects))
      return;
    if (!(objects[0] is LuaTable))
    {
      LogManager.LogError($"[赌博机抽卡] ReceiveGamblePlayMsg error,type={objects[0].GetType()}");
    }
    else
    {
      LuaTable luaTable = (LuaTable) objects[0];
      int length;
      try
      {
        length = luaTable.Length;
      }
      catch (Exception ex)
      {
        LogManager.LogError("[赌博机抽卡] 获取LuaTable长度失败: " + ex.Message);
        return;
      }
      if (length <= 0)
        return;
      BeObject beObject = this.Caster?.beObject;
      if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
        return;
      List<(int, int)> valueTupleList = IPool<(int, int)>.Get();
      for (int index = 0; index < length; ++index)
      {
        SimpleItemData simpleItemData = luaTable.Get<SimpleItemData>((object) (index + 1));
        if (simpleItemData.Amount > 0)
        {
          ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(simpleItemData.ItemID);
          if (itemSht != null && itemSht.IsDropEntity())
            valueTupleList.Add((itemSht.ID, simpleItemData.Amount));
        }
      }
      Singleton<ItemDropManager>.instance.AddMachineSlotDropItems(beObject.beUnit.UID, valueTupleList);
      ItemSht slotMaxRare = Singleton<ItemDropManager>.instance.GetSlotMaxRare(beObject.beUnit.UID);
      if (slotMaxRare == null)
        LogManager.LogError("没有找到赌博机最大物品rare");
      this.m_Rare?.SetValue(slotMaxRare != null ? slotMaxRare.Rare : 1);
      IPool<(int, int)>.Release(valueTupleList);
    }
  }

  public override bool OnExit()
  {
    this.init = false;
    GlobalEvent.RemoveEvent("GamblePlayResponseEvent", new EventHandle(this.ReceiveGamblePlayMsg));
    return true;
  }
}
