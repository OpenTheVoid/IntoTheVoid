// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBuffFlagChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBuffFlagChecker : ConditionBase
{
  public BuffFlag BuffFlag;
  public SharedPBeUnit CheckTarget;

  public override void OnAwake(int uid) => this.CheckTarget?.SafeSetReferenceID(uid);

  public override bool OnCondition()
  {
    BeUnit target = this.CheckTarget?.Value ?? this.GetOwnerFromUnit();
    if (target == null)
      return false;
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.GetInstance().GetBuffs((IBuffTarget) target);
    if (buffs == null || buffs.Count == 0)
      return false;
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in buffs)
    {
      if (keyValuePair.Value != null && ((InfinityFlags<BuffFlag>) this.BuffFlag & keyValuePair.Value.BuffFlag) != 0)
        return true;
    }
    return false;
  }

  public override void Clear()
  {
    SharedPBeUnit checkTarget = this.CheckTarget;
    if (checkTarget == null)
      return;
    ((IReference) checkTarget).Release();
  }

  public override IConditionComponent Copy()
  {
    CondBuffFlagChecker condBuffFlagChecker = ReferencePool.Acquire<CondBuffFlagChecker>();
    condBuffFlagChecker.BuffFlag = this.BuffFlag;
    condBuffFlagChecker.CheckTarget = this.CheckTarget?.Copy();
    return (IConditionComponent) condBuffFlagChecker;
  }
}
