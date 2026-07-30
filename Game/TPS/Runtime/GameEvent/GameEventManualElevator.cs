// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventManualElevator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventManualElevator : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityUnit _linkEntity;
  private ManualElevatorComponent.ManualElevatorData m_Data;
  private List<Transform> points;
  private List<float> speeds;
  private Tween moveTween;

  public override string GameEventTag => nameof (GameEventManualElevator);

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
      this.points = IPool<Transform>.Get();
      this.speeds = IPool<float>.Get();
      Opsive.Shared.Events.EventHandler.RegisterEvent<ManualElevatorComponent.ManualElevatorData>((object) this._interactiveUnit, this.GameEventTag, new Action<ManualElevatorComponent.ManualElevatorData>(this.InitData));
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
    }
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<ManualElevatorComponent.ManualElevatorData>((object) this._interactiveUnit, this.GameEventTag, new Action<ManualElevatorComponent.ManualElevatorData>(this.InitData));
    if (this._linkEntity != null)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, Utility.QuestEntityUniversalEventArray[this.m_Data.eventID], new Opsive.Shared.Events.Action<int, int, int, int, int>(this.MoveTo));
    }
    IPool<Transform>.Release(this.points);
    IPool<float>.Release(this.speeds);
    this._linkEntity = (EntityUnit) null;
    this._interactiveUnit = (InteractiveUnit) null;
    if (this.moveTween != null && TweenExtensions.IsActive(this.moveTween))
      TweenExtensions.Kill(this.moveTween);
    this.moveTween = (Tween) null;
  }

  private void InitData(ManualElevatorComponent.ManualElevatorData data)
  {
    this.m_Data = data;
    InteractiveObject beObject = this._interactiveUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null || !this.TryFindPoints(data))
      return;
    this.GetSpeeds(data);
    beObject.transform.position = this.points[data.startPointIndex].position;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, Utility.QuestEntityUniversalEventArray[data.eventID], new Opsive.Shared.Events.Action<int, int, int, int, int>(this.MoveTo));
  }

  private void MoveTo(int val1, int val2, int val3, int val4, int val5)
  {
    this.SetMoveTo(val1, val2, val3, val4, val5);
  }

  private void SetMoveTo(int val1, int val2, int val3, int val4, int val5)
  {
    Vector3 position1 = this._interactiveUnit.beObject.transform.position;
    Vector3 position2 = this.points[val1].position;
    Vector3 b = position2;
    float duration = Vector3.Distance(position1, b) / this.speeds[val1];
    if (this.moveTween != null && TweenExtensions.IsActive(this.moveTween))
      TweenExtensions.Kill(this.moveTween);
    this.moveTween = (Tween) DOTween.Sequence();
    TweenSettingsExtensions.SetAutoKill<Tween>(this.moveTween, false);
    this.moveTween = (Tween) TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(this._interactiveUnit.beObject.transform, position2, duration), DG.Tweening.UpdateType.Fixed), this.m_Data.ease), (TweenCallback) (() =>
    {
      if (this._linkEntity == null)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>((object) this._linkEntity, Utility.QuestEntityUniversalEventArray[this.m_Data.dispatchEventID], val1, val2, val3, val4, val5);
    }));
    this.moveTween.timeScale = GameGlobalManager.GlobalTimeScale;
    Tween moveTween = this.moveTween;
    if (moveTween == null)
      return;
    TweenExtensions.Play<Tween>(moveTween);
  }

  private bool TryFindPoints(ManualElevatorComponent.ManualElevatorData data)
  {
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return false;
    this.points.Clear();
    for (int index = 0; index < data.pointData.Length; ++index)
    {
      string path = data.pointData[index].path;
      Transform transform = this._interactiveUnit.beObject.transform.parent.Find(path);
      if (!(bool) (UnityEngine.Object) transform)
      {
        LogManager.LogError($"{this._interactiveUnit.beObject.name}找不到地址为{path}的第{index}个点");
        return false;
      }
      this.points.Add(transform);
    }
    return true;
  }

  private void GetSpeeds(ManualElevatorComponent.ManualElevatorData data)
  {
    this.speeds.Clear();
    for (int index = 0; index < data.pointData.Length; ++index)
      this.speeds.Add(data.pointData[index].speedMulti * data.speed);
  }

  private void OnGlobalTimeScaleChange()
  {
    if (this.moveTween == null)
      return;
    this.moveTween.timeScale = GameGlobalManager.GlobalTimeScale;
  }
}
