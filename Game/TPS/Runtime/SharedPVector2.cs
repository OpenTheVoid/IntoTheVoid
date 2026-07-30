// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPVector2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SharedPVector2 : SharedParams<Vector2>
{
  public static SharedPVector2 Acquire() => ReferencePool.Acquire<SharedPVector2>();

  public static SharedPVector2 Acquire(Vector2 value)
  {
    SharedPVector2 sharedPvector2 = ReferencePool.Acquire<SharedPVector2>();
    sharedPvector2.SetValue(value);
    return sharedPvector2;
  }

  public SharedPVector2 Copy()
  {
    return this.CopyToParam<SharedPVector2>(ReferencePool.Acquire<SharedPVector2>());
  }

  public override SharedParams<Vector2> CopySelf()
  {
    return (SharedParams<Vector2>) this.CopyToParam<SharedPVector2>(ReferencePool.Acquire<SharedPVector2>());
  }
}
