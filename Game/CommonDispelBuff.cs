// Decompiled with JetBrains decompiler
// Type: CommonDispelBuff
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CommonDispelBuff : CommonComponentBase
{
  public SharedPBeUnit targetUnit;
  public SharedPBeUnitList targetUnits;
  [Tooltip("全部效果/增益效果/减益效果")]
  public CommonDispelBuff.DispelType dispelType;

  public override void OnAwake(int uid)
  {
    this.targetUnit?.SafeSetReferenceID(uid);
    this.targetUnits?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDispelBuff commonDispelBuff = ReferencePool.Acquire<CommonDispelBuff>();
    commonDispelBuff.targetUnit = this.targetUnit?.Copy();
    commonDispelBuff.targetUnits = this.targetUnits?.Copy();
    commonDispelBuff.dispelType = this.dispelType;
    return (IComponent) commonDispelBuff;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.targetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPBeUnitList targetUnits = this.targetUnits;
    if (targetUnits == null)
      return;
    ((IReference) targetUnits).Release();
  }

  public override bool OnEnter()
  {
    if (this.targetUnit != null && this.targetUnit.Value != null)
      this.DispelBuffs(this.targetUnit.Value);
    if (this.targetUnits != null && this.targetUnits.Value != null && this.targetUnits.Value.Count > 0)
    {
      foreach (BeUnit unit in this.targetUnits.Value)
      {
        if (unit != null)
          this.DispelBuffs(unit);
      }
    }
    return true;
  }

  private void DispelBuffs(BeUnit unit)
  {
    BuffManager instance = Singleton<BuffManager>.instance;
    if (instance == null || unit == null)
      return;
    Dictionary<int, BuffUnit> buffs = instance.GetBuffs((IBuffTarget) unit);
    if (buffs == null || buffs.Count == 0)
      return;
    List<int> intList = new List<int>(buffs.Count);
    switch (this.dispelType)
    {
      case CommonDispelBuff.DispelType.All:
        using (Dictionary<int, BuffUnit>.Enumerator enumerator = buffs.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<int, BuffUnit> current = enumerator.Current;
            if (current.Value != null && current.Value.BuffSht != null)
            {
              switch (current.Value.BuffSht.BuffCategory)
              {
                case BuffCategory.Positive:
                case BuffCategory.Negative:
                  intList.Add(current.Key);
                  continue;
                default:
                  continue;
              }
            }
          }
          break;
        }
      case CommonDispelBuff.DispelType.Positive:
      case CommonDispelBuff.DispelType.Negative:
        BuffCategory buffCategory = this.dispelType == CommonDispelBuff.DispelType.Positive ? BuffCategory.Positive : BuffCategory.Negative;
        using (Dictionary<int, BuffUnit>.Enumerator enumerator = buffs.GetEnumerator())
        {
          while (enumerator.MoveNext())
          {
            KeyValuePair<int, BuffUnit> current = enumerator.Current;
            if (current.Value != null && current.Value.BuffSht != null && current.Value.BuffSht.BuffCategory == buffCategory)
              intList.Add(current.Key);
          }
          break;
        }
    }
    if (intList.Count <= 0)
      return;
    foreach (int buffID in intList)
      instance.RemoveBuff((IBuffTarget) unit, buffID);
  }

  public override bool OnExit() => true;

  public enum DispelType
  {
    All,
    Positive,
    Negative,
  }
}
