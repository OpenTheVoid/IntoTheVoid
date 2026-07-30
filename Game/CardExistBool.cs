// Decompiled with JetBrains decompiler
// Type: CardExistBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class CardExistBool : ConditionBase
{
  public SharedPBool R_Value;
  public SharedPBool CheckValue;

  public override void EditorInit()
  {
    this.R_Value = SharedPBool.Acquire();
    this.CheckValue = SharedPBool.Acquire();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override void Clear()
  {
  }

  public override bool OnCondition() => this.OnCondition(this.beUnit);

  public override bool OnCondition(BaseUnit unit)
  {
    this.UpdateBeUnit(unit);
    if (unit == null)
      return false;
    int uid = unit.UID;
    return this.R_Value.GetValue(uid) == this.CheckValue.GetValue(uid);
  }

  public override IConditionComponent Copy() => (IConditionComponent) this;
}
