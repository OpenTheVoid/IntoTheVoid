// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarDecimal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarDecimal : Variable<Decimal>
{
  public static implicit operator VarDecimal(Decimal value)
  {
    VarDecimal varDecimal = ReferencePool.Acquire<VarDecimal>();
    varDecimal.Value = value;
    return varDecimal;
  }

  public static implicit operator Decimal(VarDecimal value) => value.Value;
}
