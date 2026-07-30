// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarColor32
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarColor32 : Variable<Color32>
{
  public static implicit operator VarColor32(Color32 value)
  {
    VarColor32 varColor32 = ReferencePool.Acquire<VarColor32>();
    varColor32.Value = value;
    return varColor32;
  }

  public static implicit operator Color32(VarColor32 value) => value.Value;
}
