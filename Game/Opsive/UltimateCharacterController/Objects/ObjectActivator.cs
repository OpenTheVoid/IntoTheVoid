// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.ObjectActivator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.StateSystem;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class ObjectActivator : StateBehavior
{
  [Tooltip("Should the GameObject be activated?")]
  [SerializeField]
  protected bool m_Active = true;
  private GameObject m_GameObject;

  public bool Active
  {
    get => this.m_Active;
    set => this.m_Active = value;
  }

  protected override void Awake()
  {
    this.m_GameObject = this.gameObject;
    base.Awake();
  }

  public override void StateChange()
  {
    base.StateChange();
    this.m_GameObject.SetActive(this.m_Active);
  }
}
