// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.CarryMover
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class CarryMover
{
  public BeUnit target;
  public List<BeUnit> MoveGroup;
  public List<BeUnit> MoveAndRotGroup;
  private CoroutineHandle timer;
  private Vector3 lastPosition;
  private Quaternion lastRot;
  private Vector3 deltMove;
  private CharacterLocomotion locomotion;
  private Vector3 speed;

  public CarryMover(BeUnit tar) => this.target = tar;

  public void Start()
  {
    this.lastPosition = this.target.beObject.transform.position;
    this.lastRot = this.target.beObject.transform.rotation;
    this.timer = Timing.CallPeriodicallyUpdate(0.0f, new Action(this.Update), true);
  }

  private void Update()
  {
    this.deltMove = this.target.beObject.transform.position - this.lastPosition;
    this.speed = this.deltMove / Time.deltaTime;
    if ((double) this.deltMove.magnitude > 0.0 && this.MoveGroup != null && this.MoveGroup.Count > 0)
    {
      for (int index = this.MoveGroup.Count - 1; index >= 0; --index)
      {
        BeUnit beUnit = this.MoveGroup[index];
        if (beUnit.Invalid())
          this.MoveGroup.Remove(beUnit);
        else if (beUnit is TeamUnit teamUnit)
        {
          this.locomotion = (CharacterLocomotion) teamUnit.beObject.CharacterLocomotion;
          this.locomotion.AddSustainedForce(this.deltMove);
        }
        else
          beUnit.beObject.transform.position += this.deltMove;
      }
    }
    if (this.MoveAndRotGroup != null && this.MoveAndRotGroup.Count > 0)
    {
      for (int index = this.MoveAndRotGroup.Count - 1; index >= 0; --index)
      {
        BeUnit beUnit = this.MoveAndRotGroup[index];
        Quaternion rotation;
        if (beUnit.Invalid())
          this.MoveAndRotGroup.Remove(beUnit);
        else if (beUnit is TeamUnit teamUnit)
        {
          Vector3 direction = (beUnit.beObject.transform.position - this.lastPosition).WithY(0.0f);
          float magnitude = direction.magnitude;
          Vector3 normalized = direction.normalized;
          Vector3 eulerAngle = this.ForwardVectorToEulerAngle(direction);
          rotation = this.target.beObject.transform.rotation;
          Vector3 euler = (rotation.eulerAngles - this.lastRot.eulerAngles).WithX(0.0f).WithZ(0.0f);
          Vector3 vector3_1 = euler;
          Vector3 vector3_2 = this.EulerAngle2ForwardVector(eulerAngle + vector3_1);
          this.locomotion = (CharacterLocomotion) teamUnit.beObject.CharacterLocomotion;
          this.locomotion.AddSustainedForce(this.deltMove + (vector3_2 - normalized) * magnitude);
          this.locomotion.ExtraTorque *= Quaternion.Euler(euler);
        }
        else
        {
          Vector3 direction = beUnit.beObject.transform.position - this.lastPosition;
          float magnitude = direction.magnitude;
          Vector3 normalized = direction.normalized;
          Vector3 eulerAngle = this.ForwardVectorToEulerAngle(direction);
          rotation = this.target.beObject.transform.rotation;
          Vector3 vector3_3 = rotation.eulerAngles - this.lastRot.eulerAngles;
          Vector3 vector3_4 = vector3_3;
          Vector3 vector3_5 = this.EulerAngle2ForwardVector(eulerAngle + vector3_4);
          beUnit.beObject.transform.position += this.deltMove + (vector3_5 - normalized) * magnitude;
          beUnit.beObject.transform.eulerAngles += vector3_3;
        }
      }
    }
    this.lastPosition = this.target.beObject.transform.position;
    this.lastRot = this.target.beObject.transform.rotation;
  }

  public void End() => Timing.KillCoroutines(this.timer);

  private Vector3 EulerAngle2ForwardVector(Vector3 eulerAngle)
  {
    if (float.IsNaN(eulerAngle.x) || float.IsNaN(eulerAngle.y) || float.IsNaN(eulerAngle.z) || float.IsInfinity(eulerAngle.x) || float.IsInfinity(eulerAngle.y) || float.IsInfinity(eulerAngle.z))
      return Vector3.zero;
    eulerAngle.x = Mathf.Repeat(eulerAngle.x, 360f);
    eulerAngle.y = Mathf.Repeat(eulerAngle.y, 360f);
    eulerAngle.z = Mathf.Repeat(eulerAngle.z, 360f);
    Vector3 vector3 = new Vector3(0.0f, 0.0f, 1f);
    return (Quaternion.Euler(eulerAngle) * vector3).normalized;
  }

  private Vector3 ForwardVectorToEulerAngle(Vector3 direction)
  {
    Vector3 zero = Vector3.zero with
    {
      x = Mathf.Acos(Mathf.Sqrt((float) (((double) direction.x * (double) direction.x + (double) direction.z * (double) direction.z) / ((double) direction.x * (double) direction.x + (double) direction.y * (double) direction.y + (double) direction.z * (double) direction.z)))) * 57.29578f
    };
    if ((double) direction.y > 0.0)
      zero.x = 360f - zero.x;
    zero.y = Mathf.Atan2(direction.x, direction.z) * 57.29578f;
    if ((double) zero.y < 0.0)
      zero.y += 180f;
    if ((double) direction.x < 0.0)
      zero.y += 180f;
    zero.z = 0.0f;
    return zero;
  }
}
