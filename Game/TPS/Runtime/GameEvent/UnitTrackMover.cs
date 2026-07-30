// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.UnitTrackMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using TPS.Utility;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class UnitTrackMover
{
  public Dictionary<int, List<Vector3>> PathGroups;
  public List<Vector3> pathPoints;
  public int CurPathIndex;
  public bool UseDynamicSpeed;
  public float ConstantSpeed = 5f;
  public float CurSpeed = 1f;
  public float RotSpeed1 = 1f;
  public float RotSpeed2 = 45f;
  public float MaxCriticalRot = 90f;
  private bool MoveOrRotate = true;
  public int loopmode = 1;
  public float timeScale = 1f;
  private int currentPointIndex;
  private Vector3 targetPoint;
  public Transform transform;
  public BeObject beObject;
  public EnemyAnimatorMonitor _animMonitor;
  public float TurningDirection;
  private CoroutineHandle timer;
  private bool _isPause;
  private Action onUpdate;

  public UnitTrackMover(BeUnit unit)
  {
    this.transform = unit.beObject.transform;
    this.beObject = unit.beObject;
  }

  public void SetUpdate(Action Update) => this.onUpdate = Update;

  public void StartPath()
  {
    this.currentPointIndex = 0;
    this.timer = Timing.CallPeriodicallyFixedUpdate(0.0f, new Action(this.Update), true);
  }

  private void Update()
  {
    if (this._isPause)
      return;
    BeObject beObject = this.beObject;
    int num1;
    if (beObject == null)
    {
      num1 = 0;
    }
    else
    {
      float? timeScale = beObject.beUnit?.TimeScale;
      float num2 = 0.0f;
      num1 = (double) (timeScale ?? default) == (double) num2 & timeScale.HasValue ? 1 : 0;
    }
    if (num1 != 0)
    {
      this._animMonitor.TimeScale = 0.0f;
    }
    else
    {
      if ((double) Vector3.Distance(this.transform.position, this.targetPoint) < 2.0)
      {
        this.SetNextTarget();
        if (this._isPause)
          return;
      }
      if (this.PathGroups == null)
        return;
      this.CalculateShouldMoveOrRotate();
      if (this.MoveOrRotate)
        this.MoveUpdate();
      else
        this.RotateUpdate();
      Action onUpdate = this.onUpdate;
      if (onUpdate == null)
        return;
      onUpdate();
    }
  }

  private void MoveUpdate()
  {
    this._animMonitor.SetRightTurn(false);
    this._animMonitor.SetLeftTurn(false);
    this._animMonitor.SetInteract(true, 1);
    this._animMonitor.TimeScale = this.ConstantSpeed;
    Quaternion to = Quaternion.LookRotation(this.targetPoint - this.transform.position);
    this.transform.position += this.transform.forward * this.ConstantSpeed * this.timeScale * Time.fixedDeltaTime;
    this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, to, Time.fixedDeltaTime * this.RotSpeed1);
  }

  private void RotateUpdate()
  {
    this._animMonitor.TimeScale = 1f;
    Vector3 vector3 = this.targetPoint - this.transform.position;
    this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(vector3), Time.fixedDeltaTime * this.RotSpeed2);
    if ((double) Vector3.Angle(this.transform.forward, vector3) >= 1.0)
      return;
    this.MoveOrRotate = true;
  }

  public void SetPause(bool value)
  {
    this._isPause = value;
    if (!value)
      return;
    this._animMonitor.TimeScale = 1f;
    this._animMonitor.SetLeftTurn(false);
    this._animMonitor.SetRightTurn(false);
    this._animMonitor.SetInteract(false, 1);
  }

  public void End() => Timing.KillCoroutines(this.timer);

  public void SetNextTarget()
  {
    ++this.currentPointIndex;
    if (this.currentPointIndex >= this.PathGroups[this.CurPathIndex].Count)
    {
      if (this.loopmode == 1)
        this.currentPointIndex = 0;
      else if (this.loopmode == 2)
      {
        this.PathGroups[this.CurPathIndex].Reverse();
        this.currentPointIndex = 0;
      }
      else
      {
        this.SetPause(true);
        return;
      }
    }
    this.targetPoint = this.PathGroups[this.CurPathIndex][this.currentPointIndex];
    Vector3 to = this.targetPoint - this.transform.position;
    this.RotSpeed1 = 2f * Vector3.Angle(this.transform.forward, to) / to.magnitude * this.ConstantSpeed;
  }

  public void SetNextTarget(int index)
  {
    this.CurPathIndex = index;
    this.currentPointIndex = 0;
    this.targetPoint = this.PathGroups[index][this.currentPointIndex];
  }

  private void CalculateShouldMoveOrRotate()
  {
    if (!this.MoveOrRotate || (double) Vector3.Angle(this.transform.forward, this.targetPoint - this.transform.position) <= (double) this.MaxCriticalRot)
      return;
    this.MoveOrRotate = false;
    this.SetRotateAnimation();
    this.SetRotateAnimationSpeed();
  }

  private void SetRotateAnimation()
  {
    Vector3 vector3 = this.targetPoint - this.transform.position;
    this.TurningDirection = MathUtility.LeftRightDir(this.transform.forward, Quaternion.LookRotation(vector3) * Vector3.forward, Vector3.up);
    float num = Vector3.Angle(this.transform.forward, vector3);
    if (!(bool) (UnityEngine.Object) this._animMonitor)
      return;
    bool rightTurn = (double) this.TurningDirection > 0.0;
    if ((double) num > -(double) this.MaxCriticalRot / 10.0 && (double) num < (double) this.MaxCriticalRot / 10.0)
    {
      this.MoveOrRotate = true;
      if ((double) this.TurningDirection > 0.0)
        this._animMonitor.SetRightTurn(false);
      else
        this._animMonitor.SetLeftTurn(false);
    }
    else
    {
      this._animMonitor.SetRightTurn(rightTurn);
      this._animMonitor.SetLeftTurn(!rightTurn);
    }
  }

  private void SetRotateAnimationSpeed()
  {
    double num1 = (double) Vector3.Angle(this.transform.forward, this.targetPoint - this.transform.position);
    float num2 = (float) (num1 / 45.0);
    this._animMonitor.SetRotationTime((float) num1 / this.RotSpeed2 / ((double) num2 >= 1.25 ? ((double) num2 >= 2.25 ? 3f : 2f) : 1f));
  }
}
