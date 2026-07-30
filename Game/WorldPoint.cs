// Decompiled with JetBrains decompiler
// Type: WorldPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class WorldPoint : CinemaCameraPlayHandle
{
  protected override void OnPlay(CinemachineAsset asset)
  {
    CinemaCameraPlayHandle.BlockCharacter();
    Transform transform = Singleton<CameraManager>.instance.MainCamera.transform;
    transform.gameObject.SafeAddComponent<CinemachineBrain>();
    ((Component) this._cinemaChineSmoothPath).transform.position = Vector3.zero;
    this._cinemaChineSmoothPath.m_Waypoints = asset.Waypoints;
    ((CinemachinePathBase) this._cinemaChineSmoothPath).InvalidateDistanceCache();
    this._cinemaChineVirtualCamera.m_Lens = LensSettings.FromCamera(Singleton<CameraManager>.instance.MainCamera);
    ((Behaviour) this._cinemaChineVirtualCamera).enabled = true;
    this._lookAtTarget.position = this._beObject.GetPointPos(TPSData.PointType.chest);
    ((CinemachineVirtualCameraBase) this._cinemaChineVirtualCamera).LookAt = this._lookAtTarget;
    ((Component) this._cinemaChineVirtualCamera).transform.position = transform.position;
    Tween tween1 = this._tween;
    if (tween1 != null)
      TweenExtensions.Kill(tween1);
    this._tween = (Tween) TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => 0.0f), (DOSetter<float>) (value => ((Component) this._cinemaChineVirtualCamera).transform.position = ((CinemachinePathBase) this._cinemaChineSmoothPath).EvaluatePositionAtUnit(value, (CinemachinePathBase.PositionUnits) 2)), 1f, asset.duration), false), (TweenCallback) (() =>
    {
      Tween tween2 = this._tween;
      if (tween2 != null)
        TweenExtensions.Kill(tween2);
      this._tween = (Tween) null;
    }));
    if (asset.SpeedCurve == null)
      TweenSettingsExtensions.SetEase<Tween>(this._tween, Ease.Linear);
    else
      TweenSettingsExtensions.SetEase<Tween>(this._tween, asset.SpeedCurve);
    TweenSettingsExtensions.SetDelay<Tween>(this._tween, asset.delay);
  }
}
