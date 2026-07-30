// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.DroneWithinDistance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Drone判断距离内组件")]
[TaskCategory("Movement")]
public class DroneWithinDistance : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object that we are searching for")]
  public SharedGameObject targetObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The tag of the object that we are searching for")]
  public SharedString targetTag;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("检测物体的LayerMask")]
  public LayerMask objectLayerMask;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("范围配置类型")]
  public DistanceType distanceType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置技能序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("判断范围")]
  public SharedFloat range = (SharedFloat) 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用仇恨值排名系统(仇恨值优先于视距筛选生效)")]
  public SharedBool hatredJudge;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用镜头方向的目标(镜头方向的目标优先于仇恨值)")]
  public SharedBool CameraLookJudge;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用视距内筛选")]
  public SharedBool lineOfSight;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The LayerMask of the objects to ignore when performing the line of sight check")]
  public LayerMask ignoreLayerMask;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the 2D version be used?")]
  public bool usePhysics2D;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The raycast offset relative to the pivot position")]
  public SharedVector3 offset;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target raycast offset relative to the pivot position")]
  public SharedVector3 targetOffset;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should a debug look ray be drawn to the scene view?")]
  public SharedBool drawDebugRay;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("返回符合条件的目标对象列表")]
  public SharedGameObject returnedObject;
  private List<GameObject> objects;
  private float sqrMagnitude;
  private AlliedObject _mAlliedObj;
  private AlliedUnit m_DroneUnit;

  public override void OnStart()
  {
    this._mAlliedObj = this.gameObject.GetComponent<AlliedObject>();
    this.objects = new List<GameObject>();
    this.m_DroneUnit = this._mAlliedObj.beUnit;
    if (this.m_DroneUnit == null)
      throw new ArgumentNullException("@[BehaviorDesigner-DroneWithinDistance]获取EnemyUnit失败");
    BehaviorData.SetDistance((BeUnit) this.m_DroneUnit, this.distanceType, ref this.range, this.index.Value);
    this.sqrMagnitude = this.range.Value * this.range.Value;
    this.objects.Clear();
    if ((UnityEngine.Object) this.targetObject.Value != (UnityEngine.Object) null)
      this.objects.Add(this.targetObject.Value);
    else if (!string.IsNullOrEmpty(this.targetTag.Value))
    {
      foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.targetTag.Value))
        this.objects.Add(gameObject);
    }
    if ((this.objectLayerMask.value & 1 << LayerManager.Enemy) != 0)
      return;
    this.hatredJudge = (SharedBool) false;
  }

  public override TaskStatus OnUpdate()
  {
    if (this.objects.Count == 0)
    {
      this.objects.Clear();
      if (this.usePhysics2D)
      {
        foreach (Component component in Physics2D.OverlapCircleAll((Vector2) this.transform.position, this.range.Value, this.objectLayerMask.value))
          this.objects.Add(component.gameObject);
      }
      else
      {
        foreach (Component component in Physics.OverlapSphere(this.transform.position, this.range.Value, this.objectLayerMask.value))
          this.objects.Add(component.gameObject);
      }
    }
    if (this.hatredJudge.Value)
    {
      this.SetDroneAttackTarget(Singleton<EnemyManager>.instance.DroneTryFindTarget(this.transform.position, this.range.Value, this.CameraLookJudge.Value)?.gameObject);
      return (UnityEngine.Object) this.returnedObject.Value != (UnityEngine.Object) null ? TaskStatus.Success : TaskStatus.Failure;
    }
    for (int index = 0; index < this.objects.Count; ++index)
    {
      if (!((UnityEngine.Object) this.objects[index] == (UnityEngine.Object) null) && (double) Vector3.SqrMagnitude(this.objects[index].transform.position - (this.transform.position + this.offset.Value)) < (double) this.sqrMagnitude)
      {
        if (this.lineOfSight.Value)
        {
          if ((UnityEngine.Object) MovementUtility.LineOfSight(this.transform, this.offset.Value, this.objects[index], this.targetOffset.Value, this.usePhysics2D, this.ignoreLayerMask.value, this.drawDebugRay.Value) != (UnityEngine.Object) null)
          {
            this.SetDroneAttackTarget(this.objects[index]);
            return TaskStatus.Success;
          }
        }
        else
        {
          this.SetDroneAttackTarget(this.objects[index]);
          return TaskStatus.Success;
        }
      }
    }
    return TaskStatus.Failure;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.objects = (List<GameObject>) null;
    this.sqrMagnitude = 0.0f;
    this._mAlliedObj = (AlliedObject) null;
    this.m_DroneUnit = (AlliedUnit) null;
  }

  private void SetDroneAttackTarget(GameObject target)
  {
    this.returnedObject.Value = target;
    this._mAlliedObj.Target = target;
  }

  public override void OnDrawGizmos()
  {
  }
}
