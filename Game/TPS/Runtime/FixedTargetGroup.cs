// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FixedTargetGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class FixedTargetGroup : 
  ITarget,
  IDynamicParams<ITarget>,
  IDynamicReference,
  IDynamicCopy<ITarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnitList targetGroup;
  public PointType pointType;

  public void SafeSetReferenceID(int uid) => this.targetGroup?.SafeSetReferenceID(uid);

  public ITarget Copy()
  {
    FixedTargetGroup fixedTargetGroup = ReferencePool.Acquire<FixedTargetGroup>();
    fixedTargetGroup.targetGroup = this.targetGroup?.Copy();
    fixedTargetGroup.pointType = this.pointType;
    return (ITarget) fixedTargetGroup;
  }

  public void Clear()
  {
    SharedPBeUnitList targetGroup = this.targetGroup;
    if (targetGroup == null)
      return;
    ((IReference) targetGroup).Release();
  }

  public bool GetTargetPos(ref BeUnit beUnit, ref Vector3 pos, ref GameObject targetGameObject)
  {
    if (this.targetGroup?.Value == null || this.targetGroup.Value.Count <= 0)
      return false;
    beUnit = this.targetGroup.Value[0];
    pos = beUnit.beObject.GetPointPos(this.pointType);
    return true;
  }

  public void EditorInit()
  {
  }
}
