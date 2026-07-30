// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameObjectTargetGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class GameObjectTargetGroup : 
  ITarget,
  IDynamicParams<ITarget>,
  IDynamicReference,
  IDynamicCopy<ITarget>,
  IReference,
  IDynamicEditorInit
{
  public SharedPGameObject GameObject;

  public void SafeSetReferenceID(int uid) => this.GameObject?.SafeSetReferenceID(uid);

  public ITarget Copy()
  {
    GameObjectTargetGroup objectTargetGroup = ReferencePool.Acquire<GameObjectTargetGroup>();
    objectTargetGroup.GameObject = this.GameObject?.Copy();
    return (ITarget) objectTargetGroup;
  }

  public void Clear()
  {
    SharedPGameObject gameObject = this.GameObject;
    if (gameObject == null)
      return;
    ((IReference) gameObject).Release();
  }

  public bool GetTargetPos(ref BeUnit beUnit, ref Vector3 pos, ref UnityEngine.GameObject targetGameObject)
  {
    if (this.GameObject == null || (Object) this.GameObject.Value == (Object) null)
      return false;
    targetGameObject = this.GameObject.Value;
    beUnit = this.GameObject.Value.TryGetBeUnit();
    pos = this.GameObject.Value.transform.position;
    return true;
  }

  public void EditorInit()
  {
  }
}
