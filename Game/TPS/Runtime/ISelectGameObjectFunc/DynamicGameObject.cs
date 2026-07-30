// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISelectGameObjectFunc.DynamicGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.ISelectGameObjectFunc;

public class DynamicGameObject : 
  ITargetObject,
  IDynamicParams<ITargetObject>,
  IDynamicReference,
  IDynamicCopy<ITargetObject>,
  IReference,
  IDynamicEditorInit
{
  public SharedPGameObject dynamicTarget;

  public void SafeSetReferenceID(int uid) => this.dynamicTarget?.SafeSetReferenceID(uid);

  public ITargetObject Copy()
  {
    DynamicGameObject dynamicGameObject = ReferencePool.Acquire<DynamicGameObject>();
    dynamicGameObject.dynamicTarget = this.dynamicTarget?.Copy();
    return (ITargetObject) dynamicGameObject;
  }

  public void Clear()
  {
    SharedPGameObject dynamicTarget = this.dynamicTarget;
    if (dynamicTarget == null)
      return;
    ((IReference) dynamicTarget).Release();
  }

  public bool TryGetTargetPosition(EntityUnit entityUnit, out Vector3 targetPos)
  {
    targetPos = Vector3.zero;
    GameObject gameObject = this.dynamicTarget?.Value;
    if ((Object) gameObject == (Object) null)
      return false;
    targetPos = gameObject.transform.position;
    return true;
  }

  public void EditorInit()
  {
  }
}
