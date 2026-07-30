// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DynamicPos : 
  ITarget,
  IDynamicParams<ITarget>,
  IDynamicReference,
  IDynamicCopy<ITarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPVector3 dynamicTarget;

  public void SafeSetReferenceID(int uid) => this.dynamicTarget?.SafeSetReferenceID(uid);

  public ITarget Copy()
  {
    DynamicPos dynamicPos = ReferencePool.Acquire<DynamicPos>();
    dynamicPos.dynamicTarget = this.dynamicTarget?.Copy();
    return (ITarget) dynamicPos;
  }

  public void Clear()
  {
    SharedPVector3 dynamicTarget = this.dynamicTarget;
    if (dynamicTarget == null)
      return;
    ((IReference) dynamicTarget).Release();
  }

  public bool GetTargetPos(ref BeUnit beUnit, ref Vector3 pos, ref GameObject targetGameObject)
  {
    if (this.dynamicTarget == null)
      return false;
    beUnit = (BeUnit) null;
    pos = this.dynamicTarget.Value;
    return true;
  }

  public void EditorInit()
  {
  }
}
