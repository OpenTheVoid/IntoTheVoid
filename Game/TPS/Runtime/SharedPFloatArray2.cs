// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPFloatArray2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class SharedPFloatArray2 : SharedParams<float[]>
{
  public static SharedPFloatArray2 Acquire() => ReferencePool.Acquire<SharedPFloatArray2>();

  public SharedPFloatArray2 Copy()
  {
    return this.CopyToParam<SharedPFloatArray2>(ReferencePool.Acquire<SharedPFloatArray2>());
  }

  public override SharedParams<float[]> CopySelf()
  {
    return (SharedParams<float[]>) this.CopyToParam<SharedPFloatArray2>(ReferencePool.Acquire<SharedPFloatArray2>());
  }
}
