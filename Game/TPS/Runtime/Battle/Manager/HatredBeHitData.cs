// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.Manager.HatredBeHitData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle.Manager;

public class HatredBeHitData : IReference
{
  private Dictionary<BeUnit, HatredTgData> attackerDmgDict;

  public HatredBeHitData() => this.attackerDmgDict = new Dictionary<BeUnit, HatredTgData>();

  public void AddDmgData(BeUnit attacker, float dmgNum)
  {
    HatredTgData hatredTgData;
    if (!this.attackerDmgDict.TryGetValue(attacker, out hatredTgData))
    {
      hatredTgData = ReferencePool.Acquire<HatredTgData>();
      this.attackerDmgDict.Add(attacker, hatredTgData);
    }
    hatredTgData.AddTimeDmg(Time.time, dmgNum);
  }

  public float GetTgNum(BeUnit attacker, float bTime)
  {
    HatredTgData hatredTgData;
    return this.attackerDmgDict.TryGetValue(attacker, out hatredTgData) ? hatredTgData.GetDmgBeforeTime(bTime) : 0.0f;
  }

  public void GetAttackersDmg(ref Dictionary<BeUnit, float> dmgDict, float bTime)
  {
    dmgDict = dmgDict ?? new Dictionary<BeUnit, float>();
    dmgDict.Clear();
    foreach (KeyValuePair<BeUnit, HatredTgData> keyValuePair in this.attackerDmgDict)
    {
      if (keyValuePair.Key != null && !keyValuePair.Key.Invalid())
        dmgDict[keyValuePair.Key] = this.GetTgNum(keyValuePair.Key, bTime);
    }
  }

  public void Clear()
  {
    Dictionary<BeUnit, HatredTgData> attackerDmgDict = this.attackerDmgDict;
    // ISSUE: explicit non-virtual call
    if ((attackerDmgDict != null ? ((attackerDmgDict.Count) > 0 ? 1 : 0) : 0) != 0)
    {
      foreach (KeyValuePair<BeUnit, HatredTgData> keyValuePair in this.attackerDmgDict)
        keyValuePair.Value.OnDispose();
    }
    this.attackerDmgDict?.Clear();
  }

  public void OnDispose() => ReferencePool.Release((IReference) this);
}
