// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SharedPVector3 : SharedParams<Vector3>
{
  public static SharedPVector3 Acquire() => ReferencePool.Acquire<SharedPVector3>();

  public static SharedPVector3 Acquire(Vector3 value)
  {
    SharedPVector3 sharedPvector3 = ReferencePool.Acquire<SharedPVector3>();
    sharedPvector3.SetValue(value);
    return sharedPvector3;
  }

  public SharedPVector3 Copy()
  {
    return this.CopyToParam<SharedPVector3>(ReferencePool.Acquire<SharedPVector3>());
  }

  public override SharedParams<Vector3> CopySelf()
  {
    return (SharedParams<Vector3>) this.CopyToParam<SharedPVector3>(ReferencePool.Acquire<SharedPVector3>());
  }
}
