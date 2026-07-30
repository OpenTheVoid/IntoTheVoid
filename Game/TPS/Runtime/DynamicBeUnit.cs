// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DynamicBeUnit : 
  ITarget,
  IDynamicParams<ITarget>,
  IDynamicReference,
  IDynamicCopy<ITarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnit dynamicTarget;
  public PointType pointType;

  public void SafeSetReferenceID(int uid) => this.dynamicTarget?.SafeSetReferenceID(uid);

  public ITarget Copy()
  {
    DynamicBeUnit dynamicBeUnit = ReferencePool.Acquire<DynamicBeUnit>();
    dynamicBeUnit.dynamicTarget = this.dynamicTarget?.Copy();
    dynamicBeUnit.pointType = this.pointType;
    return (ITarget) dynamicBeUnit;
  }

  public void Clear()
  {
    SharedPBeUnit dynamicTarget = this.dynamicTarget;
    if (dynamicTarget == null)
      return;
    ((IReference) dynamicTarget).Release();
  }

  public bool GetTargetPos(ref BeUnit beUnit, ref Vector3 pos, ref GameObject targetGameObject)
  {
    if (this.dynamicTarget == null || this.dynamicTarget.Value == null)
      return false;
    beUnit = this.dynamicTarget.Value;
    pos = this.dynamicTarget?.Value?.beObject?.GetPointPos(this.pointType) ?? Vector3.positiveInfinity;
    return true;
  }

  public void EditorInit()
  {
  }
}
