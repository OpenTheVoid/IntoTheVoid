// Decompiled with JetBrains decompiler
// Type: CommonInterface.BeUnitStartPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class BeUnitStartPoint : IStartPoint, IDynamicReference, IDynamicCopy<IStartPoint>, IReference
{
  public SharedPBeUnit unit;

  public void SafeSetReferenceID(int uid) => this.unit?.SafeSetReferenceID(uid);

  public IStartPoint Copy()
  {
    BeUnitStartPoint beUnitStartPoint = ReferencePool.Acquire<BeUnitStartPoint>();
    beUnitStartPoint.unit = this.unit?.Copy();
    return (IStartPoint) beUnitStartPoint;
  }

  public void Clear()
  {
    SharedPBeUnit unit = this.unit;
    if (unit == null)
      return;
    ((IReference) unit).Release();
  }

  public Vector3 GetValue<T>(T com) where T : CommonComponentBase, ICommonRaycastDir
  {
    return this.unit?.Value?.beObject.transform.position ?? Vector3.zero;
  }
}
