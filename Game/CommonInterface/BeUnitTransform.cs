// Decompiled with JetBrains decompiler
// Type: CommonInterface.BeUnitTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CommonInterface;

public class BeUnitTransform : ITransform, IDynamicReference, IDynamicCopy<ITransform>, IReference
{
  public SharedPBeUnit Unit;

  public void SafeSetReferenceID(int uid) => this.Unit?.SafeSetReferenceID(uid);

  public ITransform Copy()
  {
    BeUnitTransform beUnitTransform = ReferencePool.Acquire<BeUnitTransform>();
    beUnitTransform.Unit = this.Unit?.Copy();
    return (ITransform) beUnitTransform;
  }

  public void Clear()
  {
    SharedPBeUnit unit = this.Unit;
    if (unit == null)
      return;
    ((IReference) unit).Release();
  }

  public Transform GetValue() => this.Unit?.Value?.beObject.transform;
}
