// Decompiled with JetBrains decompiler
// Type: ConditionOperationBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public abstract class ConditionOperationBase : ConditionBase
{
  [SerializeField]
  protected ConditionBase[] condiAraay;

  public override BaseUnit beUnit
  {
    get => base.beUnit;
    set
    {
      base.beUnit = value;
      if (this.condiAraay == null)
        return;
      for (int index = 0; index < this.condiAraay.Length; ++index)
      {
        if (this.condiAraay[index] != null && !this.condiAraay[index].IsStateless)
          this.condiAraay[index].beUnit = value;
      }
    }
  }

  public override void OnAwake(int uid)
  {
    if (this.condiAraay == null)
      return;
    for (int index = 0; index < this.condiAraay.Length; ++index)
      this.condiAraay[index]?.OnAwake(uid);
  }

  public override void Clear()
  {
    if (this.condiAraay == null)
      return;
    for (int index = 0; index < this.condiAraay.Length; ++index)
    {
      ConditionBase reference = this.condiAraay[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
    GameFramework.Pool.ArrayPool<ConditionBase>.Shared.Return(this.condiAraay, true);
  }

  protected virtual ConditionOperationBase NewChild() => (ConditionOperationBase) null;

  public override IConditionComponent Copy()
  {
    ConditionOperationBase conditionOperationBase = this.NewChild();
    if (this.condiAraay != null)
    {
      conditionOperationBase.condiAraay = GameFramework.Pool.ArrayPool<ConditionBase>.Shared.Rent(this.condiAraay.Length);
      for (int index = 0; index < this.condiAraay.Length; ++index)
      {
        if (this.condiAraay[index] != null)
          conditionOperationBase.condiAraay[index] = (ConditionBase) this.condiAraay[index].Copy();
      }
    }
    return (IConditionComponent) conditionOperationBase;
  }

  public override bool OnCondition()
  {
    LogManager.LogError($"{this.beUnit.ExcelID}: 不要直接使用ConditionOperationBase这个条件，用And和Or代替");
    return false;
  }

  public override bool OnCondition(BaseUnit unit)
  {
    LogManager.LogError($"{unit?.ExcelID}: 不要直接使用ConditionOperationBase这个条件，用And和Or代替");
    return false;
  }
}
