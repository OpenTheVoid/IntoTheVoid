// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.IntControlChild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class IntControlChild : ControlChildBase<int>
{
  public override IControlChildBase Copy()
  {
    IntControlChild intControlChild = ReferencePool.Acquire<IntControlChild>();
    intControlChild.Path = this.Path.Copy();
    intControlChild.From = this.From.Copy();
    intControlChild.To = this.To.Copy();
    return (IControlChildBase) intControlChild;
  }

  protected override bool TryGetValue(out int value)
  {
    if (!this.From.TryGetValue(out value) || this.m_OldValue == value)
      return false;
    this.m_OldValue = value;
    return true;
  }
}
