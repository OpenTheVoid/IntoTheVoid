// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PositionOffsetUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.AddOns.Agility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime.Movement;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class PositionOffsetUtility
{
  public static void PositionOffset(
    PositionOffsetUtility.PositionOffsetData positionOffsetData)
  {
    SkillComponentBase skillComponent = positionOffsetData.skillComponent;
    Vector3 direction = positionOffsetData.direction;
    int lifeTime = positionOffsetData.lifeTime;
    LayerMask stop = positionOffsetData.stop;
    LayerMask stuck = positionOffsetData.stuck;
    bool stickOnGround = positionOffsetData.stickOnGround;
    bool ignoreLayer = positionOffsetData.ignoreLayer;
    float force = positionOffsetData.force;
    QueryTriggerInteraction triggerInteraction = positionOffsetData.queryTriggerInteraction;
    AnimationCurve animationCurve = positionOffsetData.animationCurve;
    float endReachedDistance = positionOffsetData.endReachedDistance;
    CampType camp = skillComponent.m_Caster.Camp;
    switch (camp)
    {
      case CampType.Char:
        if ((double) lifeTime <= (double) Time.deltaTime)
        {
          PositionOffsetUtility.PositionOffset_Character_Teleport(positionOffsetData);
          break;
        }
        PositionOffsetUtility.PositionOffset_Character_AddForce(positionOffsetData);
        break;
      case CampType.Enemy:
      case CampType.Neutrality:
      case CampType.Drone:
        if (!(skillComponent.m_Caster is BeAIUnit mCaster) || (Object) mCaster.beObject == (Object) null || (Object) mCaster.beObject.AI == (Object) null)
          break;
        if ((double) lifeTime <= (double) Time.deltaTime)
        {
          MoveData teleportRequest = MoveDataExtensions.CreateTeleportRequest(direction, stop, stuck, triggerInteraction);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAIUnit, MoveData>("GameEventEnemyTeleport", skillComponent.m_Caster as BeAIUnit, teleportRequest);
          break;
        }
        MoveData moveRequest = MoveDataExtensions.CreateMoveRequest(direction, lifeTime, stop, stuck, stickOnGround, ignoreLayer, force, triggerInteraction, animationCurve: animationCurve, endReachedDistance: endReachedDistance);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAIUnit, MoveData>("GameEventEnemyMove", skillComponent.m_Caster as BeAIUnit, moveRequest);
        break;
      default:
        Debug.LogError((object) $"位移技能错误：{camp} 阵营还未实现位移技能");
        break;
    }
  }

  private static void PositionOffset_Character_Teleport(
    PositionOffsetUtility.PositionOffsetData data)
  {
    SkillComponentBase skillComponent = data.skillComponent;
    Vector3 direction = data.direction;
    LayerMask stop = data.stop;
    LayerMask stuck = data.stuck;
    Vector3 position1 = skillComponent.m_CasterObj.transform.position;
    Vector3 position2 = position1 + direction;
    if (!(skillComponent.m_CasterObj is CharacterObject mCasterObj))
      return;
    UltimateCharacterLocomotion characterLocomotion = mCasterObj.CharacterLocomotion;
    RaycastHit result = new RaycastHit();
    float height = characterLocomotion.Height;
    if (mCasterObj.SingleCast(direction, height * Vector3.up, (int) stuck | (int) stop, ref result, QueryTriggerInteraction.Ignore))
    {
      if ((double) Vector3.Distance(new Vector3(result.point.x, position1.y, result.point.x), position1) <= 0.10000000149011612)
        return;
      position2 = result.point;
    }
    else
    {
      Vector3 offset = direction + Vector3.up * height;
      if (mCasterObj.SingleCast(height * Vector3.down, offset, (int) stuck | (int) stop, ref result, QueryTriggerInteraction.Ignore))
        position2 = result.point;
    }
    if (data.setCameraDamping)
    {
      Vector3 vector3 = position2 - position1;
      if (mCasterObj is SelfObject selfObject)
        selfObject.CameraAddPositionForce(-vector3);
    }
    characterLocomotion.SetPosition(position2, false);
  }

  private static void PositionOffset_Character_AddForce(
    PositionOffsetUtility.PositionOffsetData data)
  {
    SkillComponentBase skillComponent = data.skillComponent;
    Vector3 direction = data.direction;
    BeUnit lookTarget = data.lookTarget;
    bool setRotation = data.setRotation;
    int lifeTime = data.lifeTime;
    LayerMask stop = data.stop;
    LayerMask stuck = data.stuck;
    bool ignoreLayer = data.ignoreLayer;
    bool ignoreLocalMove = data.ignoreLocalMove;
    if (!(skillComponent.m_CasterObj is CharacterObject mCasterObj))
      return;
    DashEx ability = mCasterObj.CharacterLocomotion.GetAbility<DashEx>();
    if (ability == null)
    {
      LogManager.SkillLogError(skillComponent, "获取 DashEx ability 为空");
    }
    else
    {
      ability.SetupDirectionDash((float) lifeTime / 1000f, direction, setRotation, (LayerMask) ((int) stop | (int) stuck), ignoreLayer, ignoreLocalMove, data.ContinuedSetRotation, data.PlayStopAnim, lookTarget);
      if (ability.IsActive)
        ability.StopAbility();
      ability.StartAbility();
      if (mCasterObj is SelfObject selfObject)
      {
        if (data.CameraSmoothCurve != null)
          selfObject.CameraSmooth(data.Duration, data.CameraSmoothCurve);
        if (data.setCameraDamping)
        {
          Vector3 position = skillComponent.m_CasterObj.transform.position;
          Vector3 vector3 = position + direction - position;
          selfObject.CameraAddPositionForce(-vector3);
        }
      }
      AnimationCurve cameraSmoothCurve = data.CameraSmoothCurve;
    }
  }

  public static void PositionOffset_BeatBackEnemy(
    BeUnit beEnemy,
    float distance,
    int lifeTime,
    bool stickOnGround,
    AnimationCurve animationCurve)
  {
    if (!(beEnemy is EnemyUnit) || beEnemy.HasState(StateFlag.DontBeBeatBack) || (Object) beEnemy.beObject == (Object) null)
      return;
    Vector3 position = beEnemy.beObject.transform.position;
    Vector3 normalized = beEnemy.beObject.transform.forward.WithY(0.0f).normalized;
    Vector3 vector3 = normalized * distance;
    Vector3 end = normalized * distance + position;
    Debug.DrawLine(position, end, Color.black, 5f, false);
    MoveData moveData = new MoveData()
    {
      direction = vector3,
      lifeTime = lifeTime,
      stop = (LayerMask) (1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Character),
      stuck = (LayerMask) (1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject | 1 << LayerManager.Character),
      animationCurve = animationCurve,
      stickOnGround = stickOnGround,
      Priority = 1
    };
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAIUnit, MoveData>("GameEventEnemyMove", (BeAIUnit) beEnemy, moveData);
  }

  public struct PositionOffsetData
  {
    public SkillComponentBase skillComponent { get; set; }

    public Vector3 direction { get; set; }

    public BeUnit lookTarget { get; set; }

    public bool setRotation { get; set; }

    public bool setCameraDamping { get; set; }

    public int lifeTime { get; set; }

    public LayerMask stop { get; set; }

    public LayerMask stuck { get; set; }

    public bool stickOnGround { get; set; }

    public AnimationCurve CameraSmoothCurve { get; set; }

    public float Duration { get; set; }

    public bool ignoreLayer { get; set; }

    public float force { get; set; }

    public QueryTriggerInteraction queryTriggerInteraction { get; set; }

    public AnimationCurve animationCurve { get; set; }

    public float endReachedDistance { get; set; }

    public bool ignoreLocalMove { get; set; }

    public bool PlayStopAnim { get; set; }

    public bool ContinuedSetRotation { get; set; }

    public static PositionOffsetUtility.PositionOffsetData Default()
    {
      return new PositionOffsetUtility.PositionOffsetData()
      {
        ignoreLayer = true,
        force = 1f,
        queryTriggerInteraction = QueryTriggerInteraction.Ignore,
        animationCurve = (AnimationCurve) null,
        endReachedDistance = 0.0f,
        ignoreLocalMove = false,
        PlayStopAnim = true
      };
    }
  }
}
