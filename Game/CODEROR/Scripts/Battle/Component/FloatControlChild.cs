// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.FloatControlChild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class FloatControlChild : ControlChildBase<float>
{
  public override IControlChildBase Copy()
  {
    FloatControlChild floatControlChild = ReferencePool.Acquire<FloatControlChild>();
    floatControlChild.Path = this.Path.Copy();
    floatControlChild.From = this.From.Copy();
    floatControlChild.To = this.To.Copy();
    return (IControlChildBase) floatControlChild;
  }

  protected override bool TryGetValue(out float value)
  {
    if (!this.From.TryGetValue(out value) || (double) Math.Abs(this.m_OldValue - value) < 0.0099999997764825821)
      return false;
    this.m_OldValue = value;
    return true;
  }
}
