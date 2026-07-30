// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.CommonSeekEmyAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("找寻范围内敌方单位")]
[TaskCategory("RORCustom/寻敌组件")]
public class CommonSeekEmyAct : Action
{
  [Header("目标刷新方式")]
  public CommonSeekEmyAct.RefreshTargetType refreshType = CommonSeekEmyAct.RefreshTargetType.RefreshEvery;
  [Header("检测半径")]
  public SharedInt m_CheckRange;
  [Header("目标")]
  public SharedBeUnit m_Target;
  [Header("仇恨目标")]
  public SharedGameObject m_hatredTarget;
  [Header("检测数量")]
  public SharedInt m_CheckNum;
  [Header("敌方检测层级")]
  public LayerMask m_Layer;
  [Header("是否检测到目标")]
  public SharedBool m_Bool;
  [Header("单位优先级过滤类型")]
  public CommonSeekEmyAct.PriorityFilterType[] filterArray;
  [Header("是否启用障碍物检测")]
  public bool openBlockCheck;
  [Header("障碍物层检测")]
  public LayerMask blockLayer;
  public CampType teamCom;
  private Collider[] hitColliders;
  private BeAIObject ownerObject;
  private RaycastHit[] blockRaycast;

  public override void OnStart()
  {
    if (this.blockRaycast == null)
      this.blockRaycast = new RaycastHit[1];
    this.ownerObject = this.Owner.GetComponent<BeAIObject>();
  }

  public override TaskStatus OnUpdate()
  {
    if (!(bool) (UnityEngine.Object) this.ownerObject || this.ownerObject.beUnit.Invalid() || !this.ownerObject.Visible)
      return TaskStatus.Failure;
    this.EnsureColliderArrayCapacity();
    Vector3 position = this.ownerObject.beUnit.beObject.GetPointGameObject(PointType.chest).transform.position;
    if (this.TryHandleExistingTarget(position))
      return TaskStatus.Success;
    int num = Physics.OverlapSphereNonAlloc(position, (float) this.m_CheckRange.Value, this.hitColliders, (int) this.m_Layer);
    if (num <= 0)
    {
      this.m_Bool.Value = false;
      return TaskStatus.Failure;
    }
    if (this.openBlockCheck && (int) this.blockLayer != 0)
    {
      num = this.FilterBlockedColliders(position, this.hitColliders, num);
      if (num <= 0)
      {
        this.m_Bool.Value = false;
        return TaskStatus.Failure;
      }
    }
    BeObject targetBeObject = PriorityFilter.GeyTarget(this.ownerObject, this.hitColliders, num, this.filterArray);
    if ((UnityEngine.Object) targetBeObject != (UnityEngine.Object) null)
    {
      this.SetTarget(targetBeObject);
      return TaskStatus.Success;
    }
    if (this.TryPickRandomTarget(num))
      return TaskStatus.Success;
    this.m_Bool.Value = false;
    return TaskStatus.Failure;
  }

  private void EnsureColliderArrayCapacity()
  {
    if (this.hitColliders == null || this.hitColliders.Length < this.m_CheckNum.Value)
      this.hitColliders = new Collider[this.m_CheckNum.Value];
    else
      Array.Clear((Array) this.hitColliders, 0, this.hitColliders.Length);
  }

  private bool TryHandleExistingTarget(Vector3 ownerPos)
  {
    if (this.m_Target.Value != null && !this.m_Target.Value.Invalid())
    {
      if (this.refreshType == CommonSeekEmyAct.RefreshTargetType.RefreshNotAlive)
      {
        this.m_Bool.Value = true;
        return true;
      }
      if (this.refreshType == CommonSeekEmyAct.RefreshTargetType.RefreshNotInRange)
      {
        Vector3 dir = this.m_Target.Value.beObject.CachedTransform.position - ownerPos;
        if ((double) dir.sqrMagnitude <= Math.Pow((double) this.m_CheckRange.Value, 2.0) && (!this.openBlockCheck || (int) this.blockLayer == 0 || !this.BlockRaycastCheck(ownerPos, dir)))
        {
          this.m_Bool.Value = true;
          return true;
        }
      }
    }
    return false;
  }

  private int FilterBlockedColliders(Vector3 ownerPos, Collider[] colliders, int count)
  {
    int index1 = 0;
    for (int index2 = 0; index2 < count; ++index2)
    {
      Collider collider = colliders[index2];
      if (!((UnityEngine.Object) collider == (UnityEngine.Object) null))
      {
        Vector3 dir = collider.transform.position - ownerPos;
        if (!this.BlockRaycastCheck(ownerPos, dir) && this.CheckCamp(collider))
        {
          if (index1 != index2)
            colliders[index1] = collider;
          ++index1;
        }
      }
    }
    for (int index3 = index1; index3 < count; ++index3)
      colliders[index3] = (Collider) null;
    return index1;
  }

  private bool TryPickRandomTarget(int hitCount)
  {
    TPS.RunTime.Util.RandomArrayT<Collider>(this.hitColliders);
    for (int index = 0; index < hitCount; ++index)
    {
      Collider hitCollider = this.hitColliders[index];
      if (!((UnityEngine.Object) hitCollider == (UnityEngine.Object) null))
      {
        BeObject beObject = hitCollider.gameObject.TryGetBeObject();
        if (!((UnityEngine.Object) beObject == (UnityEngine.Object) null))
        {
          BeUnit beUnit = beObject.beUnit;
          if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) == 0 && Singleton<ThreatManager>.instance.CanBeThreatTarget(beObject.beUnit))
          {
            this.SetTarget(beObject);
            return true;
          }
        }
      }
    }
    return false;
  }

  private void Shuffle(Collider[] array, int count)
  {
    for (int minInclusive = 0; minInclusive < count; ++minInclusive)
    {
      Collider collider = array[minInclusive];
      int index = UnityEngine.Random.Range(minInclusive, count);
      array[minInclusive] = array[index];
      array[index] = collider;
    }
  }

  private void SetTarget(BeObject targetBeObject)
  {
    this.m_Target.Value = targetBeObject.beUnit;
    this.m_Bool.Value = true;
    this.ownerObject.Target = targetBeObject.gameObject;
    this.m_hatredTarget.Value = this.ownerObject.Target;
    this.ownerObject.SetDynamicAttackTarget(targetBeObject.beUnit);
  }

  private bool CheckCamp(Collider collider)
  {
    BeObject objectByCollider = collider.TryGetBeObjectByCollider();
    return (UnityEngine.Object) objectByCollider == (UnityEngine.Object) null || objectByCollider.beUnit == null || this.teamCom == CampType.Null || objectByCollider.beUnit.Camp == this.teamCom;
  }

  private bool BlockRaycastCheck(Vector3 pos1, Vector3 dir)
  {
    return Physics.RaycastNonAlloc(pos1, dir.normalized, this.blockRaycast, dir.magnitude, (int) this.blockLayer) > 0;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.hitColliders = (Collider[]) null;
    this.ownerObject = (BeAIObject) null;
    this.blockRaycast = (RaycastHit[]) null;
  }

  public enum PriorityFilterType
  {
    Null,
    [Header("玩家攻击目标优先")] CharacterTarget,
    [Header("距离最近优先")] DistanceWithUnit,
    [Header("在范围内随机取")] DistanceWithUnitAndRandom,
  }

  public enum RefreshTargetType
  {
    [Header("每次都重新")] RefreshEvery = 1,
    [Header("不在寻敌范围内刷新")] RefreshNotInRange = 2,
    [Header("死亡后刷新")] RefreshNotAlive = 4,
  }
}
