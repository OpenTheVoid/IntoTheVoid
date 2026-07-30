// Decompiled with JetBrains decompiler
// Type: ConditionOr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
public class ConditionOr : ConditionOperationBase
{
  public override bool IsStateless => true;

  protected override ConditionOperationBase NewChild()
  {
    return (ConditionOperationBase) ReferencePool.Acquire<ConditionOr>();
  }

  public override bool OnCondition()
  {
    for (int index = 0; index < this.condiAraay.Length; ++index)
    {
      if (this.condiAraay[index] != null && (!this.condiAraay[index].IsStateless ? this.condiAraay[index].OnCondition() : this.condiAraay[index].OnCondition(this.beUnit)))
        return true;
    }
    return false;
  }

  public override bool OnCondition(BaseUnit unit)
  {
    for (int index = 0; index < this.condiAraay.Length; ++index)
    {
      if (this.condiAraay[index] != null && this.condiAraay[index].OnCondition(unit))
        return true;
    }
    return false;
  }
}
