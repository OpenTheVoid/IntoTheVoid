// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarBoolean
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarBoolean : Variable<bool>
{
  public static implicit operator VarBoolean(bool value)
  {
    VarBoolean varBoolean = ReferencePool.Acquire<VarBoolean>();
    varBoolean.Value = value;
    return varBoolean;
  }

  public static implicit operator bool(VarBoolean value) => value.Value;
}
