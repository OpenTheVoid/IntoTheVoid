// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventElevator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.Shared.Events;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventElevator : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityUnit _linkEntity;
  private Vector3 start;
  private Vector3 end;
  private float speed;
  private Tween moveTween;

  public override string GameEventTag => nameof (GameEventElevator);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    this._linkEntity = this._interactiveUnit.beObject.GetLinkEntity();
    if (this._linkEntity == null)
    {
      LogManager.LogError(this._interactiveUnit.beObject.name + "没有关联实体");
    }
    else
    {
      Transform transform1 = this._interactiveUnit.beObject.transform.parent.Find("StartPosition");
      if (!(bool) (UnityEngine.Object) transform1)
      {
        LogManager.LogError(this._interactiveUnit.beObject.name + "找不到起点");
      }
      else
      {
        Transform transform2 = this._interactiveUnit.beObject.transform.parent.Find("EndPosition");
        if (!(bool) (UnityEngine.Object) transform2)
        {
          LogManager.LogError(this._interactiveUnit.beObject.name + "找不到终点");
        }
        else
        {
          this.start = transform1.position;
          this.end = transform2.position;
          Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this._interactiveUnit, this.GameEventTag, new Action<float>(this.SetSpeed));
          // ISSUE: method pointer
          Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent1", (this.SetElevatorMoveToEnd));
          // ISSUE: method pointer
          Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent2", (this.SetElevatorMoveToStart));
          Opsive.Shared.Events.EventHandler.RegisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
        }
      }
    }
  }

  public override void UnInit()
  {
    if (this._linkEntity != null)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent1", (this.SetElevatorMoveToEnd));
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, "EntityUniversalEvent2", (this.SetElevatorMoveToStart));
    }
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this._interactiveUnit, this.GameEventTag, new Action<float>(this.SetSpeed));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
    this._linkEntity = (EntityUnit) null;
    this._interactiveUnit = (InteractiveUnit) null;
    Tween moveTween = this.moveTween;
    if (moveTween != null)
      TweenExtensions.Kill(moveTween);
    this.moveTween = (Tween) null;
  }

  private void SetElevatorMoveToEnd(int value1, int value2, int value3, int value4, int value5)
  {
    this.SetElevatorState(GameEventElevator.ElevatorState.MoveToEnd);
  }

  private void SetElevatorMoveToStart(int value1, int value2, int value3, int value4, int value5)
  {
    this.SetElevatorState(GameEventElevator.ElevatorState.MoveToStart);
  }

  private void SetElevatorState(GameEventElevator.ElevatorState state)
  {
    if (!(bool) (UnityEngine.Object) this._interactiveUnit?.beObject)
      return;
    Transform transform = this._interactiveUnit.beObject.transform;
    Tween moveTween1 = this.moveTween;
    if (moveTween1 != null)
      TweenExtensions.Pause<Tween>(moveTween1);
    Tween moveTween2 = this.moveTween;
    if (moveTween2 != null)
      TweenExtensions.Kill(moveTween2);
    this.moveTween = (Tween) null;
    switch (state)
    {
      case GameEventElevator.ElevatorState.Start:
        if (this._linkEntity != null)
        {
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._linkEntity, "ElevatorAtStart");
          break;
        }
        break;
      case GameEventElevator.ElevatorState.End:
        if (this._linkEntity != null)
        {
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._linkEntity, "ElevatorAtEnd");
          break;
        }
        break;
      case GameEventElevator.ElevatorState.MoveToStart:
        float duration1 = Vector3.Distance(transform.position, this.start) / this.speed;
        this.moveTween = (Tween) TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(transform, this.start, duration1), DG.Tweening.UpdateType.Fixed), (TweenCallback) (() => this.SetElevatorState(GameEventElevator.ElevatorState.Start)));
        break;
      case GameEventElevator.ElevatorState.MoveToEnd:
        float duration2 = Vector3.Distance(transform.position, this.end) / this.speed;
        this.moveTween = (Tween) TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(transform, this.end, duration2), DG.Tweening.UpdateType.Fixed), (TweenCallback) (() => this.SetElevatorState(GameEventElevator.ElevatorState.End)));
        break;
    }
    if (this.moveTween != null)
      this.moveTween.timeScale = GameGlobalManager.GlobalTimeScale;
    Tween moveTween3 = this.moveTween;
    if (moveTween3 == null)
      return;
    TweenExtensions.Play<Tween>(moveTween3);
  }

  private void SetSpeed(float value) => this.speed = value;

  private void OnGlobalTimeScaleChange()
  {
    if (this.moveTween == null)
      return;
    this.moveTween.timeScale = GameGlobalManager.GlobalTimeScale;
  }

  private enum ElevatorState
  {
    Start,
    End,
    MoveToStart,
    MoveToEnd,
  }
}
