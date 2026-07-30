// Decompiled with JetBrains decompiler
// Type: CommonInterface.BeUnitTypeTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class BeUnitTypeTransform : 
  ITransform,
  IDynamicReference,
  IDynamicCopy<ITransform>,
  IReference
{
  public SharedPBeUnit Unit;
  public PointType pointType;

  public void SafeSetReferenceID(int uid) => this.Unit?.SafeSetReferenceID(uid);

  public ITransform Copy()
  {
    BeUnitTypeTransform unitTypeTransform = ReferencePool.Acquire<BeUnitTypeTransform>();
    unitTypeTransform.Unit = this.Unit;
    unitTypeTransform.pointType = this.pointType;
    return (ITransform) unitTypeTransform;
  }

  public void Clear()
  {
    SharedPBeUnit unit = this.Unit;
    if (unit == null)
      return;
    ((IReference) unit).Release();
  }

  public Transform GetValue()
  {
    GameObject pointGameObject = this.Unit?.GetValue()?.beObject.GetPointGameObject(this.pointType);
    return !(bool) (Object) pointGameObject ? (Transform) null : pointGameObject.transform;
  }
}
