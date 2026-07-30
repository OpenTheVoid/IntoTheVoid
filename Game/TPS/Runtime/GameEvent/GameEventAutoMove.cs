// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventAutoMove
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

public class GameEventAutoMove : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityUnit _linkEntity;
  private Tween moveTween;

  public override string GameEventTag => nameof (GameEventAutoMove);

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
      Opsive.Shared.Events.EventHandler.RegisterEvent<MoveComponent.InteractionMove>((object) this._interactiveUnit, this.GameEventTag, new Action<MoveComponent.InteractionMove>(this.StartMove));
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
    }
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnGameGlobalTimeScale", new Action(this.OnGlobalTimeScaleChange));
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<MoveComponent.InteractionMove>((object) this._interactiveUnit, this.GameEventTag, new Action<MoveComponent.InteractionMove>(this.StartMove));
    this._linkEntity = (EntityUnit) null;
    this._interactiveUnit = (InteractiveUnit) null;
    Tween moveTween = this.moveTween;
    if (moveTween != null)
      TweenExtensions.Kill(moveTween);
    this.moveTween = (Tween) null;
  }

  private void StartMove(MoveComponent.InteractionMove data)
  {
    if (!(bool) (UnityEngine.Object) this._interactiveUnit?.beObject)
      return;
    Transform transform1 = this._interactiveUnit.beObject.transform;
    Transform transform2 = this._interactiveUnit.beObject.transform.parent.Find(data.startPath);
    if (!(bool) (UnityEngine.Object) transform2)
    {
      LogManager.LogError(this._interactiveUnit.beObject.name + "找不到起点");
    }
    else
    {
      Transform transform3 = this._interactiveUnit.beObject.transform.parent.Find(data.endPath);
      if (!(bool) (UnityEngine.Object) transform3)
      {
        LogManager.LogError(this._interactiveUnit.beObject.name + "找不到终点");
      }
      else
      {
        Vector3 position1 = transform2.position;
        Vector3 position2 = transform3.position;
        Tween moveTween1 = this.moveTween;
        if (moveTween1 != null)
          TweenExtensions.Pause<Tween>(moveTween1);
        Tween moveTween2 = this.moveTween;
        if (moveTween2 != null)
          TweenExtensions.Kill(moveTween2);
        float duration = Vector3.Distance(position1, position2) / data.speed;
        transform1.position = position1;
        this.moveTween = (Tween) TweenSettingsExtensions.SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(transform1, position2, duration), DG.Tweening.UpdateType.Fixed);
        switch (data.moveType)
        {
          case MoveComponent.MoveType.Null:
            if (this.moveTween != null)
              this.moveTween.timeScale = GameGlobalManager.GlobalTimeScale;
            Tween moveTween3 = this.moveTween;
            if (moveTween3 == null)
              break;
            TweenExtensions.Play<Tween>(moveTween3);
            break;
          case MoveComponent.MoveType.Restart:
            TweenSettingsExtensions.SetLoops<Tween>(this.moveTween, -1, LoopType.Restart);
            goto case MoveComponent.MoveType.Null;
          case MoveComponent.MoveType.Yoyo:
            TweenSettingsExtensions.SetLoops<Tween>(this.moveTween, -1, LoopType.Yoyo);
            goto case MoveComponent.MoveType.Null;
          case MoveComponent.MoveType.Incremental:
            TweenSettingsExtensions.SetLoops<Tween>(this.moveTween, -1, LoopType.Incremental);
            goto case MoveComponent.MoveType.Null;
          default:
            LogManager.LogError($"GameEventAutoMove: 未实现移动类型 {data.moveType}");
            goto case MoveComponent.MoveType.Null;
        }
      }
    }
  }

  private void OnGlobalTimeScaleChange()
  {
    if (this.moveTween == null)
      return;
    this.moveTween.timeScale = GameGlobalManager.GlobalTimeScale;
  }
}
