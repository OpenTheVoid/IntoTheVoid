// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.ItemDataMap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Lua;

#nullable disable
namespace TPS.RunTime.Level;

public class ItemDataMap
{
  public Dictionary<int, ItemData> itemDataMap0;
  private Dictionary<BeUnit, ItemData> itemDataMap1;

  public ItemDataMap()
  {
    this.itemDataMap0 = new Dictionary<int, ItemData>();
    this.itemDataMap1 = new Dictionary<BeUnit, ItemData>();
  }

  public void Add(int charId, ItemData itemData) => this.itemDataMap0[charId] = itemData;

  public void Add(BeUnit beUnit, ItemData itemData) => this.itemDataMap1[beUnit] = itemData;

  public bool TryGetValue(int characterId, out ItemData itemData)
  {
    return this.itemDataMap0.TryGetValue(characterId, out itemData);
  }

  public bool TryGetValue(BeUnit beUnit, out ItemData itemData)
  {
    bool flag = this.itemDataMap1.TryGetValue(beUnit, out itemData);
    return !flag ? this.itemDataMap0.TryGetValue(beUnit.ExcelID, out itemData) : flag;
  }

  public void Clear()
  {
    this.itemDataMap0?.Clear();
    this.itemDataMap1?.Clear();
  }
}
