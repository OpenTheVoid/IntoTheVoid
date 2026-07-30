// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.StringControlChild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class StringControlChild : ControlChildBase<string>
{
  public override IControlChildBase Copy()
  {
    StringControlChild stringControlChild = ReferencePool.Acquire<StringControlChild>();
    stringControlChild.Path = this.Path.Copy();
    stringControlChild.From = this.From.Copy();
    stringControlChild.To = this.To.Copy();
    return (IControlChildBase) stringControlChild;
  }

  protected override bool TryGetValue(out string value)
  {
    if (!this.From.TryGetValue(out value) || this.m_OldValue == value)
      return false;
    this.m_OldValue = value;
    return true;
  }
}
