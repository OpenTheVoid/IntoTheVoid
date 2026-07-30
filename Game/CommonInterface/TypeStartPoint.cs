// Decompiled with JetBrains decompiler
// Type: CommonInterface.TypeStartPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class TypeStartPoint : IStartPoint, IDynamicReference, IDynamicCopy<IStartPoint>, IReference
{
  public TargetType targetType;
  public TPSData.PointType pointType;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IStartPoint Copy()
  {
    TypeStartPoint typeStartPoint = ReferencePool.Acquire<TypeStartPoint>();
    typeStartPoint.targetType = this.targetType;
    typeStartPoint.pointType = this.pointType;
    return (IStartPoint) typeStartPoint;
  }

  public void Clear()
  {
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(com.Caster, com.Self, this.targetType);
    return unitByType == null ? com.Owner.beObject.GetPointPos(this.pointType) : unitByType.beObject.GetPointPos(this.pointType);
  }
}
