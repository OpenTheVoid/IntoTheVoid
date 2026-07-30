// Decompiled with JetBrains decompiler
// Type: CommonInterface.BeUnitPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class BeUnitPoint : IPoint, IDynamicReference, IDynamicCopy<IPoint>, IReference
{
  public SharedPBeUnit Unit;

  public void SafeSetReferenceID(int uid) => this.Unit?.SafeSetReferenceID(uid);

  public IPoint Copy()
  {
    BeUnitPoint beUnitPoint = ReferencePool.Acquire<BeUnitPoint>();
    beUnitPoint.Unit = this.Unit?.Copy();
    return (IPoint) beUnitPoint;
  }

  public void Clear()
  {
    SharedPBeUnit unit = this.Unit;
    if (unit == null)
      return;
    ((IReference) unit).Release();
  }

  public Vector3 GetValue() => this.Unit?.Value?.beObject.transform.position ?? Vector3.zero;
}
