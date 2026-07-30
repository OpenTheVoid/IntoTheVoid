// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.CastAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.Scripting;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[AllowDuplicateTypes]
[Preserve]
[Serializable]
public abstract class CastAction : StateObject
{
  [Tooltip("The delay to start the cast after the item has been used.")]
  [HideInInspector]
  [SerializeField]
  protected float m_Delay;
  protected GameObject m_GameObject;
  protected MagicItem m_MagicItem;
  protected int m_Index;
  protected uint m_CastID;

  public float Delay
  {
    get => this.m_Delay;
    set => this.m_Delay = value;
  }

  public uint CastID
  {
    get => this.m_CastID;
    set => this.m_CastID = value;
  }

  public virtual void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    this.Initialize(character);
    this.m_GameObject = character;
    this.m_MagicItem = magicItem;
    this.m_Index = index;
  }

  public virtual void Awake()
  {
  }

  public virtual bool IsValidTargetPosition(Vector3 position, Vector3 normal) => true;

  public abstract void Cast(Transform origin, Vector3 direction, Vector3 targetPosition);

  public virtual void WillStop()
  {
  }

  public void Stop(uint castID)
  {
    this.m_CastID = castID;
    this.Stop();
  }

  public virtual void Stop() => this.m_CastID = 0U;

  public virtual void OnChangePerspectives(Transform origin)
  {
  }

  public virtual void OnDestroy()
  {
  }
}
