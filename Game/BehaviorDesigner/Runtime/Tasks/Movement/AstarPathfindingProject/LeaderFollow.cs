// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.LeaderFollow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Follow the leader with the A* Pathfinding Project.")]
[TaskCategory("A* Movement/Not Implement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}LeaderFollowIcon.png")]
public class LeaderFollow : IAstarAIGroupMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Agents less than this distance apart are neighbors")]
  public SharedFloat neighborDistance = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How far behind the leader the agents should follow the leader")]
  public SharedFloat leaderBehindDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance that the agents should be separated")]
  public SharedFloat separationDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent is getting too close to the front of the leader if they are within the aheadDistance")]
  public SharedFloat aheadDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The leader to follow")]
  public SharedGameObject leader;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻队查找半径(最大)")]
  public SharedFloat maxRadius = (SharedFloat) 50f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最短重新寻队间隔时间")]
  public SharedFloat minPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("最长重新寻队间隔时间(设置0为无限制)")]
  public SharedFloat maxPauseDuration = (SharedFloat) 0.0f;
  private Transform leaderTransform;
  private Vector3 prevLeaderPosition;
  private EnemyObject m_EnemyObj;
  private EnemyUnit m_EnemyUnit;
  private List<EnemyObject> m_EnemyList;
  private float m_SearchedTime;
  private float m_SearchPauseTime;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_EnemyObj = this.gameObject.GetComponent<EnemyObject>();
  }

  public override void OnStart()
  {
    this.leaderTransform = this.leader.Value.transform;
    this.prevLeaderPosition = this.leader.Value.transform.position;
    this.m_EnemyList = Singleton<EnemyManager>.GetInstance().EnemyCompanySeek(this.m_EnemyObj, this.maxRadius.Value);
    this.m_SearchedTime = -this.m_SearchPauseTime;
    base.OnStart();
  }

  private void ResearchTeam()
  {
    for (int index = 0; index < this.m_EnemyList.Count; ++index)
    {
      this.m_EnemyList[index].AI.StopMove();
      this.m_EnemyList[index].beUnit.RemoveState(StateFlag.BlockSeek);
      this.m_EnemyList[index].beUnit.SetStateMachine("STATE_IDLE");
    }
    this.m_EnemyList = Singleton<EnemyManager>.GetInstance().EnemyCompanySeek(this.m_EnemyObj, this.maxRadius.Value);
  }

  public override TaskStatus OnUpdate()
  {
    if (!this.m_EnemyUnit.HasFlag(AIFlag.Alpha))
      return TaskStatus.Success;
    if ((double) this.maxPauseDuration.Value > 0.0)
    {
      if ((double) this.m_SearchedTime == -1.0)
      {
        this.m_SearchedTime = Time.time;
        this.m_SearchPauseTime = Random.Range(this.minPauseDuration.Value, this.maxPauseDuration.Value);
      }
      if ((double) this.m_SearchedTime + (double) this.m_SearchPauseTime <= (double) Time.time)
      {
        this.ResearchTeam();
        this.m_SearchedTime = -1f;
      }
    }
    else
      this.ResearchTeam();
    if (this.m_EnemyList.Count == 0)
      return TaskStatus.Success;
    Vector3 vector3 = this.LeaderBehindPosition();
    for (int index = 0; index < this.agents.Length; ++index)
    {
      if (this.LeaderLookingAtAgent(index) && (double) Vector3.SqrMagnitude(this.leaderTransform.position - this.transforms[index].position) < (double) this.aheadDistance.Value)
        this.SetDestination(index, this.transform.position + (this.transform.position - this.leaderTransform.position).normalized * this.aheadDistance.Value);
      else
        this.SetDestination(index, vector3 + this.DetermineSeparation(index));
    }
    for (int index = 0; index < this.m_EnemyList.Count; ++index)
    {
      this.m_EnemyList[index].AI.canMove = true;
      this.m_EnemyList[index].beUnit.AddState(StateFlag.BlockSeek);
      this.m_EnemyList[index].beUnit.SetStateMachine("STATE_MOVE");
    }
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    for (int index = 0; index < this.m_EnemyList.Count; ++index)
    {
      this.m_EnemyList[index].AI.StopMove();
      this.m_EnemyList[index].beUnit.RemoveState(StateFlag.BlockSeek);
      this.m_EnemyList[index].beUnit.SetStateMachine("STATE_IDLE");
    }
  }

  private Vector3 LeaderBehindPosition()
  {
    return this.leaderTransform.position + (-(this.prevLeaderPosition - this.leader.Value.transform.position)).normalized * this.leaderBehindDistance.Value;
  }

  private Vector3 DetermineSeparation(int agentIndex)
  {
    Vector3 zero = Vector3.zero;
    int num = 0;
    Transform transform = this.transforms[agentIndex];
    for (int index = 0; index < this.agents.Length; ++index)
    {
      if (agentIndex != index && (double) Vector3.SqrMagnitude(this.transforms[index].position - transform.position) < (double) this.neighborDistance.Value)
      {
        zero += this.transforms[index].position - transform.position;
        ++num;
      }
    }
    return num == 0 ? Vector3.zero : (zero / (float) num * -1f).normalized * this.separationDistance.Value;
  }

  public bool LeaderLookingAtAgent(int agentIndex)
  {
    return (double) Vector3.Dot(this.leaderTransform.forward, this.transforms[agentIndex].forward) < -0.5;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.leaderTransform = (Transform) null;
    this.prevLeaderPosition = Vector3.zero;
    this.m_EnemyList = (List<EnemyObject>) null;
    this.m_SearchedTime = 0.0f;
    this.m_SearchPauseTime = 0.0f;
  }
}
