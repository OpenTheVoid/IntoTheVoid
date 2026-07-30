// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntitySearchBySphere
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntitySearchBySphere : 
  ITrackSearchCondition,
  IDynamicParams<ITrackSearchCondition>,
  IDynamicReference,
  IDynamicCopy<ITrackSearchCondition>,
  IReference,
  IDynamicEditorInit
{
  public SharedPFloat Radius;

  public void SafeSetReferenceID(int uid) => this.Radius?.SafeSetReferenceID(uid);

  public ITrackSearchCondition Copy()
  {
    EntitySearchBySphere entitySearchBySphere = ReferencePool.Acquire<EntitySearchBySphere>();
    entitySearchBySphere.Radius = this.Radius?.Copy();
    return (ITrackSearchCondition) entitySearchBySphere;
  }

  public void Clear()
  {
    SharedPFloat radius = this.Radius;
    if (radius == null)
      return;
    ((IReference) radius).Release();
  }

  public bool CanSearch(Transform entity, Vector3 targetPos)
  {
    if ((Object) entity == (Object) null)
      return false;
    float num = 0.0f;
    if (this.Radius != null)
      num = this.Radius.Value;
    Vector3 position = entity.position;
    return (double) Vector3.Distance(targetPos, position) < (double) num;
  }

  public void EditorInit()
  {
  }
}
