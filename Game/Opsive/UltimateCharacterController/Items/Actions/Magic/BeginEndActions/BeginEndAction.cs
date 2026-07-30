// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions.BeginEndAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.Scripting;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.BeginEndActions;

[Preserve]
[AllowDuplicateTypes]
[Serializable]
public abstract class BeginEndAction : StateObject
{
  protected MagicItem m_MagicItem;
  protected bool m_BeginAction;
  protected int m_Index;

  public virtual void Initialize(
    GameObject character,
    MagicItem magicItem,
    bool beginAction,
    int index)
  {
    this.Initialize(character);
    this.m_MagicItem = magicItem;
    this.m_BeginAction = beginAction;
    this.m_Index = index;
  }

  public virtual void Start(Transform origin)
  {
  }

  public virtual void Update()
  {
  }

  public virtual void Stop()
  {
  }

  public virtual void OnChangePerspectives(Transform origin)
  {
  }

  public virtual void OnDestroy()
  {
  }
}
