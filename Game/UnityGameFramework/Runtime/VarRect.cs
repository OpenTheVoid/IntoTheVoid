// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarRect : Variable<Rect>
{
  public static implicit operator VarRect(Rect value)
  {
    VarRect varRect = ReferencePool.Acquire<VarRect>();
    varRect.Value = value;
    return varRect;
  }

  public static implicit operator Rect(VarRect value) => value.Value;
}
