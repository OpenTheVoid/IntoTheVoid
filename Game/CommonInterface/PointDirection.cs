// Decompiled with JetBrains decompiler
// Type: CommonInterface.PointDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class PointDirection : IDirection, IDynamicReference, IDynamicCopy<IDirection>, IReference
{
  public SharedPVector3 point;

  public void SafeSetReferenceID(int uid) => this.point?.SafeSetReferenceID(uid);

  public IDirection Copy()
  {
    PointDirection pointDirection = ReferencePool.Acquire<PointDirection>();
    pointDirection.point = this.point?.Copy();
    return (IDirection) pointDirection;
  }

  public void Clear()
  {
    SharedPVector3 point = this.point;
    if (point == null)
      return;
    ((IReference) point).Release();
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    if (this.point != null)
      return this.point.GetValue() - com.GetIStartPoint().GetValue<T>(com);
    LogManager.LogError("PointDirection：朝向的点位为空");
    return Vector3.zero;
  }
}
