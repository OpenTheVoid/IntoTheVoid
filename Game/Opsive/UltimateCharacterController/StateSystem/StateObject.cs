// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.StateObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

public class StateObject : IStateOwner
{
  [Tooltip("A list of all states that the component can change to.")]
  [HideInInspector]
  [SerializeField]
  protected State[] m_States = new State[1]
  {
    new State("Default", true)
  };

  [NonSerialized]
  public State[] States
  {
    get => this.m_States;
    set => this.m_States = value;
  }

  public virtual void Initialize(GameObject gameObject)
  {
  }

  public void SetState(string stateName, bool active)
  {
    StateManager.SetState((object) this, this.m_States, stateName, active);
  }

  public virtual void StateWillChange()
  {
  }

  public virtual void StateChange()
  {
  }
}
