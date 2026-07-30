// Decompiled with JetBrains decompiler
// Type: EntityComposer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.Spawner;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public abstract class EntityComposer : IReference
{
  public CommonNewEntityGroupComponent com;
  public BeObject m_CasterObj;
  public EntityObject m_EntityCreatorObj;
  public Vector3[] m_PosArray;
  public Quaternion[] m_RotationArray;
  public BeUnit[] m_TargetArray;
  public Vector3[] m_ScaleArray;
  public Vector3[] m_SpecialEndPosArray;
  public float[] BendDegreeArray;
  public float[] RotateAngleOnForwardAxisArray;
  public Vector3[] TargetPosArray;
  public EntityGroupType permutation;
  public int m_Count;
  protected int m_Center;
  public TPSData.PointType m_PointType;
  public bool m_bCustomPoint;
  public int m_MaxCount;
  public bool m_Loop;
  private int refCount;
  protected Dictionary<Vector3, float> _targetPosSingleAngle;

  public void Use() => ++this.refCount;

  public void UnUse()
  {
    --this.refCount;
    if (this.refCount > 0)
      return;
    ((IReference) this).Release();
  }

  public virtual int GetRealCount() => this.m_Count;

  public void Clear()
  {
    this.com = (CommonNewEntityGroupComponent) null;
    this.m_CasterObj = (BeObject) null;
    this.m_EntityCreatorObj = (EntityObject) null;
    this.m_PosArray = (Vector3[]) null;
    this.m_RotationArray = (Quaternion[]) null;
    this.m_TargetArray = (BeUnit[]) null;
    this.m_ScaleArray = (Vector3[]) null;
    this.m_SpecialEndPosArray = (Vector3[]) null;
    this.BendDegreeArray = (float[]) null;
    this.RotateAngleOnForwardAxisArray = (float[]) null;
    this.TargetPosArray = (Vector3[]) null;
    this.refCount = 0;
  }

  protected virtual void InternalCompose(int count)
  {
    this.m_Count = count;
    this.m_Center = (int) math.floor((float) count / 2f);
    this.m_PosArray = GameFramework.Pool.ArrayPool<Vector3>.Shared.Rent(count);
    this.m_RotationArray = GameFramework.Pool.ArrayPool<Quaternion>.Shared.Rent(count);
    this.m_TargetArray = GameFramework.Pool.ArrayPool<BeUnit>.Shared.Rent(count);
    this.m_ScaleArray = GameFramework.Pool.ArrayPool<Vector3>.Shared.Rent(count);
    this.BendDegreeArray = GameFramework.Pool.ArrayPool<float>.Shared.Rent(count);
    this.RotateAngleOnForwardAxisArray = GameFramework.Pool.ArrayPool<float>.Shared.Rent(count);
    this.TargetPosArray = GameFramework.Pool.ArrayPool<Vector3>.Shared.Rent(count);
    this.m_SpecialEndPosArray = GameFramework.Pool.ArrayPool<Vector3>.Shared.Rent(count);
    for (int index = 0; index < count; ++index)
      this.m_ScaleArray[index] = this.com == null || this.com.startScaleSpaceDynamic == null ? Vector3.one : (this.com.CreatorScaleMult == null ? this.com.startScaleSpaceDynamic.Value : (this.com.TargetBeUnit == null || this.com.TargetBeUnit.Value == null || !((UnityEngine.Object) this.com.TargetBeUnit.Value.beObject != (UnityEngine.Object) null) ? (this.com.Caster == null || !((UnityEngine.Object) this.com.Caster.beObject != (UnityEngine.Object) null) ? this.com.startScaleSpaceDynamic.Value : this.com.startScaleSpaceDynamic.Value * this.com.Caster.beObject.transform.localScale.x) : this.com.startScaleSpaceDynamic.Value * this.com.TargetBeUnit.Value.beObject.transform.localScale.x));
  }

  public virtual EntityComposition ComposeOne()
  {
    LogManager.LogError($"{this.com.OwnerExcelID}未实现{this.permutation}单个实体创建方式,请联系程序!!! {this.GetType().ToString()}");
    IEntityComposer[] entityComposerArray = this.Compose();
    return !(entityComposerArray[0] is EntityComposition) ? new EntityComposition() : (EntityComposition) entityComposerArray[0];
  }

  public IEntityComposer[] Compose()
  {
    int realCount = this.GetRealCount();
    this.InternalCompose(realCount);
    IEntityComposer[] entityComposerArray = GameFramework.Pool.ArrayPool<IEntityComposer>.Shared.Rent(realCount);
    switch (this.permutation)
    {
      case EntityGroupType.JointDistribution:
      case EntityGroupType.Sector:
      case EntityGroupType.LockTargetCountWithTarget:
      case EntityGroupType.LockTargetCountFixed:
      case EntityGroupType.RandomSector:
      case EntityGroupType.RegularHorizontally:
      case EntityGroupType.RegularSector:
      case EntityGroupType.PositioningBlowWithTargetCount:
      case EntityGroupType.PositioningBlowWithFixedCount:
      case EntityGroupType.RandomPositioningBlowWithFixedCount:
      case EntityGroupType.JointDistributionRandom:
        for (int index = 0; index < realCount; ++index)
        {
          EntityComposition entityComposition = EntityComposition.New() with
          {
            Position = this.m_PosArray[index],
            Rotation = this.m_RotationArray[index],
            Scale = this.m_ScaleArray[index],
            Target = this.m_TargetArray[index]
          };
          entityComposerArray[index] = (IEntityComposer) entityComposition;
        }
        break;
      case EntityGroupType.LockTargetBezierLerpMoverFixed:
      case EntityGroupType.LockTargetBezierLerpMoverWithTargetCount:
        for (int index = 0; index < realCount; ++index)
        {
          EntityBezierLerpComposition bezierLerpComposition = EntityBezierLerpComposition.New() with
          {
            Position = this.m_PosArray[index],
            Rotation = this.m_RotationArray[index],
            Scale = this.m_ScaleArray[index],
            Target = this.m_TargetArray[index]
          };
          entityComposerArray[index] = (IEntityComposer) bezierLerpComposition;
        }
        break;
      case EntityGroupType.Circle:
      case EntityGroupType.XFire:
        for (int index = 0; index < realCount; ++index)
        {
          EntityComposition entityComposition = EntityComposition.New() with
          {
            Position = this.m_PosArray[index],
            Rotation = this.m_RotationArray[index],
            SpecialEndPos = this.m_SpecialEndPosArray[index],
            Scale = this.m_ScaleArray[index],
            Target = this.m_TargetArray[index]
          };
          entityComposerArray[index] = (IEntityComposer) entityComposition;
        }
        break;
    }
    GameFramework.Pool.ArrayPool<Vector3>.Shared.Return(this.m_PosArray, true);
    GameFramework.Pool.ArrayPool<Quaternion>.Shared.Return(this.m_RotationArray, true);
    GameFramework.Pool.ArrayPool<BeUnit>.Shared.Return(this.m_TargetArray, true);
    GameFramework.Pool.ArrayPool<Vector3>.Shared.Return(this.m_ScaleArray, true);
    GameFramework.Pool.ArrayPool<float>.Shared.Return(this.BendDegreeArray, true);
    GameFramework.Pool.ArrayPool<float>.Shared.Return(this.RotateAngleOnForwardAxisArray, true);
    GameFramework.Pool.ArrayPool<Vector3>.Shared.Return(this.TargetPosArray, true);
    GameFramework.Pool.ArrayPool<Vector3>.Shared.Return(this.m_SpecialEndPosArray, true);
    return entityComposerArray;
  }

  private Vector3 GetOriginPos()
  {
    if (this.m_bCustomPoint)
      return this.m_CasterObj.GetBeObjectPos();
    if ((UnityEngine.Object) this.m_CasterObj != (UnityEngine.Object) null && (UnityEngine.Object) this.m_CasterObj.gameObject != (UnityEngine.Object) null)
      return this.m_CasterObj.GetPointPos(this.m_PointType);
    if ((UnityEngine.Object) this.m_EntityCreatorObj != (UnityEngine.Object) null && (UnityEngine.Object) this.m_EntityCreatorObj.gameObject != (UnityEngine.Object) null)
      return this.m_EntityCreatorObj.GetPointPos(this.m_PointType);
    LogManager.LogError("[EntityComposer] => m_CasterObj = Null && m_EntityCreatorObj = Null");
    return new Vector3(0.0f, 9999f, 0.0f);
  }

  protected Vector3 GetOriginPosOnGround()
  {
    LayerMask layerMask = (LayerMask) (1 << LayerManager.MovingPlatform);
    Vector3 pointPos;
    Vector3 originPosOnGround = pointPos = this.m_CasterObj.GetPointPos(this.m_PointType);
    Debug.DrawLine(pointPos, pointPos + Vector3.down * 200f, Color.red, 2f, false);
    RaycastHit hitInfo;
    if (!Physics.Linecast(pointPos, pointPos + Vector3.down * 200f, out hitInfo, (int) layerMask))
      originPosOnGround = hitInfo.point + Vector3.up * 1f;
    return originPosOnGround;
  }

  protected Vector3 GetCenterStartPos(CommonNewEntityGroupComponent com)
  {
    Vector3 centerStartPos = Vector3.zero;
    switch (com.startPosType)
    {
      case EntityGroupStartPosType.SelfEntity:
        centerStartPos = (UnityEngine.Object) this.m_EntityCreatorObj == (UnityEngine.Object) null ? this.GetOriginPos() : this.m_EntityCreatorObj.gameObject.transform.position;
        break;
      case EntityGroupStartPosType.Creator:
        centerStartPos = this.GetOriginPos();
        break;
      case EntityGroupStartPosType.Dynamic:
        centerStartPos = com.startDynamicPos.Value;
        break;
      case EntityGroupStartPosType.CreatorOnGround:
        centerStartPos = this.GetOriginPosOnGround();
        break;
      case EntityGroupStartPosType.Player:
        centerStartPos = Singleton<GameGlobalManager>.GetInstance().Character.gameObject.transform.position;
        break;
      case EntityGroupStartPosType.TargetArea:
        string areaName = com.areaName?.Value ?? "";
        if (string.IsNullOrEmpty(areaName))
          LogManager.LogError("根据Area获取位置失败!areaName 为空!");
        Vector3 zero = Vector3.zero;
        Singleton<RORSpawnManager>.instance.GetSpawnerPosByArea((AreaCtrlInter) Singleton<MapManager>.instance.activeRoom.areaCtrl, areaName, ref zero);
        centerStartPos = zero;
        break;
    }
    return centerStartPos;
  }

  protected Quaternion GetOriginQuaternion(BeObject origin)
  {
    return Quaternion.Euler(((UnityEngine.Object) this.m_EntityCreatorObj == (UnityEngine.Object) null ? (Component) origin : (Component) this.m_EntityCreatorObj).transform.localEulerAngles);
  }

  protected Quaternion GetCenterRotation(CommonNewEntityGroupComponent com, BeObject origin)
  {
    EntityGroupStartRotationType directionType = com.directionType;
    Vector3 one = Vector3.one;
    Quaternion centerRotation = Quaternion.identity;
    switch (directionType)
    {
      case EntityGroupStartRotationType.玩家准星朝向:
        centerRotation = Quaternion.LookRotation(com.Caster.CrossDirection());
        break;
      case EntityGroupStartRotationType.施法者当前身体朝向:
        if ((UnityEngine.Object) origin != (UnityEngine.Object) null)
        {
          centerRotation = Quaternion.Euler(origin.transform.localEulerAngles);
          break;
        }
        break;
      case EntityGroupStartRotationType.投射物自身方向:
        EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(com.UID);
        if (unit != null)
        {
          centerRotation = Quaternion.Euler(unit.beObject.transform.localEulerAngles);
          break;
        }
        break;
      case EntityGroupStartRotationType.施法者朝攻击目标方向:
        if ((UnityEngine.Object) origin != (UnityEngine.Object) null)
        {
          BeUnit attackTarget = origin.GetAttackTarget();
          centerRotation = attackTarget == null || attackTarget.Invalid() ? Quaternion.Euler(origin.transform.localEulerAngles) : Quaternion.LookRotation(attackTarget.beObject.transform.position - origin.transform.position);
          break;
        }
        break;
      case EntityGroupStartRotationType.固定朝上:
        centerRotation = Quaternion.LookRotation(Vector3.up);
        break;
      case EntityGroupStartRotationType.自定义World方向:
        if (com.dynamicTargetPos != null)
        {
          centerRotation = Quaternion.LookRotation(com.dynamicTargetPos.Value);
          break;
        }
        break;
      case EntityGroupStartRotationType.固定零:
        centerRotation = Quaternion.LookRotation(new Vector3(0.0f, 0.0f, 0.0001f));
        break;
      case EntityGroupStartRotationType.自定义旋转:
        if (com.dynamicTargetPos != null)
        {
          centerRotation = Quaternion.Euler(com.dynamicTargetPos.Value);
          break;
        }
        break;
      case EntityGroupStartRotationType.当前挂点方向:
        GameObject pointGameObject = origin.GetPointGameObject(com.PointType);
        if ((bool) (UnityEngine.Object) pointGameObject)
        {
          Quaternion q = Quaternion.Euler(Vector3.zero);
          centerRotation = (pointGameObject.transform.localToWorldMatrix * Matrix4x4.Rotate(q)).rotation;
          break;
        }
        centerRotation = Quaternion.identity;
        break;
      default:
        LogManager.LogError($"未实现类型：{directionType}");
        break;
    }
    return centerRotation;
  }

  protected Vector3 GetInverseTransPos(CommonNewEntityGroupComponent com, Vector3 startPos)
  {
    Vector3 inverseTransPos = startPos;
    BeObject beObject = com.startPosType != EntityGroupStartPosType.SelfEntity ? this.m_CasterObj : ((UnityEngine.Object) this.m_EntityCreatorObj == (UnityEngine.Object) null ? this.m_CasterObj : (BeObject) this.m_EntityCreatorObj);
    if (com.startPosDynamic != null && com.startPosDynamic.Value != Vector3.zero)
    {
      if ((UnityEngine.Object) beObject != (UnityEngine.Object) null)
        inverseTransPos = beObject.gameObject.transform.InverseTransformDirection(startPos);
      inverseTransPos += com.startPosDynamic.Value;
    }
    return inverseTransPos;
  }

  protected Vector3 GetWorldOffsetPos(CommonNewEntityGroupComponent com, Vector3 startPos)
  {
    Vector3 worldOffsetPos = startPos;
    BeObject beObject = com.startPosType != EntityGroupStartPosType.SelfEntity ? this.m_CasterObj : ((UnityEngine.Object) this.m_EntityCreatorObj == (UnityEngine.Object) null ? this.m_CasterObj : (BeObject) this.m_EntityCreatorObj);
    if (com.startPosDynamic != null && com.startPosDynamic.Value != Vector3.zero && (UnityEngine.Object) beObject != (UnityEngine.Object) null)
      worldOffsetPos = beObject.gameObject.transform.TransformDirection(startPos);
    return worldOffsetPos;
  }

  protected bool NoTargetList(CommonNewEntityGroupComponent com)
  {
    return com.targets == null || com.targets.Value == null || com.targets.Value.Count == 0;
  }

  protected void CalComposeTargetPos()
  {
    Vector3 centerStartPos = this.GetCenterStartPos(this.com);
    Vector3 fromDir = this.com.m_CenterDir.Value with
    {
      y = 0.0f
    };
    Dictionary<float, Vector3> source = new Dictionary<float, Vector3>();
    this._targetPosSingleAngle = new Dictionary<Vector3, float>();
    foreach (BeUnit beUnit in (IEnumerable<BeUnit>) this.com.targets?.Value ?? Enumerable.Empty<BeUnit>())
    {
      float angle;
      if (this.SingledAngle(fromDir, centerStartPos, beUnit, out angle))
      {
        float key = Mathf.Abs(angle);
        while (source.ContainsKey(key))
          key += 1f / 1000f;
        Vector3 pointPos = beUnit.beObject.GetPointPos(this.com.m_TargetPoint);
        if (this.com.m_TargetPoint == TPSData.PointType.chest && beUnit is EnemyUnit enemyUnit)
        {
          Vector3? targetAimPos = enemyUnit.GetTargetAimPos();
          if (targetAimPos.HasValue)
            pointPos = targetAimPos.Value;
        }
        source[key] = pointPos;
        this._targetPosSingleAngle[pointPos] = angle;
      }
    }
    IEnumerable<float> topMinisAngles = source.Keys.OrderBy<float, float>((Func<float, float>) (x => x)).Take<float>(this.m_Count);
    IEnumerable<Vector3> topKPos = source.Where<KeyValuePair<float, Vector3>>((Func<KeyValuePair<float, Vector3>, bool>) (kv => topMinisAngles.Contains<float>(kv.Key))).Select<KeyValuePair<float, Vector3>, Vector3>((Func<KeyValuePair<float, Vector3>, Vector3>) (x => x.Value));
    this._targetPosSingleAngle = this._targetPosSingleAngle.Where<KeyValuePair<Vector3, float>>((Func<KeyValuePair<Vector3, float>, bool>) (kv => topKPos.Contains<Vector3>(kv.Key))).ToDictionary<KeyValuePair<Vector3, float>, Vector3, float>((Func<KeyValuePair<Vector3, float>, Vector3>) (kv => kv.Key), (Func<KeyValuePair<Vector3, float>, float>) (kv => kv.Value));
    double num1 = (double) this._targetPosSingleAngle.Values.Max();
    float num2 = this._targetPosSingleAngle.Values.Min();
    double num3 = (double) num2;
    float num4 = (float) (num1 - num3) / (float) this.m_Count;
    int index1 = 0;
    Vector3 vector3 = Vector3.zero;
    for (int index2 = 0; index2 < this.m_Count; ++index2)
    {
      float num5 = num2 + (float) index2 * num4;
      float num6 = num2 + (float) (index2 + 1) * num4;
      foreach (KeyValuePair<Vector3, float> keyValuePair in this._targetPosSingleAngle)
      {
        if ((double) keyValuePair.Value <= (double) num6 && (double) keyValuePair.Value >= (double) num5)
        {
          this.TargetPosArray[index1] = keyValuePair.Key;
          ++index1;
          vector3 = keyValuePair.Key;
        }
      }
    }
    for (; index1 < this.m_Count; ++index1)
      this.TargetPosArray[index1] = vector3;
  }

  private bool SingledAngle(Vector3 fromDir, Vector3 startPos, BeUnit beUnit, out float angle)
  {
    angle = 0.0f;
    if (beUnit == null || beUnit.IsDead || beUnit.isDestroyed)
      return false;
    if (beUnit.UID == 0)
    {
      LogManager.LogError("@策划：目标列表的uid为0，一般情况为动态参数配置错误，检查配置");
      return false;
    }
    Vector3 to = (beUnit.beObject.transform.position - startPos) with
    {
      y = 0.0f
    };
    angle = Vector3.SignedAngle(fromDir, to, Vector3.up);
    return true;
  }

  protected void CalRotateAngleOnForwardAxis()
  {
    double num1 = (double) Mathf.Max(this._targetPosSingleAngle.Values.Max(), 90f);
    float num2 = Mathf.Min(this._targetPosSingleAngle.Values.Min(), -90f);
    double num3 = (double) num2;
    float num4 = (float) (num1 - num3) / (float) (this.m_Count + 1);
    float maxInclusive = num4 / 2f;
    for (int index = 0; index < this.m_Count; ++index)
    {
      float num5 = UnityEngine.Random.Range(-maxInclusive, maxInclusive);
      float num6 = num2 + (float) (index + 1) * num4 + num5;
      this.RotateAngleOnForwardAxisArray[index] = -num6;
    }
  }

  protected void CalBendDegree()
  {
    for (int index = 0; index < this.m_Count; ++index)
      this.BendDegreeArray[index] = UnityEngine.Random.Range(0.2f, 0.5f);
  }

  protected List<BeUnit> CullingTarget(List<BeUnit> list)
  {
    return list.Where<BeUnit>((Func<BeUnit, bool>) (beUnit => beUnit != null && !beUnit.isDestroyed && !beUnit.IsDead)).ToList<BeUnit>();
  }
}
