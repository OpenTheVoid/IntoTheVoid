// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISelectGameObjectFunc.RandomTargetGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.ISelectGameObjectFunc;

public class RandomTargetGroup : 
  ITargetObject,
  IDynamicParams<ITargetObject>,
  IDynamicReference,
  IDynamicCopy<ITargetObject>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnitList targetGroup;
  public PointType pointType;

  public void SafeSetReferenceID(int uid) => this.targetGroup?.SafeSetReferenceID(uid);

  public ITargetObject Copy()
  {
    RandomTargetGroup randomTargetGroup = ReferencePool.Acquire<RandomTargetGroup>();
    randomTargetGroup.targetGroup = this.targetGroup?.Copy();
    randomTargetGroup.pointType = this.pointType;
    return (ITargetObject) randomTargetGroup;
  }

  public void Clear()
  {
    SharedPBeUnitList targetGroup = this.targetGroup;
    if (targetGroup == null)
      return;
    ((IReference) targetGroup).Release();
  }

  public bool TryGetTargetPosition(EntityUnit entityUnit, out Vector3 targetPos)
  {
    targetPos = Vector3.zero;
    if (this.targetGroup == null || this.targetGroup.Value == null || this.targetGroup.Value.Count == 0)
      return false;
    BeUnit beUnit = this.targetGroup.Value[Random.Range(0, this.targetGroup.Value.Count - 1)];
    if (beUnit == null || (Object) beUnit.beObject == (Object) null)
      return false;
    GameObject pointGameObject = beUnit.beObject.GetPointGameObject(this.pointType);
    if ((Object) pointGameObject == (Object) null)
      return false;
    targetPos = pointGameObject.transform.position;
    return true;
  }

  public void EditorInit()
  {
  }
}
