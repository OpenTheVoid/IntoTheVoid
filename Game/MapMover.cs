// Decompiled with JetBrains decompiler
// Type: MapMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
internal class MapMover
{
  public GameObject mapObj;
  private GameObject mapNodes;
  private GameObject mapRoads;
  private MapInputProcessor mapInput;
  private MapMoveConf mapMoveConf;
  private Vector3 downMapPos;
  private float moveDistAcc;
  private Tween _tween;
  private bool allowManualMove = true;
  public Vector3 InertiaToPos;
  private bool isDown;
  private bool beginMove;
  private Vector3 velocity;
  public Vector3 toPos;

  public MapMover(GameObject mapObj, MapInputProcessor mapInput, MapMoveConf mapMoveConf)
  {
    this.mapInput = mapInput;
    this.mapObj = mapObj;
    this.mapRoads = mapObj.transform.parent.Find("Roads2").gameObject;
    this.mapNodes = mapObj.transform.parent.Find("Nodes").gameObject;
    List<ConstraintSource> sources = new List<ConstraintSource>()
    {
      new ConstraintSource()
      {
        sourceTransform = mapObj.transform,
        weight = 1f
      }
    };
    PositionConstraint positionConstraint1 = this.mapRoads.SafeAddComponent<PositionConstraint>();
    PositionConstraint positionConstraint2 = this.mapNodes.SafeAddComponent<PositionConstraint>();
    positionConstraint1.translationOffset = this.mapRoads.transform.localPosition - mapObj.transform.localPosition;
    positionConstraint1.SetSources(sources);
    positionConstraint1.constraintActive = true;
    positionConstraint2.SetSources(sources);
    positionConstraint2.translationOffset = this.mapNodes.transform.localPosition - mapObj.transform.localPosition;
    positionConstraint2.constraintActive = true;
    this.mapMoveConf = mapMoveConf;
    this.RegisterMouseEvent();
  }

  public void DotweenSetMapPos(Vector3 toPos, float duration)
  {
    if (this._tween != null)
      TweenExtensions.Kill(this._tween);
    this.allowManualMove = false;
    this.toPos = toPos;
    this._tween = (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetAutoKill<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(this.mapObj.transform, toPos, duration), false), Ease.OutCirc);
    CoroutineHandle handler = Timing.CallDelayed(duration, (Action) (() => this.allowManualMove = true));
    TweenSettingsExtensions.OnKill<Tween>(this._tween, (TweenCallback) (() =>
    {
      Timing.KillCoroutines(handler);
      this.allowManualMove = true;
    }));
    TweenSettingsExtensions.OnComplete<Tween>(this._tween, (TweenCallback) (() =>
    {
      Timing.KillCoroutines(handler);
      this.allowManualMove = true;
    }));
  }

  public void DotweenSetMapPosWithinBound(Vector3 toPos, float duration)
  {
    toPos.x = this.mapMoveConf.CityMapCameraX.Clamp(toPos.x);
    toPos.z = this.mapMoveConf.CityMapCameraZ.Clamp(toPos.z);
    this.DotweenSetMapPos(toPos, duration);
  }

  private void SetMapPos(Vector3 pos)
  {
    if (pos.IsNaN())
      return;
    this.moveDistAcc += (pos - this.mapObj.transform.position).magnitude;
    if ((double) this.moveDistAcc > 5.0)
    {
      this.moveDistAcc = 0.0f;
      Singleton<AudioManager>.GetInstance().PlayVoice(61255108);
    }
    this.mapObj.transform.position = pos;
  }

  private void RegisterMouseEvent()
  {
    this.mapInput.onMouseDown = (Action) (() =>
    {
      this.downMapPos = this.mapObj.transform.position;
      this.beginMove = false;
      this.isDown = true;
      this.mapInput.CanOperateOverUI = true;
    });
    this.mapInput.onMouseUp = (Action) (() =>
    {
      this.beginMove = false;
      this.isDown = false;
      this.mapInput.CanOperateOverUI = false;
    });
    this.mapInput.onMove = (Action<Vector3>) (offset =>
    {
      if (!this.allowManualMove)
        return;
      if ((double) offset.magnitude > 20.0 && !this.beginMove)
      {
        this.beginMove = true;
        GlobalEvent.DispatchEvent("LevelMapBeginMove", (object) offset);
      }
      this.InertiaToPos = Vector3.zero;
      this.toPos = this.downMapPos + offset;
    });
    this.mapInput.onInertiaMove = (Action<Vector3>) (offset =>
    {
      if (!this.allowManualMove)
        return;
      if ((double) Math.Abs(this.mapMoveConf.Inertia - 1f) < 1.0 / 1000.0)
        this.toPos = this.downMapPos + offset;
      else if ((double) Math.Abs(this.mapMoveConf.Inertia) < 1.0 / 1000.0)
      {
        this.InertiaToPos = this.downMapPos + offset;
        this.velocity = this.InertiaToPos - this.mapObj.transform.position;
      }
      else
      {
        this.InertiaToPos = this.downMapPos + offset;
        this.velocity = (this.InertiaToPos - this.mapObj.transform.position) / this.mapMoveConf.Inertia;
      }
    });
  }

  public void KillTween()
  {
    Tween tween = this._tween;
    if (tween != null)
      TweenExtensions.Kill(tween);
    this._tween = (Tween) null;
  }

  private void ApplyMovementType()
  {
    if (!this.allowManualMove || !(this.toPos != Vector3.zero))
      return;
    if (this.mapMoveConf.MovementType == MapMovementType.Unrestricted)
      this.SetMapPos(this.toPos);
    else if (this.mapMoveConf.MovementType == MapMovementType.Clamped)
    {
      this.toPos.x = this.mapMoveConf.CityMapCameraX.Clamp(this.toPos.x);
      this.toPos.z = this.mapMoveConf.CityMapCameraZ.Clamp(this.toPos.z);
      this.SetMapPos(this.toPos);
    }
    else
    {
      if (this.mapMoveConf.MovementType != MapMovementType.Elastic)
        return;
      if (this.isDown)
      {
        if ((double) this.toPos.x < (double) this.mapMoveConf.CityMapCameraX.Min())
          this.toPos.x = this.mapMoveConf.CityMapCameraX.Min() + (float) (((double) this.toPos.x - (double) this.mapMoveConf.CityMapCameraX.Min()) * 0.30000001192092896);
        if ((double) this.toPos.x > (double) this.mapMoveConf.CityMapCameraX.Max())
          this.toPos.x = this.mapMoveConf.CityMapCameraX.Max() + (float) (((double) this.toPos.x - (double) this.mapMoveConf.CityMapCameraX.Max()) * 0.30000001192092896);
        if ((double) this.toPos.z < (double) this.mapMoveConf.CityMapCameraZ.Min())
          this.toPos.z = this.mapMoveConf.CityMapCameraZ.Min() + (float) (((double) this.toPos.z - (double) this.mapMoveConf.CityMapCameraZ.Min()) * 0.30000001192092896);
        if ((double) this.toPos.z > (double) this.mapMoveConf.CityMapCameraZ.Max())
          this.toPos.z = this.mapMoveConf.CityMapCameraZ.Max() + (float) (((double) this.toPos.z - (double) this.mapMoveConf.CityMapCameraZ.Max()) * 0.30000001192092896);
      }
      else
      {
        if ((double) this.toPos.x < (double) this.mapMoveConf.CityMapCameraX.Min() - 0.10000000149011612)
          this.toPos.x = math.lerp(this.toPos.x, this.mapMoveConf.CityMapCameraX.Min(), this.mapMoveConf.Elasticity * Time.deltaTime);
        if ((double) this.toPos.x > (double) this.mapMoveConf.CityMapCameraX.Max() + 0.10000000149011612)
          this.toPos.x = math.lerp(this.toPos.x, this.mapMoveConf.CityMapCameraX.Max(), this.mapMoveConf.Elasticity * Time.deltaTime);
        if ((double) this.toPos.z < (double) this.mapMoveConf.CityMapCameraZ.Min() - 0.10000000149011612)
          this.toPos.z = math.lerp(this.toPos.z, this.mapMoveConf.CityMapCameraZ.Min(), this.mapMoveConf.Elasticity * Time.deltaTime);
        if ((double) this.toPos.z > (double) this.mapMoveConf.CityMapCameraZ.Max() + 0.10000000149011612)
          this.toPos.z = math.lerp(this.toPos.z, this.mapMoveConf.CityMapCameraZ.Max(), this.mapMoveConf.Elasticity * Time.deltaTime);
      }
      this.SetMapPos(this.toPos);
    }
  }

  public void Tick()
  {
    if (!this.allowManualMove)
      return;
    if (this.InertiaToPos != Vector3.zero)
    {
      bool flag = true;
      if (this.mapMoveConf.MovementType == MapMovementType.Elastic)
      {
        if ((double) this.toPos.x < (double) this.mapMoveConf.CityMapCameraX.Min())
          flag = false;
        if ((double) this.toPos.x > (double) this.mapMoveConf.CityMapCameraX.Max())
          flag = false;
        if ((double) this.toPos.z < (double) this.mapMoveConf.CityMapCameraZ.Min())
          flag = false;
        if ((double) this.toPos.z > (double) this.mapMoveConf.CityMapCameraZ.Max())
          flag = false;
      }
      if (flag)
      {
        this.velocity = Vector3.Lerp(this.velocity, Vector3.zero, this.mapMoveConf.Inertia);
        this.toPos = this.mapObj.transform.position + this.velocity * Time.deltaTime;
        if ((double) this.velocity.magnitude < 0.0099999997764825821)
        {
          this.InertiaToPos = Vector3.zero;
          this.velocity = Vector3.zero;
        }
      }
    }
    this.ApplyMovementType();
  }
}
