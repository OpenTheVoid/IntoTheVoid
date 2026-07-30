// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitForward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BeUnitForward : 
  ITarget,
  IDynamicParams<ITarget>,
  IDynamicReference,
  IDynamicCopy<ITarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnit DynamicBeUnit;
  public SharedPFloat Distance;

  public void SafeSetReferenceID(int uid)
  {
    this.DynamicBeUnit?.SafeSetReferenceID(uid);
    this.Distance?.SafeSetReferenceID(uid);
  }

  public ITarget Copy()
  {
    BeUnitForward beUnitForward = ReferencePool.Acquire<BeUnitForward>();
    beUnitForward.DynamicBeUnit = this.DynamicBeUnit?.Copy();
    beUnitForward.Distance = this.Distance?.Copy();
    return (ITarget) beUnitForward;
  }

  public void Clear()
  {
    SharedPBeUnit dynamicBeUnit = this.DynamicBeUnit;
    if (dynamicBeUnit != null)
      ((IReference) dynamicBeUnit).Release();
    SharedPFloat distance = this.Distance;
    if (distance == null)
      return;
    ((IReference) distance).Release();
  }

  public bool GetTargetPos(ref BeUnit beUnit, ref Vector3 pos, ref GameObject targetGameObject)
  {
    beUnit = this.DynamicBeUnit?.Value ?? (BeUnit) null;
    if (this.DynamicBeUnit == null || this.DynamicBeUnit.Value == null || (Object) this.DynamicBeUnit.Value.beObject == (Object) null)
    {
      pos = Vector3.zero;
      return false;
    }
    Transform transform = this.DynamicBeUnit.Value.beObject.transform;
    ref Vector3 local = ref pos;
    Vector3 position = transform.position;
    Vector3 forward = transform.forward;
    SharedPFloat distance = this.Distance;
    double num = distance != null ? (double) distance.Value : 0.0;
    Vector3 vector3_1 = forward * (float) num;
    Vector3 vector3_2 = position + vector3_1;
    local = vector3_2;
    return true;
  }

  public void EditorInit()
  {
  }
}
