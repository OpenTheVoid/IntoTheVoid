// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.FsmComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Fsm;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/FSM")]
public sealed class FsmComponent : GameFrameworkComponent
{
  private IFsmManager m_FsmManager;

  public int Count => this.m_FsmManager.Count;

  protected override void Awake()
  {
    base.Awake();
    this.m_FsmManager = GameFrameworkEntry.GetModule<IFsmManager>();
    if (this.m_FsmManager != null)
      return;
    Log.Fatal("FSM manager is invalid.");
  }

  private void Start()
  {
  }

  public bool HasFsm<T>() where T : class => this.m_FsmManager.HasFsm<T>();

  public bool HasFsm(System.Type ownerType) => this.m_FsmManager.HasFsm(ownerType);

  public bool HasFsm<T>(string name) where T : class => this.m_FsmManager.HasFsm<T>(name);

  public bool HasFsm(System.Type ownerType, string name)
  {
    return this.m_FsmManager.HasFsm(ownerType, name);
  }

  public IFsm<T> GetFsm<T>() where T : class => this.m_FsmManager.GetFsm<T>();

  public FsmBase GetFsm(System.Type ownerType) => this.m_FsmManager.GetFsm(ownerType);

  public IFsm<T> GetFsm<T>(string name) where T : class => this.m_FsmManager.GetFsm<T>(name);

  public FsmBase GetFsm(System.Type ownerType, string name)
  {
    return this.m_FsmManager.GetFsm(ownerType, name);
  }

  public FsmBase[] GetAllFsms() => this.m_FsmManager.GetAllFsms();

  public void GetAllFsms(List<FsmBase> results) => this.m_FsmManager.GetAllFsms(results);

  public IFsm<T> CreateFsm<T>(T owner, params FsmState<T>[] states) where T : class
  {
    return this.m_FsmManager.CreateFsm<T>(owner, states);
  }

  public IFsm<T> CreateFsm<T>(string name, T owner, params FsmState<T>[] states) where T : class
  {
    return this.m_FsmManager.CreateFsm<T>(name, owner, states);
  }

  public IFsm<T> CreateFsm<T>(T owner, List<FsmState<T>> states) where T : class
  {
    return this.m_FsmManager.CreateFsm<T>(owner, states);
  }

  public IFsm<T> CreateFsm<T>(string name, T owner, List<FsmState<T>> states) where T : class
  {
    return this.m_FsmManager.CreateFsm<T>(name, owner, states);
  }

  public bool DestroyFsm<T>() where T : class => this.m_FsmManager.DestroyFsm<T>();

  public bool DestroyFsm(System.Type ownerType) => this.m_FsmManager.DestroyFsm(ownerType);

  public bool DestroyFsm<T>(string name) where T : class => this.m_FsmManager.DestroyFsm<T>(name);

  public bool DestroyFsm(System.Type ownerType, string name)
  {
    return this.m_FsmManager.DestroyFsm(ownerType, name);
  }

  public bool DestroyFsm<T>(IFsm<T> fsm) where T : class => this.m_FsmManager.DestroyFsm<T>(fsm);

  public bool DestroyFsm(FsmBase fsm) => this.m_FsmManager.DestroyFsm(fsm);
}
