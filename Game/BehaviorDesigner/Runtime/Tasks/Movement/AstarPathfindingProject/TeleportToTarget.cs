// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.TeleportToTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("闪现到目标附近")]
[TaskCategory("Movement/A* Pathfinding Project")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SeekIcon.png")]
public class TeleportToTarget : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("圆周运动圆心配置类型")]
  public TeleportToTarget.TeleportTargetEnum targetType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("闪现的目标")]
  public SharedGameObject Target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("指定Area点")]
  public SharedString areaName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("目标周围半径区域半径（最小值）")]
  public float RadiusMin;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("目标周围半径区域半径（最大值）")]
  public float RadiusMax;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("目标正前方的扇形角度")]
  public float Angle;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("如果是玩家的可以，则使用准星方向作为扇形的正前方")]
  public bool UseCrossFireDirIfIsCharacter;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最大尝试次数（如果找不到合法的传送点会反复尝试寻找新的传送点）")]
  public int MaxTry = 3;
  private bool m_Success;
  private Vector3 m_TeleportPos;

  public override void OnStart()
  {
    base.OnStart();
    Vector3 vec = Vector3.zero;
    switch (this.targetType)
    {
      case TeleportToTarget.TeleportTargetEnum.根据目标:
        vec = this.Target.Value.transform.position;
        break;
      case TeleportToTarget.TeleportTargetEnum.根据Area获取:
        Singleton<RORSpawnManager>.instance.GetSpawnerPosByArea((AreaCtrlInter) Singleton<MapManager>.instance.activeRoom.areaCtrl, this.areaName.Value, ref vec);
        break;
    }
    Vector3 vector3_1 = Vector3.zero;
    if (this.targetType == TeleportToTarget.TeleportTargetEnum.根据目标)
      vector3_1 = this.GetForwardDir();
    this.m_Success = false;
    int num = 0;
    Vector3 vector3_2 = Vector3.zero;
    while (num < this.MaxTry)
    {
      ++num;
      if (this.targetType == TeleportToTarget.TeleportTargetEnum.根据目标)
        vector3_2 = (Quaternion.AngleAxis(Random.Range((float) (-(double) this.Angle / 2.0), this.Angle / 2f), Vector3.up) * vector3_1).normalized * Random.Range(this.RadiusMin, this.RadiusMax);
      this.m_TeleportPos = vec + vector3_2;
      this.m_Success = Utility.IsInNavMesh(this.m_TeleportPos);
      if (this.m_Success)
        break;
    }
  }

  private Vector3 GetForwardDir()
  {
    Vector3 vector3;
    if (this.UseCrossFireDirIfIsCharacter && this.Target.Value.TryGetBeUnit() is CharacterUnit)
    {
      vector3 = Utility.CrossDirection();
    }
    else
    {
      if (this.UseCrossFireDirIfIsCharacter)
        LogManager.LogError("目标不是玩家角色，设置使用 UseCrossFireDirIfIsCharacter 无效，取目标正前方");
      vector3 = this.Target.Value.transform.forward;
    }
    vector3.y = 0.0f;
    return vector3.normalized;
  }

  public override TaskStatus OnUpdate()
  {
    if (!this.m_Success)
      return TaskStatus.Failure;
    this.agent.Teleport(this.m_TeleportPos, true);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_Success = false;
    this.m_TeleportPos = Vector3.zero;
  }

  public enum TeleportTargetEnum
  {
    根据目标,
    根据Area获取,
  }
}
