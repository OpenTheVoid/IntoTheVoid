// Decompiled with JetBrains decompiler
// Type: CommonInterface.TypePoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class TypePoint : IPoint, IDynamicReference, IDynamicCopy<IPoint>, IReference
{
  public SharedPBeUnit TargetUnit;
  public PointType pointType;

  public void SafeSetReferenceID(int uid) => this.TargetUnit?.SafeSetReferenceID(uid);

  public IPoint Copy()
  {
    TypePoint typePoint = ReferencePool.Acquire<TypePoint>();
    typePoint.TargetUnit = this.TargetUnit;
    typePoint.pointType = this.pointType;
    return (IPoint) typePoint;
  }

  public void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit == null)
      return;
    ((IReference) targetUnit).Release();
  }

  public Vector3 GetValue()
  {
    return this.TargetUnit?.GetValue()?.beObject.GetPointPos(this.pointType) ?? Vector3.zero;
  }
}
