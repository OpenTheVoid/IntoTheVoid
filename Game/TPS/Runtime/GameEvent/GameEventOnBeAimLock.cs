// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventOnBeAimLock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventOnBeAimLock : IGameEvent, IComponentGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private GameEventOnBeAimLock.FocusState _aimLockState;
  private bool _onAimLock;

  public override bool AllowMultiple => false;

  public override string GameEventTag => nameof (GameEventOnBeAimLock);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if (this._interactiveUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>("UIOnLockEnemy", new Action<BeUnit>(this.Implement));
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>("UIOnLockEnemy", new Action<BeUnit>(this.Implement));
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
  }

  private void Implement(BeUnit lockTarget) => this.OnUIFocus(lockTarget == this._interactiveUnit);

  private void OnUIFocus(bool onAimLock) => this._onAimLock = onAimLock;

  private void Update(float deltaTime)
  {
    if (this._onAimLock && this._aimLockState != GameEventOnBeAimLock.FocusState.OnStay)
      this._aimLockState = GameEventOnBeAimLock.FocusState.OnEnter;
    if (this._interactiveUnit == null || (UnityEngine.Object) this._interactiveUnit.beObject == (UnityEngine.Object) null || this._interactiveUnit.beObject.IsCulled())
      return;
    bool flag = (UnityEngine.Object) this._interactiveUnit?.beObject != (UnityEngine.Object) null && this._interactiveUnit.beObject.GetLinkEntity() != null && (UnityEngine.Object) this._interactiveUnit.beObject.GetLinkEntity().beObject != (UnityEngine.Object) null;
    if (this._aimLockState == GameEventOnBeAimLock.FocusState.OnEnter)
    {
      this._aimLockState = GameEventOnBeAimLock.FocusState.OnStay;
      if (flag)
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._interactiveUnit.beObject.GetLinkEntity().beObject.gameObject, "OnAimLockEnter");
    }
    if (this._aimLockState == GameEventOnBeAimLock.FocusState.OnStay && flag)
      Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._interactiveUnit.beObject.GetLinkEntity().beObject.gameObject, "OnAimLockStay");
    if (this._onAimLock)
      return;
    this._aimLockState = GameEventOnBeAimLock.FocusState.OnExit;
    if (!flag)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._interactiveUnit.beObject.GetLinkEntity().beObject.gameObject, "OnAimLockExit");
  }

  private enum FocusState
  {
    None,
    OnEnter,
    OnStay,
    OnExit,
  }
}
