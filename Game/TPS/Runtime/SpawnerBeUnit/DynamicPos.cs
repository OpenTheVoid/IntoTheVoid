// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SpawnerBeUnit.DynamicPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.SpawnerBeUnit;

public class DynamicPos : 
  IBeUnitSpawnerPos,
  IDynamicParams<IBeUnitSpawnerPos>,
  IDynamicReference,
  IDynamicCopy<IBeUnitSpawnerPos>,
  IReference,
  IDynamicEditorInit
{
  public DynSharedPVector3 StartDynamicPos;

  public void SafeSetReferenceID(int uid) => this.StartDynamicPos?.SafeSetReferenceID(uid);

  public IBeUnitSpawnerPos Copy()
  {
    DynamicPos dynamicPos = ReferencePool.Acquire<DynamicPos>();
    dynamicPos.StartDynamicPos = this.StartDynamicPos?.Copy();
    return (IBeUnitSpawnerPos) dynamicPos;
  }

  public void Clear()
  {
    DynSharedPVector3 startDynamicPos = this.StartDynamicPos;
    if (startDynamicPos == null)
      return;
    ((IReference) startDynamicPos).Release();
  }

  public Vector3 GetPos()
  {
    DynSharedPVector3 startDynamicPos = this.StartDynamicPos;
    return startDynamicPos == null ? Vector3.zero : startDynamicPos.Value;
  }

  public void EditorInit()
  {
  }
}
