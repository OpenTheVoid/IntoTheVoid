// Decompiled with JetBrains decompiler
// Type: CameraMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
internal class CameraMover
{
  private MapInputProcessor mapInput;
  public Camera mapCamera;
  private MapMover _mapMover;
  private MapMoveConf mapMoveConf;
  private Tweener mapscaleMoveTween;
  private Tweener mapscaleRotTween;
  private Tweener mapscaleFovTween;
  private float moveDistAcc;

  public CameraMover(
    GameObject camGo,
    MapMover mapMover,
    MapInputProcessor mapInput,
    MapMoveConf mapMoveConf)
  {
    this.mapInput = mapInput;
    this._mapMover = mapMover;
    this.mapMoveConf = mapMoveConf;
    this.mapCamera = camGo.GetComponent<Camera>();
    this.RegisterMouseEvent();
  }

  private void RegisterMouseEvent()
  {
    this.mapInput.onStopScroll = (Action<float>) (f => Singleton<AudioManager>.GetInstance().PlayVoice(61255114));
    this.mapInput.onScroll = (Action<float>) (delta =>
    {
      if ((double) delta == 0.0)
        return;
      float duration = 0.2f;
      float endValue1 = this.mapMoveConf.CameraViewRange.Clamp(this.mapCamera.fieldOfView - this.mapMoveConf.CityMapViewSpeed * (delta / math.abs(delta)));
      if (this.mapscaleFovTween != null && TweenExtensions.IsActive((Tween) this.mapscaleFovTween))
        TweenExtensions.Kill((Tween) this.mapscaleFovTween);
      this.mapscaleFovTween = (Tweener) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFieldOfView(this.mapCamera, endValue1, duration), false), Ease.OutCirc);
      double num = ((double) endValue1 - (double) this.mapMoveConf.CameraViewRange.Min()) / ((double) this.mapMoveConf.CameraViewRange.Max() - (double) this.mapMoveConf.CameraViewRange.Min());
      float x = (float) (num * ((double) this.mapMoveConf.CameraRotationXRange.Max() - (double) this.mapMoveConf.CameraRotationXRange.Min())) + this.mapMoveConf.CameraRotationXRange.Min();
      float y = (float) (num * ((double) this.mapMoveConf.CityMapCameraY.Max() - (double) this.mapMoveConf.CityMapCameraY.Min())) + this.mapMoveConf.CityMapCameraY.Min();
      Transform transform = this.mapCamera.transform;
      if (this.mapscaleRotTween != null && TweenExtensions.IsActive((Tween) this.mapscaleRotTween))
        TweenExtensions.Kill((Tween) this.mapscaleRotTween);
      this.mapscaleRotTween = (Tweener) TweenSettingsExtensions.SetEase<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(TweenSettingsExtensions.SetAutoKill<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(ShortcutExtensions.DOLocalRotate(transform, Quaternion.Euler(x, 0.0f, 0.0f).eulerAngles, duration), false), Ease.OutCirc);
      Vector3 endValue2 = new Vector3(transform.position.x, y, transform.position.z);
      this.moveDistAcc += (endValue2 - transform.localPosition).magnitude;
      if ((double) this.moveDistAcc > 1.0)
      {
        this.moveDistAcc = 0.0f;
        Singleton<AudioManager>.GetInstance().PlayVoice(61255107);
      }
      if (this.mapscaleMoveTween != null && TweenExtensions.IsActive((Tween) this.mapscaleMoveTween))
        TweenExtensions.Kill((Tween) this.mapscaleMoveTween);
      Vector3 oriMapPos = this._mapMover.toPos;
      this.mapscaleMoveTween = (Tweener) TweenSettingsExtensions.OnUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMove(transform, endValue2, duration), false), Ease.OutCirc), (TweenCallback) (() =>
      {
        this._mapMover.toPos = oriMapPos + this.mapInput.CalculateOffsetScrollPos();
        this._mapMover.InertiaToPos = Vector3.zero;
      }));
    });
  }
}
