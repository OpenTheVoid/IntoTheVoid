// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISelectGameObjectFunc.DynamicBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.ISelectGameObjectFunc;

public class DynamicBeUnit : 
  ITargetObject,
  IDynamicParams<ITargetObject>,
  IDynamicReference,
  IDynamicCopy<ITargetObject>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnit dynamicTarget;
  public PointType pointType;

  public void SafeSetReferenceID(int uid) => this.dynamicTarget?.SafeSetReferenceID(uid);

  public ITargetObject Copy()
  {
    DynamicBeUnit dynamicBeUnit = ReferencePool.Acquire<DynamicBeUnit>();
    dynamicBeUnit.dynamicTarget = this.dynamicTarget?.Copy();
    dynamicBeUnit.pointType = this.pointType;
    return (ITargetObject) dynamicBeUnit;
  }

  public void Clear()
  {
    SharedPBeUnit dynamicTarget = this.dynamicTarget;
    if (dynamicTarget == null)
      return;
    ((IReference) dynamicTarget).Release();
  }

  public bool TryGetTargetPosition(EntityUnit entityUnit, out Vector3 targetPos)
  {
    targetPos = Vector3.zero;
    if (this.dynamicTarget?.Value == null || (Object) this.dynamicTarget.Value.beObject == (Object) null || this.dynamicTarget.Value.Invalid())
      return false;
    GameObject pointGameObject = this.dynamicTarget.Value.beObject.GetPointGameObject(this.pointType);
    if ((Object) pointGameObject == (Object) null)
      return false;
    targetPos = pointGameObject.transform.position;
    return true;
  }

  public void EditorInit()
  {
  }
}
