// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityAngleOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityAngleOffset : 
  IEntityGetAfterRotation,
  IDynamicParams<IEntityGetAfterRotation>,
  IDynamicReference,
  IDynamicCopy<IEntityGetAfterRotation>,
  IReference,
  IDynamicEditorInit
{
  public SharedPVector3 vec;

  public void SafeSetReferenceID(int uid) => this.vec?.SafeSetReferenceID(uid);

  public IEntityGetAfterRotation Copy()
  {
    EntityAngleOffset entityAngleOffset = ReferencePool.Acquire<EntityAngleOffset>();
    entityAngleOffset.vec = this.vec?.Copy();
    return (IEntityGetAfterRotation) entityAngleOffset;
  }

  public void Clear()
  {
    SharedPVector3 vec = this.vec;
    if (vec == null)
      return;
    ((IReference) vec).Release();
  }

  public void ChangeRotation(ref Quaternion rotation)
  {
    if (this.vec == null)
      return;
    Quaternion quaternion = Quaternion.Euler(this.vec.Value);
    rotation = quaternion * rotation;
  }

  public void EditorInit()
  {
  }
}
