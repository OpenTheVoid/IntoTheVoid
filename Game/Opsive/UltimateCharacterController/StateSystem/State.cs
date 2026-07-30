// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.State
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

[Serializable]
public class State
{
  [Tooltip("The name of the state.")]
  [SerializeField]
  protected string m_Name;
  [Tooltip("The preset used by the state.")]
  [SerializeField]
  protected Preset m_Preset;
  [Tooltip("A list of other states that the current state can prevent from being enabled if the current state is enabled.")]
  [SerializeField]
  protected string[] m_BlockList;
  [Tooltip("Is the state the default state?")]
  [SerializeField]
  protected bool m_Default;
  [Tooltip("Is the state active?")]
  [SerializeField]
  [System.NonSerialized]
  protected bool m_Active;
  private IStateOwner m_Owner;
  [System.NonSerialized]
  private State[] m_BlockStates;

  public IStateOwner Owner => this.m_Owner;

  public string Name => this.m_Name;

  public Preset Preset
  {
    get => this.m_Preset;
    set => this.m_Preset = value;
  }

  public bool Default => this.m_Default;

  public bool Active
  {
    get => this.m_Active;
    set => this.m_Active = value;
  }

  public State()
  {
  }

  public State(string name, bool defaultState)
  {
    this.m_Name = name;
    this.m_Default = defaultState;
  }

  public State(string name, Preset preset, string[] blockList)
  {
    this.m_Name = name;
    this.m_Preset = preset;
    this.m_BlockList = blockList;
  }

  public void Initialize(IStateOwner owner, Dictionary<string, State> nameStateMap)
  {
    if ((UnityEngine.Object) this.m_Preset != (UnityEngine.Object) null)
    {
      if (this.m_Preset.IsInitialized)
        this.m_Preset = UnityEngine.Object.Instantiate<Preset>(this.m_Preset);
      this.m_Preset.Initialize((object) owner, (MemberVisibility) 1);
    }
    this.m_Owner = owner;
    this.UpdateBlockList(nameStateMap);
  }

  private void UpdateBlockList(Dictionary<string, State> nameStateMap)
  {
    if (this.m_BlockList == null || this.m_BlockList.Length == 0)
      return;
    this.m_BlockStates = new State[this.m_BlockList.Length];
    int newSize = 0;
    for (int index = 0; index < this.m_BlockList.Length; ++index)
    {
      if (this.m_BlockList[index] != null)
      {
        State state;
        if (nameStateMap.TryGetValue(this.m_BlockList[newSize], out state))
          this.m_BlockStates[newSize] = state;
        else
          Debug.LogWarning((object) $"Error: Unable to find block state with name \"{this.m_BlockList[newSize]}\" within state {this.m_Name} on object {this.m_Owner?.ToString()}");
        ++newSize;
      }
    }
    if (this.m_BlockList.Length == newSize)
      return;
    Array.Resize<string>(ref this.m_BlockList, newSize);
    Array.Resize<State>(ref this.m_BlockStates, newSize);
  }

  public bool IsBlocked()
  {
    if (this.m_BlockStates != null)
    {
      for (int index = 0; index < this.m_BlockStates.Length; ++index)
      {
        if (this.m_BlockStates[index] != null && this.m_BlockStates[index].Active && !this.m_BlockStates[index].IsBlocked())
          return true;
      }
    }
    return false;
  }

  public void ApplyValues()
  {
    if (!((UnityEngine.Object) this.m_Preset != (UnityEngine.Object) null))
      return;
    this.m_Preset.ApplyValues();
  }

  public void ApplyValues(Preset.BaseDelegate[] delegates)
  {
    if (!((UnityEngine.Object) this.m_Preset != (UnityEngine.Object) null))
      return;
    this.m_Preset.ApplyValues(delegates);
  }
}
