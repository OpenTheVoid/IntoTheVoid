// Decompiled with JetBrains decompiler
// Type: CommonInterface.TargetDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class TargetDirection : IDirection, IDynamicReference, IDynamicCopy<IDirection>, IReference
{
  public SharedPBeUnit targetUnit;
  public TPSData.PointType pointType;

  public void SafeSetReferenceID(int uid) => this.targetUnit?.SafeSetReferenceID(uid);

  public IDirection Copy()
  {
    TargetDirection targetDirection = ReferencePool.Acquire<TargetDirection>();
    targetDirection.targetUnit = this.targetUnit?.Copy();
    targetDirection.pointType = this.pointType;
    return (IDirection) targetDirection;
  }

  public void Clear()
  {
    SharedPBeUnit targetUnit = this.targetUnit;
    if (targetUnit == null)
      return;
    ((IReference) targetUnit).Release();
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    return this.targetUnit == null || this.targetUnit.Value == null || (Object) this.targetUnit.Value.beObject == (Object) null ? Vector3.zero : this.targetUnit.Value.beObject.GetPointPos(this.pointType) - com.GetIStartPoint().GetValue<T>(com);
  }
}
