// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarChar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarChar : Variable<char>
{
  public static implicit operator VarChar(char value)
  {
    VarChar varChar = ReferencePool.Acquire<VarChar>();
    varChar.Value = value;
    return varChar;
  }

  public static implicit operator char(VarChar value) => value.Value;
}
