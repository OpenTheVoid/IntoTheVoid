// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarColor : Variable<Color>
{
  public static implicit operator VarColor(Color value)
  {
    VarColor varColor = ReferencePool.Acquire<VarColor>();
    varColor.Value = value;
    return varColor;
  }

  public static implicit operator Color(VarColor value) => value.Value;
}
