// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent.SetDestination
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityNavMeshAgent;

[TaskCategory("Unity/NavMeshAgent")]
[TaskDescription("Sets the destination of the agent in world-space units. Returns Success if the destination is valid.")]
public class SetDestination : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The NavMeshAgent destination")]
  public SharedVector3 destination;
  private NavMeshAgent navMeshAgent;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.navMeshAgent = defaultGameObject.GetComponent<NavMeshAgent>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.navMeshAgent == (Object) null)
    {
      Debug.LogWarning((object) "NavMeshAgent is null");
      return TaskStatus.Failure;
    }
    return !this.navMeshAgent.SetDestination(this.destination.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.destination = (SharedVector3) Vector3.zero;
  }
}
