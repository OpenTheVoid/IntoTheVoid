// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBeUnitisNull
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBeUnitisNull : ConditionBase
{
  public SharedPBeUnit CheckTarget;
  public SharedPBool Trigger;
  public SharedPBool TriggerNull;

  public override void EditorInit()
  {
    this.CheckTarget = SharedPBeUnit.Acquire();
    this.Trigger = SharedPBool.Acquire();
    this.TriggerNull = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.CheckTarget?.SafeSetReferenceID(uid);
    this.Trigger?.SafeSetReferenceID(uid);
    this.TriggerNull?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPBeUnit checkTarget = this.CheckTarget;
    if (checkTarget != null)
      ((IReference) checkTarget).Release();
    SharedPBool trigger = this.Trigger;
    if (trigger != null)
      ((IReference) trigger).Release();
    SharedPBool triggerNull = this.TriggerNull;
    if (triggerNull == null)
      return;
    ((IReference) triggerNull).Release();
  }

  public override IConditionComponent Copy()
  {
    CondBeUnitisNull condBeUnitisNull = ReferencePool.Acquire<CondBeUnitisNull>();
    condBeUnitisNull.CheckTarget = this.CheckTarget?.Copy();
    condBeUnitisNull.Trigger = this.Trigger?.Copy();
    condBeUnitisNull.TriggerNull = this.TriggerNull?.Copy();
    return (IConditionComponent) condBeUnitisNull;
  }

  public override bool OnCondition()
  {
    int uid = this.beUnit.UID;
    SharedPBool triggerNull = this.TriggerNull;
    bool flag1 = triggerNull != null && triggerNull.Value;
    SharedPBool trigger = this.Trigger;
    bool flag2 = trigger != null && trigger.Value;
    BeUnit beUnit = this.CheckTarget?.GetValue(uid);
    if (beUnit == null)
      return flag1;
    return !beUnit.Invalid() ? !flag2 : flag2;
  }
}
