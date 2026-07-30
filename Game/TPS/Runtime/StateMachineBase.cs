// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.StateMachineBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FSM;
using Opsive.UltimateCharacterController.Character;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class StateMachineBase
{
  protected AnimatorMonitor _aimatorMonitor;
  protected BeObject _beObject;
  protected BeUnit _beUnit;
  protected float _spawnerTime;
  protected StateMachine fsm;

  protected StateMachineBase(BeUnit beUnit)
  {
    this._beUnit = beUnit;
    this._beObject = beUnit.beObject;
    if (!((Object) this._beObject != (Object) null))
      return;
    this._aimatorMonitor = this._beObject.transform.GetComponent<AnimatorMonitor>();
  }

  protected AnimatorMonitor m_AnimatorMonitor
  {
    get
    {
      if (((Object) this._aimatorMonitor == (Object) null || (Object) this._aimatorMonitor.gameObject == (Object) null) && this._beUnit != null && (Object) this._beUnit.beObject != (Object) null)
        this._aimatorMonitor = this._beUnit.beObject.transform.GetComponent<AnimatorMonitor>();
      return this._aimatorMonitor;
    }
  }

  public void Refresh(BeUnit beUnit)
  {
    this._beUnit = beUnit;
    this._beObject = beUnit.beObject;
    if (!((Object) this._beObject != (Object) null))
      return;
    this._aimatorMonitor = this._beObject.transform.GetComponent<AnimatorMonitor>();
  }

  public void InitSpawnerTime(float timer) => this._spawnerTime = timer;

  public abstract void Init();

  public void SetState(string name, bool forceInstantly = false)
  {
    this.fsm.RequestStateChange(name, forceInstantly);
  }

  public string GetState() => this.fsm.activeState.name;

  public bool StateEqual(string name) => this.fsm.activeState.name == name;

  public void Update() => this.fsm?.OnLogic();
}
