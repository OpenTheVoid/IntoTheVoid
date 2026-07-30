// Decompiled with JetBrains decompiler
// Type: ControlFollow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Game;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
public class ControlFollow : 
  IControlComponent,
  IDynamicParams<IControlComponent>,
  IDynamicReference,
  IDynamicCopy<IControlComponent>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBool Enable;

  public void SafeSetReferenceID(int uid) => this.Enable?.SafeSetReferenceID(uid);

  public IControlComponent Copy()
  {
    ControlFollow controlFollow = ReferencePool.Acquire<ControlFollow>();
    controlFollow.Enable = this.Enable?.Copy();
    return (IControlComponent) controlFollow;
  }

  public void Clear()
  {
    SharedPBool enable = this.Enable;
    if (enable == null)
      return;
    ((IReference) enable).Release();
  }

  public void Invoke(EntityUnit entityUnit)
  {
    if ((Object) entityUnit.beObject == (Object) null)
      return;
    ParentConstraint cachedComponent = GameObjectExtensions.GetCachedComponent<ParentConstraint>(entityUnit.beObject.gameObject);
    if (!((Object) cachedComponent != (Object) null))
      return;
    ParentConstraint parentConstraint = cachedComponent;
    SharedPBool enable = this.Enable;
    int num = enable != null ? (enable.Value ? 1 : 0) : 0;
    parentConstraint.enabled = num != 0;
  }

  public void EditorInit()
  {
  }
}
