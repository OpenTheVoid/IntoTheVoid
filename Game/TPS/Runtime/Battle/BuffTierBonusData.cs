// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BuffTierBonusData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class BuffTierBonusData
{
  private Dictionary<int, int> tierDataDict;

  public void SetData(int id, int value)
  {
    if (this.tierDataDict == null)
      this.tierDataDict = new Dictionary<int, int>();
    this.tierDataDict[id] = value;
  }

  public int GetBonusForValue(int buffID)
  {
    return CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) this.tierDataDict, buffID, 0);
  }

  public void Dispose() => this.tierDataDict = (Dictionary<int, int>) null;
}
