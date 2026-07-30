// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityChangeUpward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityChangeUpward : 
  IEntityGetAfterRotation,
  IDynamicParams<IEntityGetAfterRotation>,
  IDynamicReference,
  IDynamicCopy<IEntityGetAfterRotation>,
  IReference,
  IDynamicEditorInit
{
  public SharedPVector3 upward;

  public void SafeSetReferenceID(int uid) => this.upward?.SafeSetReferenceID(uid);

  public IEntityGetAfterRotation Copy()
  {
    EntityChangeUpward entityChangeUpward = ReferencePool.Acquire<EntityChangeUpward>();
    entityChangeUpward.upward = this.upward?.Copy();
    return (IEntityGetAfterRotation) entityChangeUpward;
  }

  public void Clear()
  {
    SharedPVector3 upward = this.upward;
    if (upward == null)
      return;
    ((IReference) upward).Release();
  }

  public void ChangeRotation(ref Quaternion rotation)
  {
    if (this.upward == null)
      return;
    rotation = Quaternion.FromToRotation(rotation * Vector3.up, this.upward.Value) * rotation;
  }

  public void EditorInit()
  {
  }
}
