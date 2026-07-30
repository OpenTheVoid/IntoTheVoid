// Decompiled with JetBrains decompiler
// Type: WorldMapMover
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
internal class WorldMapMover
{
  private GameObject mapObj;
  private MapInputProcessor mapInput;
  private float angleY;
  private MapMoveConf mapMoveConf;
  private Vector3 downMapPos;
  private Vector3 InertiaToPos;
  private bool isDown;
  public float moveDistSinceDown;
  private Tweener _tween;
  private Tweener openAnimTween;
  private float scrollAcc;
  private float moveDistAcc;
  private Vector3 velocity;
  private Vector3 toPos;

  public WorldMapMover(GameObject mapObj, MapInputProcessor mapInput, MapMoveConf mapMoveConf)
  {
    this.mapInput = mapInput;
    this.mapObj = mapObj;
    this.mapMoveConf = mapMoveConf;
    this.RegisterMouseEvent();
  }

  public void PlayOpenAnim()
  {
    if (this.openAnimTween != null)
      TweenExtensions.Kill((Tween) this.openAnimTween);
    this.mapObj.transform.rotation = Quaternion.Euler(this.mapMoveConf.EarthOpenAnimStartRot);
    this.openAnimTween = (Tweener) ShortcutExtensions.DORotateQuaternion(this.mapObj.transform, Quaternion.Euler(this.mapMoveConf.EarthOpenAnimEndRot), this.mapMoveConf.EarthOpenAnimTime);
    TweenSettingsExtensions.SetEase<Tweener>(this.openAnimTween, Ease.OutCubic);
  }

  private void RegisterMouseEvent()
  {
    this.mapInput.onMouseDown = (Action) (() =>
    {
      this.moveDistSinceDown = 0.0f;
      this.downMapPos = this.mapObj.transform.rotation.eulerAngles;
      this.isDown = true;
    });
    this.mapInput.onMouseUp = (Action) (() => this.isDown = false);
    this.mapInput.onMove = (Action<Vector3>) (offset =>
    {
      this.moveDistSinceDown += offset.magnitude;
      this.moveDistAcc += offset.magnitude;
      if ((double) this.moveDistAcc > 1.0)
      {
        this.moveDistAcc = 0.0f;
        Singleton<AudioManager>.GetInstance().PlayVoice(61255110);
      }
      if (this.openAnimTween != null)
      {
        TweenExtensions.Kill((Tween) this.openAnimTween);
        this.openAnimTween = (Tweener) null;
      }
      Tweener tween = this._tween;
      if (tween != null)
        TweenExtensions.Kill((Tween) tween);
      this._tween = (Tweener) null;
      this.InertiaToPos = Vector3.zero;
      Quaternion quaternion = Quaternion.AngleAxis(-offset.x * this.mapMoveConf.WorldMapRotationSpeed, this.mapObj.transform.up);
      float angleY = this.angleY;
      this.angleY += offset.y * this.mapMoveConf.WorldMapRotationSpeed;
      this.angleY = math.clamp(this.angleY, -90f, 90f);
      this.mapObj.transform.rotation = Quaternion.Euler((Quaternion.AngleAxis(this.angleY - angleY, Vector3.right) * quaternion * this.mapObj.transform.rotation).eulerAngles);
    });
    this.mapInput.onInertiaMove = (Action<Vector3>) (offset =>
    {
      Quaternion quaternion1 = Quaternion.AngleAxis(-offset.x * this.mapMoveConf.WorldMapInertiaRotationSpeed, this.mapObj.transform.up);
      float angleY = this.angleY;
      this.angleY += offset.y * this.mapMoveConf.WorldMapInertiaRotationSpeed;
      this.angleY = math.clamp(this.angleY, -90f, 90f);
      Quaternion quaternion2 = Quaternion.AngleAxis(this.angleY - angleY, Vector3.right) * quaternion1 * this.mapObj.transform.rotation;
      Tweener tween = this._tween;
      if (tween != null)
        TweenExtensions.Kill((Tween) tween);
      this._tween = (Tweener) null;
      float t = 0.0f;
      this._tween = (Tweener) TweenSettingsExtensions.OnUpdate<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(ShortcutExtensions.DORotate(this.mapObj.transform, quaternion2.eulerAngles, 0.5f), (TweenCallback) (() =>
      {
        t += Time.deltaTime;
        if ((double) t <= 0.10000000149011612)
          return;
        t = 0.0f;
        Singleton<AudioManager>.GetInstance().PlayVoice(61255110);
      }));
      TweenSettingsExtensions.SetEase<Tweener>(this._tween, Ease.OutCubic);
    });
    this.mapInput.onScroll = (Action<float>) (delta =>
    {
      if ((double) delta == 0.0)
        return;
      this.mapObj.transform.localScale = this.mapMoveConf.WorldMapScaleRange.Clamp(this.mapObj.transform.localScale.x + this.mapMoveConf.WorldMapScaleSpeed * (delta / math.abs(delta))) * Vector3.one;
    });
  }
}
