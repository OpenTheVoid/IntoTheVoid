// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ItemDropManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class ItemDropManager : Singleton<ItemDropManager>
{
  private Dictionary<int, List<(int, int)>> slotDropAllItems;

  public override void Init() => this.slotDropAllItems = new Dictionary<int, List<(int, int)>>();

  public void AddMachineSlotDropItems(int uid, List<(int, int)> items)
  {
    if (items == null || items.Count <= 0)
      return;
    List<(int, int)> valueTupleList;
    this.slotDropAllItems.TryGetValue(uid, out valueTupleList);
    if (valueTupleList == null)
      valueTupleList = new List<(int, int)>();
    valueTupleList.Clear();
    foreach ((int, int) tuple in items)
      valueTupleList.Add((tuple.Item1, tuple.Item2));
    this.slotDropAllItems[uid] = valueTupleList;
  }

  public ItemSht GetSlotMaxRare(int uid)
  {
    ItemSht slotMaxRare = (ItemSht) null;
    int num = 0;
    List<(int, int)> tupleList;
    if (this.slotDropAllItems.TryGetValue(uid, out tupleList))
    {
      if (tupleList == null || tupleList.Count <= 0)
        return (ItemSht) null;
      foreach ((int, int) tuple in tupleList)
      {
        ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(tuple.Item1);
        if (itemSht != null && itemSht.Rare > num)
        {
          num = itemSht.Rare;
          slotMaxRare = itemSht;
        }
      }
    }
    return slotMaxRare;
  }

  public List<(int, int)> GetMachineSlotDropItems(int uid)
  {
    List<(int, int)> valueTupleList;
    return this.slotDropAllItems.TryGetValue(uid, out valueTupleList) ? valueTupleList : (List<(int, int)>) null;
  }

  public int GetSlotMachineLotteryChances()
  {
    int machineLotteryChances = LuaCSharpBridgeUtil.GetSlotMachineMaxPlayTimes();
    if (machineLotteryChances > 0)
    {
      if (machineLotteryChances >= 10)
        machineLotteryChances = 10;
    }
    else
      machineLotteryChances = 0;
    return machineLotteryChances;
  }
}
