// Decompiled with JetBrains decompiler
// Type: CommonInterface.Vector3Direction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class Vector3Direction : IDirection, IDynamicReference, IDynamicCopy<IDirection>, IReference
{
  public SharedPVector3 direction;

  public void SafeSetReferenceID(int uid) => this.direction?.SafeSetReferenceID(uid);

  public IDirection Copy()
  {
    Vector3Direction vector3Direction = ReferencePool.Acquire<Vector3Direction>();
    vector3Direction.direction = this.direction?.Copy();
    return (IDirection) vector3Direction;
  }

  public void Clear()
  {
    SharedPVector3 direction = this.direction;
    if (direction == null)
      return;
    ((IReference) direction).Release();
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    SharedPVector3 direction = this.direction;
    return direction == null ? Vector3.zero : direction.GetValue();
  }
}
