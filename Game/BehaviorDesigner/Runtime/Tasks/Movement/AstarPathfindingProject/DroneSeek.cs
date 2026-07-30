// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.DroneSeek
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Seek the target specified using the A* Pathfinding Project.")]
[TaskCategory("Movement/A* Pathfinding Project")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SeekIcon.png")]
public class DroneSeek : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the agent is moving towards")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("If target is null then use the target position")]
  public SharedVector3 targetPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻路范围")]
  public SharedFloat seekRange = (SharedFloat) 5f;
  private GameObject prevGameObject;
  private AlliedObject _mAlliedObject;

  public override void OnStart()
  {
    this._mAlliedObject = this.gameObject.GetComponent<AlliedObject>();
    BehaviorData.SetSpeed((BeUnit) this._mAlliedObject.beUnit, this.speedType, ref this.speed, this.index.Value);
    if ((double) this.seekRange.Value == 0.0)
      this.arriveDistance = (SharedFloat) this._mAlliedObject.beUnit.GetAttrValue(AttributeType.EnmSeek, AttributeStateType.Final, false);
    else
      this.arriveDistance = (SharedFloat) this.seekRange.Value;
    this.SetDestination(this.Target());
    GameObject defaultGameObject = this.GetDefaultGameObject(Singleton<CharacterManager>.GetInstance().Character?.beObject?.gameObject ?? (GameObject) null);
    if ((Object) defaultGameObject != (Object) this.prevGameObject)
      this.prevGameObject = defaultGameObject;
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.HasArrived())
    {
      this._mAlliedObject.beUnit.SetStateMachine("STATE_IDLE");
      return TaskStatus.Success;
    }
    this._mAlliedObject.beUnit.SetStateMachine("STATE_MOVE");
    this.SetDestination(this.Target());
    return TaskStatus.Running;
  }

  private Vector3 Target()
  {
    return (Object) this.target.Value != (Object) null ? this.target.Value.transform.position : this.targetPosition.Value;
  }

  public override void OnReset()
  {
    base.OnReset();
    this._mAlliedObject = (AlliedObject) null;
    this.prevGameObject = (GameObject) null;
  }
}
