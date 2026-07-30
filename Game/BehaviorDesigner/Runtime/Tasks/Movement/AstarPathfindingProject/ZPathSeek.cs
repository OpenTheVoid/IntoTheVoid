// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.ZPathSeek
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("A*寻路组件")]
[TaskCategory("A* Z Path Movement")]
public class ZPathSeek : Seek
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("每相隔10米的取点数量,距离越远取点越多")]
  public int seqmentCount;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("横向距离范围")]
  public Vector2 zWidthRange = new Vector2(5f, 10f);
  [BehaviorDesigner.Runtime.Tasks.Tooltip("重计算差值量")]
  public float recalculateDis = 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("不在进行Z点计算的距离阈值")]
  public float notCalculateDis = 6f;
  private List<Vector3> zPoints;
  private Vector3 lastPos;
  private int posIndex;

  public override void OnStart()
  {
    this.ResetDatat();
    this.CalculatePos();
  }

  public override void OnReset()
  {
    base.OnReset();
    this.zPoints = (List<Vector3>) null;
    this.lastPos = Vector3.zero;
    this.posIndex = 0;
  }

  public override TaskStatus OnUpdate()
  {
    this.agent.maxSpeed = this.speed.Value;
    this.m_MoveTargetPosition = this.posIndex >= this.zPoints.Count ? this.target.Value.transform.position : this.zPoints[this.posIndex];
    this.SetDestination(this.m_MoveTargetPosition);
    if (this.ArrivedTargetPoint())
      return TaskStatus.Success;
    if (this.HasArrived())
    {
      if (this.posIndex >= this.zPoints.Count - 1)
        return TaskStatus.Success;
      if (this.IsRecalculate())
      {
        this.posIndex = 0;
        this.CalculatePos();
      }
      else
        ++this.posIndex;
    }
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    Vector3 vector3 = this.m_BeUnit.beObject.transform.InverseTransformDirection(this.agent.velocity.normalized);
    AnimatorMonitor component = this.m_BeUnit.beObject.GetComponent<AnimatorMonitor>();
    component.SetHorizontalMovementParameter(vector3.x);
    component.SetForwardMovementParameter(vector3.z);
    return TaskStatus.Running;
  }

  private void ResetDatat()
  {
    this.zPoints = this.zPoints ?? new List<Vector3>();
    this.zPoints.Clear();
    this.posIndex = 0;
    this.lastPos = Vector3.zero;
    base.OnStart();
  }

  private bool ArrivedTargetPoint()
  {
    return (double) (this.transform.position - this.target.Value.transform.position).magnitude < (double) this.arriveDistance.Value;
  }

  private bool IsRecalculate()
  {
    return (double) Vector3.Distance(this.target.Value.transform.position, this.lastPos) >= (double) this.recalculateDis;
  }

  private void CalculatePos()
  {
    this.zPoints.Clear();
    Vector3 position1 = this.target.Value.transform.position;
    Vector3 position2 = this.m_BeUnit.beObject.transform.position;
    this.lastPos = position1;
    Vector3 vector3 = position1 - position2;
    float num1 = Vector3.Distance(position1, position2);
    if ((double) num1 <= (double) this.notCalculateDis)
    {
      this.zPoints.Add(position1);
    }
    else
    {
      int num2 = (int) Mathf.Floor((float) this.seqmentCount / 10f * num1);
      float num3 = num1 / (float) num2;
      for (int index = 1; index <= num2 - 1; ++index)
      {
        float x = (float) index * num3;
        double y = (double) Random.Range(this.zWidthRange.x, this.zWidthRange.y);
        float num4 = Mathf.Atan2((float) y, x) * 57.29578f;
        float num5 = Mathf.Sqrt((float) (y * y + (double) x * (double) x));
        this.zPoints.Add(((Quaternion.AngleAxis(index % 2 == 0 ? num4 : -num4, Vector3.up) * vector3).normalized * num5 + position2).AstarPosFixed(this.m_BeUnit.HasFlag(AIFlag.CanFly)));
      }
      this.zPoints.Add(position1);
    }
  }
}
