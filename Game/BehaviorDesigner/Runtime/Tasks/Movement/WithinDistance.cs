// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.WithinDistance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using GameFramework.Pool;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("检测目标是否在范围内")]
[TaskCategory("Movement")]
public class WithinDistance : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否反转结果(判断不在范围或招不到目标)")]
  public bool revert;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object that we are searching for")]
  public SharedGameObject targetObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The tag of the object that we are searching for")]
  public SharedString targetTag;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("检测物体的LayerMask")]
  public LayerMask objectLayerMask;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("距离配置类型")]
  public DistanceType distanceType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置技能序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("球形检测半径")]
  public SharedFloat radius = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("判断距离")]
  public SharedFloat magnitude = (SharedFloat) 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用仇恨值排名系统(仇恨值优先于视距筛选生效)")]
  public SharedBool useHatredJudge;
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
  private List<float> disOffset;
  private BeAIObject m_AIObj;
  private Collider2D[] results;
  private Collider[] results_3d;

  public override void OnAwake()
  {
    this.m_AIObj = this.gameObject.GetComponent<BeAIObject>();
    this.objects = new List<GameObject>();
    this.disOffset = new List<float>();
  }

  public override void OnStart()
  {
    this.results = GameFramework.Pool.ArrayPool<Collider2D>.Shared.Rent(20);
    this.results_3d = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(20);
    this.objects.Clear();
    this.disOffset.Clear();
    BehaviorData.SetDistance((BeUnit) this.m_AIObj.beUnit, this.distanceType, ref this.magnitude, this.index.Value);
    if ((Object) this.targetObject.Value != (Object) null)
    {
      this.objects.Add(this.targetObject.Value);
      BeObject componentInChildren = this.targetObject.Value.GetComponentInChildren<BeObject>();
      this.disOffset.Add((bool) (Object) componentInChildren ? componentInChildren.GetBeObjectDisOffset() : 0.0f);
    }
    else
    {
      if (string.IsNullOrEmpty(this.targetTag.Value))
        return;
      foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.targetTag.Value))
      {
        this.objects.Add(gameObject);
        this.disOffset.Add(0.0f);
      }
    }
  }

  public override TaskStatus OnUpdate()
  {
    if (!(bool) (Object) this.m_AIObj)
      return TaskStatus.Failure;
    if (this.objects == null)
      this.objects = new List<GameObject>();
    if (this.objects.Count == 0)
    {
      this.objects.Clear();
      this.disOffset.Clear();
      if (this.usePhysics2D)
      {
        Physics2D.OverlapCircleNonAlloc((Vector2) this.transform.position, this.radius.Value, this.results, this.objectLayerMask.value);
        for (int index = 0; index < this.results.Length; ++index)
        {
          GameObject gameObject = this.results[index]?.gameObject;
          if ((bool) (Object) gameObject)
          {
            HurtBox component = gameObject.GetComponent<HurtBox>();
            if ((bool) (Object) component && (bool) (Object) component.TryGetOwnerBeObject())
            {
              this.objects.Add(component.TryGetOwnerBeObject().gameObject);
              this.disOffset.Add(component.TryGetOwnerBeObject().GetBeObjectDisOffset());
            }
          }
        }
      }
      else
      {
        Physics.OverlapSphereNonAlloc(this.transform.position, this.radius.Value, this.results_3d, this.objectLayerMask.value);
        for (int index = 0; index < this.results_3d.Length; ++index)
        {
          GameObject gameObject = this.results_3d[index]?.gameObject;
          if ((bool) (Object) gameObject)
          {
            HurtBox component = gameObject.GetComponent<HurtBox>();
            if ((bool) (Object) component && (bool) (Object) component.TryGetOwnerBeObject())
            {
              this.objects.Add(component.TryGetOwnerBeObject().gameObject);
              this.disOffset.Add(component.TryGetOwnerBeObject().GetBeObjectDisOffset());
            }
          }
        }
      }
    }
    GameObject target;
    if (this.useHatredJudge.Value && this.m_AIObj.AIObjectFindTargetByHatred(this.objects, out target))
    {
      this.returnedObject.Value = target;
      return !this.revert ? TaskStatus.Success : TaskStatus.Failure;
    }
    for (int index = 0; index < this.objects.Count; ++index)
    {
      if ((bool) (Object) this.objects[index] && (double) (this.objects[index].transform.position.AstarPosFixed(this.m_AIObj.beUnit.HasFlag(AIFlag.CanFly)) - (this.transform.position + this.offset.Value)).magnitude < (double) this.magnitude.Value + (double) this.disOffset[index])
      {
        if (this.lineOfSight.Value)
        {
          if ((Object) MovementUtility.LineOfSight(this.transform, this.offset.Value, this.objects[index], this.targetOffset.Value, this.usePhysics2D, this.ignoreLayerMask.value, this.drawDebugRay.Value) != (Object) null)
          {
            this.returnedObject.Value = this.objects[index];
            return !this.revert ? TaskStatus.Success : TaskStatus.Failure;
          }
        }
        else
        {
          this.returnedObject.Value = this.objects[index];
          return !this.revert ? TaskStatus.Success : TaskStatus.Failure;
        }
      }
    }
    return !this.revert ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_AIObj = (BeAIObject) null;
    this.objects = (List<GameObject>) null;
    this.disOffset = (List<float>) null;
    this.results = (Collider2D[]) null;
    this.results_3d = (Collider[]) null;
  }

  public override void OnEnd()
  {
    GameFramework.Pool.ArrayPool<Collider2D>.Shared.Return(this.results, true);
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(this.results_3d, true);
    this.results = (Collider2D[]) null;
    this.results_3d = (Collider[]) null;
    this.objects?.Clear();
    this.disOffset?.Clear();
  }

  public override void OnDrawGizmos()
  {
  }
}
