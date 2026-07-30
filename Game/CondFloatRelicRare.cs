// Decompiled with JetBrains decompiler
// Type: CondFloatRelicRare
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;

#nullable disable
public class CondFloatRelicRare : CondFloatCheckerBase
{
  public CondFloatCheckerBase.Operator TheOperator = CondFloatCheckerBase.Operator.小于等于;
  public SharedPInt CheckValue;

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override float GetCheckerFloatValue(BaseUnit unit)
  {
    if (!(ConditionBase.GetOwnerFromUnit(unit) is EntityUnit ownerFromUnit))
      return -1f;
    BuffSht buffSht = Singleton<ExcelDataLoader>.instance.Get<BuffSht>(ownerFromUnit.GetAttrValueNoThousand(EntityAttr.AttrType.RelicID));
    return buffSht == null ? -1f : (float) buffSht.Rare;
  }

  protected override CondFloatCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override float GetCheckerFloatTarget(int uid) => (float) this.CheckValue.GetValue(uid);
}
