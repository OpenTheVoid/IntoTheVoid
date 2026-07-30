// Decompiled with JetBrains decompiler
// Type: TPS.DesData.MatchData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.DesData;

public class MatchData
{
  private List<string> valList;
  private List<string> convertKeys;
  private List<UnitConvert> convertVals;

  public void SetValueToList(string des)
  {
    if (this.valList == null)
      this.valList = new List<string>();
    this.valList.Add(des);
  }

  public void SetConvertType(string des, UnitConvert unitConvert)
  {
    if (this.convertKeys == null)
      this.convertKeys = new List<string>();
    if (this.convertVals == null)
      this.convertVals = new List<UnitConvert>();
    this.convertVals.Add(unitConvert);
    this.convertKeys.Add(des);
  }

  public void SetConvertToDict(Dictionary<string, UnitConvert> convertDict)
  {
    if (LinqExtensions.IsNullOrEmpty<UnitConvert>((IList<UnitConvert>) this.convertVals))
      return;
    for (int index = 0; index < this.convertVals.Count; ++index)
      convertDict[this.convertKeys[index]] = this.convertVals[index];
  }

  public void ValToQueue(Queue<string> queue)
  {
    if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) this.valList))
      return;
    for (int index = 0; index < this.valList.Count; ++index)
      queue.Enqueue(this.valList[index]);
  }

  public bool IsValid
  {
    get
    {
      List<string> valList = this.valList;
      return valList is { Count: > 0 };
    }
  }
}
