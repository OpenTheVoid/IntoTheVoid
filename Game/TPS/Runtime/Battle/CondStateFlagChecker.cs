// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondStateFlagChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondStateFlagChecker : ConditionBase
{
  public StateFlag StateFlag;
  public SharedPBeUnit CheckTarget;

  public override void OnAwake(int uid) => this.CheckTarget?.SafeSetReferenceID(uid);

  public override bool OnCondition()
  {
    BeUnit self = this.CheckTarget?.Value ?? this.GetOwnerFromUnit();
    return self != null && self.HasState(this.StateFlag);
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
    CondStateFlagChecker stateFlagChecker = ReferencePool.Acquire<CondStateFlagChecker>();
    stateFlagChecker.StateFlag = this.StateFlag;
    stateFlagChecker.CheckTarget = this.CheckTarget?.Copy();
    return (IConditionComponent) stateFlagChecker;
  }
}
