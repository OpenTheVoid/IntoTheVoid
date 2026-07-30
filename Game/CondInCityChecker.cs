// Decompiled with JetBrains decompiler
// Type: CondInCityChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CondInCityChecker : ConditionBase
{
  public CondInCityChecker.Operator TheOperator;
  public SharedPBool CheckValue;

  public override void EditorInit() => this.CheckValue = SharedPBool.Acquire();

  public override void OnAwake(int uid) => this.CheckValue?.SafeSetReferenceID(uid);

  public override void Clear()
  {
    SharedPBool checkValue = this.CheckValue;
    if (checkValue == null)
      return;
    ((IReference) checkValue).Release();
  }

  public override bool OnCondition()
  {
    bool inCity = LevelManager.InCity;
    bool flag;
    switch (this.TheOperator)
    {
      case CondInCityChecker.Operator.等于:
        flag = inCity == this.CheckValue.Value;
        break;
      case CondInCityChecker.Operator.不等于:
        flag = inCity != this.CheckValue.Value;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  public override IConditionComponent Copy()
  {
    CondInCityChecker condInCityChecker = ReferencePool.Acquire<CondInCityChecker>();
    condInCityChecker.CheckValue = this.CheckValue?.Copy();
    return (IConditionComponent) condInCityChecker;
  }

  public enum Operator
  {
    等于,
    不等于,
  }
}
