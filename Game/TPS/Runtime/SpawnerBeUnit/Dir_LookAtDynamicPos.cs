// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.Dir_LookAtDynamicPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public class Dir_LookAtDynamicPos : 
  IBeUnitSpawnerRot,
  IDynamicParams<IBeUnitSpawnerRot>,
  IDynamicReference,
  IDynamicCopy<IBeUnitSpawnerRot>,
  IReference,
  IDynamicEditorInit
{
  public DynSharedPVector3 StartPos;
  public DynSharedPVector3 TargetPos;
  public DynSharedPVector3 RotationFix;

  public void SafeSetReferenceID(int uid)
  {
    this.StartPos?.SafeSetReferenceID(uid);
    this.TargetPos?.SafeSetReferenceID(uid);
    this.RotationFix?.SafeSetReferenceID(uid);
  }

  public IBeUnitSpawnerRot Copy()
  {
    Dir_LookAtDynamicPos lookAtDynamicPos = ReferencePool.Acquire<Dir_LookAtDynamicPos>();
    lookAtDynamicPos.StartPos = this.StartPos?.Copy();
    lookAtDynamicPos.TargetPos = this.TargetPos?.Copy();
    lookAtDynamicPos.RotationFix = this.RotationFix?.Copy();
    return (IBeUnitSpawnerRot) lookAtDynamicPos;
  }

  public void Clear()
  {
    DynSharedPVector3 startPos = this.StartPos;
    if (startPos != null)
      ((IReference) startPos).Release();
    DynSharedPVector3 targetPos = this.TargetPos;
    if (targetPos != null)
      ((IReference) targetPos).Release();
    DynSharedPVector3 rotationFix = this.RotationFix;
    if (rotationFix == null)
      return;
    ((IReference) rotationFix).Release();
  }

  public Quaternion GetRot()
  {
    if (this.TargetPos == null || this.StartPos == null)
      return Quaternion.identity;
    Quaternion rot = Quaternion.LookRotation(this.TargetPos.Value - this.StartPos.Value);
    ref Quaternion local = ref rot;
    Vector3 eulerAngles = local.eulerAngles;
    DynSharedPVector3 rotationFix = this.RotationFix;
    Vector3 vector3 = rotationFix != null ? rotationFix.Value : Vector3.zero;
    local.eulerAngles = eulerAngles + vector3;
    return rot;
  }

  public void EditorInit()
  {
  }
}
