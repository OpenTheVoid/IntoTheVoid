// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityStartPosOffsetBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityStartPosOffsetBase : 
  IEntityStartPosOffset,
  IDynamicParams<IEntityStartPosOffset>,
  IDynamicReference,
  IDynamicCopy<IEntityStartPosOffset>,
  IReference,
  IDynamicEditorInit
{
  public DynSharedPVector3 Offset;

  public void SafeSetReferenceID(int uid) => this.Offset?.SafeSetReferenceID(uid);

  public IEntityStartPosOffset Copy()
  {
    EntityStartPosOffsetBase startPosOffsetBase = ReferencePool.Acquire<EntityStartPosOffsetBase>();
    startPosOffsetBase.Offset = this.Offset?.Copy();
    return (IEntityStartPosOffset) startPosOffsetBase;
  }

  public void Clear()
  {
    DynSharedPVector3 offset = this.Offset;
    if (offset == null)
      return;
    ((IReference) offset).Release();
  }

  public Vector3 OffsetPos()
  {
    DynSharedPVector3 offset = this.Offset;
    return offset == null ? Vector3.zero : offset.Value;
  }

  public void EditorInit()
  {
  }
}
