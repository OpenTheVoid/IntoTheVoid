// Decompiled with JetBrains decompiler
// Type: EnemyComposer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.Spawner;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public abstract class EnemyComposer
{
  public EnemyComposerFactory.EnemyComposerData m_Data;
  public EntityObject m_EntityCreatorObj;
  public BeObject m_CasterObj;
  public Vector3[] m_PosArray;
  public Quaternion[] m_RotationArray;
  public int m_Count;
  protected int m_Center;
  public TPSData.PointType m_PointType;
  public bool m_bCustomPoint;
  public int m_MaxCount;
  public bool m_Loop;

  public virtual int GetRealCount() => this.m_Count;

  protected virtual void InternalCompose(int count)
  {
    this.m_Count = count;
    this.m_Center = (int) math.floor((float) (count / 2));
    this.m_PosArray = new Vector3[count];
    this.m_RotationArray = new Quaternion[count];
  }

  public EnemyComposer.EnemyComposition[] Compose()
  {
    int realCount = this.GetRealCount();
    this.InternalCompose(realCount);
    EnemyComposer.EnemyComposition[] enemyCompositionArray = new EnemyComposer.EnemyComposition[realCount];
    for (int index = 0; index < realCount; ++index)
    {
      enemyCompositionArray[index].Position = this.m_PosArray[index];
      enemyCompositionArray[index].Rotation = this.m_RotationArray[index];
    }
    return enemyCompositionArray;
  }

  private Vector3 GetOriginPos()
  {
    return this.m_bCustomPoint ? this.m_CasterObj.GetBeObjectPos() : this.m_CasterObj.GetPointPos(this.m_PointType);
  }

  protected Vector3 GetOriginPosOnGround()
  {
    LayerMask layerMask = (LayerMask) (1 << LayerManager.MovingPlatform);
    Vector3 pointPos;
    Vector3 originPosOnGround = pointPos = this.m_CasterObj.GetPointPos(this.m_PointType);
    RaycastHit hitInfo;
    if (!Physics.Linecast(pointPos, pointPos + Vector3.down * 200f, out hitInfo, (int) layerMask))
      originPosOnGround = hitInfo.point + Vector3.up * 1f;
    return originPosOnGround;
  }

  protected Vector3 GetCenterStartPos(EnemyComposerFactory.EnemyComposerData data)
  {
    Vector3 centerStartPos = Vector3.zero;
    switch (data.startPosType)
    {
      case EntityGroupStartPosType.SelfEntity:
        centerStartPos = (Object) this.m_EntityCreatorObj == (Object) null ? this.GetOriginPos() : this.m_EntityCreatorObj.gameObject.transform.position;
        break;
      case EntityGroupStartPosType.Creator:
        centerStartPos = this.GetOriginPos();
        break;
      case EntityGroupStartPosType.Dynamic:
        centerStartPos = data.startDynamicPos;
        break;
      case EntityGroupStartPosType.CreatorOnGround:
        centerStartPos = this.GetOriginPosOnGround();
        break;
      case EntityGroupStartPosType.Player:
        centerStartPos = Singleton<GameGlobalManager>.GetInstance().Character.gameObject.transform.position;
        break;
      case EntityGroupStartPosType.TargetArea:
        string areaName = this.m_Data.areaName;
        if (string.IsNullOrEmpty(areaName))
          LogManager.LogError("根据Area获取位置失败!areaName 为空!");
        Vector3 zero = Vector3.zero;
        Singleton<RORSpawnManager>.instance.GetSpawnerPosByArea((AreaCtrlInter) Singleton<MapManager>.instance.activeRoom.areaCtrl, areaName, ref zero);
        centerStartPos = zero;
        break;
    }
    return centerStartPos;
  }

  protected Quaternion GetCenterRotation(BeObject origin)
  {
    EntityGroupStartRotationType directionType = this.m_Data.directionType;
    Vector3 one = Vector3.one;
    Quaternion centerRotation = Quaternion.identity;
    switch (directionType)
    {
      case EntityGroupStartRotationType.玩家准星朝向:
        centerRotation = Quaternion.LookRotation(Utility.CrossDirection());
        break;
      case EntityGroupStartRotationType.施法者当前身体朝向:
        if ((Object) origin != (Object) null)
        {
          centerRotation = Quaternion.Euler(origin.transform.localEulerAngles);
          break;
        }
        break;
      case EntityGroupStartRotationType.投射物自身方向:
        EntityUnit unit = Singleton<EntityManager>.GetInstance().GetUnit(this.m_Data.creator.UID);
        if (unit != null)
        {
          centerRotation = Quaternion.Euler(unit.beObject.transform.localEulerAngles);
          break;
        }
        break;
      case EntityGroupStartRotationType.施法者朝攻击目标方向:
        if ((Object) origin != (Object) null)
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
        centerRotation = Quaternion.LookRotation(this.m_Data.dynamicTargetPos);
        break;
      case EntityGroupStartRotationType.固定零:
        centerRotation = Quaternion.LookRotation(new Vector3(0.0f, 0.0f, 0.0001f));
        break;
      case EntityGroupStartRotationType.自定义旋转:
        centerRotation = Quaternion.Euler(this.m_Data.dynamicTargetPos);
        break;
      default:
        LogManager.LogError($"未实现类型：{directionType}");
        break;
    }
    return centerRotation;
  }

  public struct EnemyComposition
  {
    public Vector3 Position;
    public Quaternion Rotation;

    public static EnemyComposer.EnemyComposition New() => new EnemyComposer.EnemyComposition();
  }
}
