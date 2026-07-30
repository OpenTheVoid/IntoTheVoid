// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.Dir_Dynamic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public class Dir_Dynamic : 
  IBeUnitSpawnerRot,
  IDynamicParams<IBeUnitSpawnerRot>,
  IDynamicReference,
  IDynamicCopy<IBeUnitSpawnerRot>,
  IReference,
  IDynamicEditorInit
{
  public DynSharedPVector3 Dir;
  public DynSharedPVector3 RotationFix;

  public void SafeSetReferenceID(int uid)
  {
    this.Dir?.SafeSetReferenceID(uid);
    this.RotationFix?.SafeSetReferenceID(uid);
  }

  public IBeUnitSpawnerRot Copy()
  {
    Dir_Dynamic dirDynamic = ReferencePool.Acquire<Dir_Dynamic>();
    dirDynamic.Dir = this.Dir?.Copy();
    dirDynamic.RotationFix = this.RotationFix?.Copy();
    return (IBeUnitSpawnerRot) dirDynamic;
  }

  public void Clear()
  {
    DynSharedPVector3 dir = this.Dir;
    if (dir != null)
      ((IReference) dir).Release();
    DynSharedPVector3 rotationFix = this.RotationFix;
    if (rotationFix == null)
      return;
    ((IReference) rotationFix).Release();
  }

  public Quaternion GetRot()
  {
    if (this.Dir == null)
      return Quaternion.identity;
    Quaternion rot = Quaternion.LookRotation(this.Dir.Value);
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
