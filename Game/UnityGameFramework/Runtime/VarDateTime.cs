// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarDateTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarDateTime : Variable<DateTime>
{
  public static implicit operator VarDateTime(DateTime value)
  {
    VarDateTime varDateTime = ReferencePool.Acquire<VarDateTime>();
    varDateTime.Value = value;
    return varDateTime;
  }

  public static implicit operator DateTime(VarDateTime value) => value.Value;
}
