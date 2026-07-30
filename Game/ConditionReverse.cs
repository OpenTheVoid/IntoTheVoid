// Decompiled with JetBrains decompiler
// Type: ConditionReverse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
public class ConditionReverse : ConditionOperationBase
{
  public override bool IsStateless => true;

  protected override ConditionOperationBase NewChild()
  {
    return (ConditionOperationBase) ReferencePool.Acquire<ConditionReverse>();
  }

  public override bool OnCondition()
  {
    bool flag = true;
    for (int index = 0; index < this.condiAraay.Length; ++index)
    {
      if (this.condiAraay[index] != null)
      {
        if (this.condiAraay[index].IsStateless)
          flag &= this.condiAraay[index].OnCondition(this.beUnit);
        else
          flag &= this.condiAraay[index].OnCondition();
      }
    }
    return !flag;
  }

  public override bool OnCondition(BaseUnit unit)
  {
    bool flag = true;
    for (int index = 0; index < this.condiAraay.Length; ++index)
    {
      if (this.condiAraay[index] != null)
        flag &= this.condiAraay[index].OnCondition(unit);
    }
    return !flag;
  }
}
