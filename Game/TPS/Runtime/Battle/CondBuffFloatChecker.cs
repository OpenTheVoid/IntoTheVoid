// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBuffFloatChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBuffFloatChecker : CondIntCheckerBase
{
  public SharedPInt BuffID;
  public CondIntCheckerBase.Operator TheOperator;
  public SharedPFloat BuffStack;
  public SharedPBeUnit CheckTarget;

  public override void EditorInit()
  {
    this.BuffID = SharedPInt.Acquire();
    this.BuffStack = SharedPFloat.Acquire();
    this.CheckTarget = SharedPBeUnit.Acquire();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override void Clear()
  {
  }

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override int GetCheckerIntValue(BaseUnit unit)
  {
    int uid = unit.UID;
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) (this.CheckTarget?.GetValue(uid) ?? ConditionBase.GetOwnerFromUnit(unit)), this.BuffID.GetValue(uid));
    return buff == null ? 0 : buff.buffLayer;
  }

  protected override CondIntCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override int GetCheckerIntTarget(int uid) => (int) this.BuffStack.GetValue(uid);
}
