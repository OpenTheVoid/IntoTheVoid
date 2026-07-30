// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarString : Variable<string>
{
  public static implicit operator VarString(string value)
  {
    VarString varString = ReferencePool.Acquire<VarString>();
    varString.Value = value;
    return varString;
  }

  public static implicit operator string(VarString value) => value.Value;
}
