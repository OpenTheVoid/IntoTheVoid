// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AILookDirAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("持续看向组件")]
[TaskCategory("RORCustom/持续看向组件")]
public class AILookDirAct : Action
{
  [Header("方向枚举")]
  public AILookDirAct.LookDirType m_DirType;
  [Header("每帧转速")]
  public SharedFloat m_RotationSpd;
  [Header("投影到水平面")]
  public SharedBool project2plane;
  [Header("是否为每秒转速")]
  public SharedBool ISrps;
  [Header("相机距离朝向-层级")]
  public LayerMask CameraRayLayer;
  [Header("相机距离朝向-距离")]
  public SharedFloat distance;
  private BeAIObject beAiObject;
  [Header("朝向攻击目标方向 - 挂点")]
  public TPSData.PointType TargetPointType = TPSData.PointType.chest;
  [Header("更新方式")]
  public SharedBool UpdateType;
  private static Vector3 ZeroVector3 = new Vector3(0.0f, 0.0f, 1E-05f);
  private bool _update;
  private TaskStatus _status = TaskStatus.Running;

  public override void OnStart()
  {
    this.beAiObject = this.GetComponent<BeAIObject>();
    this._status = TaskStatus.Running;
    this._update = this.UpdateType.Value;
  }

  public override void OnFixedUpdate()
  {
    if (!this._update)
      return;
    this._Update();
  }

  private void _Update()
  {
    if (this._status != TaskStatus.Running)
      return;
    if (!(bool) (UnityEngine.Object) this.beAiObject || this.beAiObject.beUnit.Invalid())
    {
      this._status = TaskStatus.Failure;
    }
    else
    {
      Vector3 forward = new Vector3();
      switch (this.m_DirType)
      {
        case AILookDirAct.LookDirType.CrossDir:
          forward = !RoomManagerDemo.IsInMultiplayerGameOrWaiting() || !(this.beAiObject.beUnit?.OriginalCreator is CharacterUnit originalCreator1) || originalCreator1.Invalid() ? Utility.CrossDirection() : originalCreator1.CrossDirection();
          break;
        case AILookDirAct.LookDirType.AttackTargetDir:
          BeUnit attackTarget = this.beAiObject.beUnit?.beObject.GetAttackTarget();
          if (attackTarget != null && !attackTarget.Invalid())
          {
            forward = (attackTarget.beObject.GetPointPos(this.TargetPointType) - this.beAiObject.transform.position).normalized;
            break;
          }
          break;
        case AILookDirAct.LookDirType.CharaDir:
          SelfUnit selfUnit = Singleton<CharacterManager>.instance.Character;
          if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
            selfUnit = this.beAiObject.beUnit?.OriginalCreator as SelfUnit;
          if (selfUnit != null && !selfUnit.Invalid())
          {
            forward = (selfUnit.beObject.transform.position - this.beAiObject.transform.position).normalized;
            break;
          }
          break;
        case AILookDirAct.LookDirType.CrossDirIgnoreY:
          forward = (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() || !(this.beAiObject.beUnit?.OriginalCreator is CharacterUnit originalCreator2) || originalCreator2.Invalid() ? Utility.CrossDirection() : originalCreator2.CrossDirection()) with
          {
            y = 0.0f
          };
          forward = forward.normalized;
          break;
        case AILookDirAct.LookDirType.CharaChestDir:
          if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
          {
            BeUnit originalCreator3 = this.beAiObject.beUnit?.OriginalCreator;
            if (originalCreator3 != null && !originalCreator3.Invalid())
            {
              forward = originalCreator3.beObject.transform.forward;
              break;
            }
            break;
          }
          SelfUnit character = Singleton<CharacterManager>.instance.Character;
          if (character != null && !character.Invalid())
          {
            forward = character.beObject.transform.forward;
            break;
          }
          break;
        case AILookDirAct.LookDirType.CameraRayCast:
          forward = Utility.GetHitDistance(this.beAiObject.transform.position, this.distance.Value, this.CameraRayLayer);
          if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
          {
            if (this.beAiObject.beUnit?.OriginalCreator is CharacterUnit originalCreator4 && !originalCreator4.Invalid())
            {
              forward = originalCreator4.CrossDirection();
              break;
            }
            break;
          }
          forward = Utility.GetHitDistance(this.beAiObject.transform.position, this.distance.Value, this.CameraRayLayer);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
      if (forward == new Vector3())
      {
        this._status = TaskStatus.Failure;
      }
      else
      {
        SharedBool project2plane = this.project2plane;
        if ((project2plane != null ? (project2plane.Value ? 1 : 0) : 0) != 0)
          forward.y = 0.0f;
        if (forward == Vector3.zero)
          forward = AILookDirAct.ZeroVector3;
        Quaternion quaternion = Quaternion.LookRotation(forward);
        if ((double) Quaternion.Angle(this.beAiObject.transform.rotation, quaternion) <= 1.0 / 1000.0)
        {
          this._status = TaskStatus.Success;
        }
        else
        {
          float num = this.beAiObject.beUnit.BeUnitTimeScale();
          SharedBool isrps = this.ISrps;
          if ((isrps != null ? (isrps.Value ? 1 : 0) : 0) != 0)
            this.beAiObject.transform.rotation = Quaternion.RotateTowards(this.beAiObject.transform.rotation, quaternion, num * this.m_RotationSpd.Value * Time.deltaTime);
          else
            this.beAiObject.transform.rotation = Quaternion.RotateTowards(this.beAiObject.transform.rotation, quaternion, num * this.m_RotationSpd.Value);
          this._status = TaskStatus.Running;
        }
      }
    }
  }

  public override TaskStatus OnUpdate()
  {
    if (this._update)
      return this._status;
    this._Update();
    return this._status;
  }

  public override void OnEnd()
  {
    this.beAiObject = (BeAIObject) null;
    this._status = TaskStatus.Running;
    this._update = false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.beAiObject = (BeAIObject) null;
    this._update = false;
    this._status = TaskStatus.Inactive;
  }

  public enum LookDirType
  {
    [Header("准星方向")] CrossDir,
    [Header("朝向攻击目标方向")] AttackTargetDir,
    [Header("朝向玩家")] CharaDir,
    [Header("准星水平面的投影")] CrossDirIgnoreY,
    [Header("朝向玩家身体朝向")] CharaChestDir,
    [Header("相机距离朝向")] CameraRayCast,
  }
}
