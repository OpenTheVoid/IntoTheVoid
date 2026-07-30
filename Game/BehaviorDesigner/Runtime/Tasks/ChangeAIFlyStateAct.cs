// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ChangeAIFlyStateAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using System;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("切换飞行状态")]
[TaskCategory("RORCustom/AI")]
public class ChangeAIFlyStateAct : Action
{
  [Header("是否切换到飞行怪")]
  public bool changeToFly;
  [Header("到达目标点的时间(毫秒)")]
  public SharedFloat changeTime;
  [Header("是否进行射线检测")]
  public bool raycastCheck;
  [Header("射线检测的层级")]
  public LayerMask layerMask;
  [Header("切换网格类型")]
  public ChangeAIFlyStateAct.NavMeshType NavMesh;
  private BeAIObject beAiObject;
  private bool flyChangeEnd;
  private bool inFlyChange;

  public override void OnStart()
  {
    this.beAiObject = this.GetComponent<BeAIObject>();
    this.flyChangeEnd = false;
    this.inFlyChange = false;
  }

  public override TaskStatus OnUpdate()
  {
    if (!(bool) (UnityEngine.Object) this.beAiObject || this.beAiObject.beUnit.Invalid())
      return TaskStatus.Failure;
    if (this.flyChangeEnd)
      return TaskStatus.Success;
    if (this.inFlyChange)
      return TaskStatus.Running;
    this.inFlyChange = this.beAiObject.beUnit.ChangeFlyState(this.changeToFly, this.changeTime.Value / 1000f, this.raycastCheck, this.layerMask, (System.Action) (() =>
    {
      this.UpdateNavMesh();
      this.flyChangeEnd = true;
    }));
    return !this.inFlyChange ? TaskStatus.Failure : TaskStatus.Running;
  }

  private void UpdateNavMesh()
  {
    if ((UnityEngine.Object) this.beAiObject.Seeker == (UnityEngine.Object) null)
      return;
    bool flag = this.beAiObject.beUnit.HasFlag(AIFlag.CanFly);
    if (Singleton<MapManager>.instance.activeRoom == null || (flag ? Singleton<MapManager>.instance.activeRoom.skyNavGraph : Singleton<MapManager>.instance.activeRoom.floorNavGraph) == null)
      return;
    switch (this.NavMesh)
    {
      case ChangeAIFlyStateAct.NavMeshType.NoChange:
        break;
      case ChangeAIFlyStateAct.NavMeshType.None:
        this.beAiObject.Seeker.graphMask = 0;
        break;
      case ChangeAIFlyStateAct.NavMeshType.Floor:
        this.beAiObject.Seeker.graphMask = GraphMask.FromGraph(Singleton<MapManager>.instance.activeRoom.floorNavGraph);
        break;
      case ChangeAIFlyStateAct.NavMeshType.Fly:
        this.beAiObject.Seeker.graphMask = GraphMask.FromGraph(Singleton<MapManager>.instance.activeRoom.skyNavGraph);
        break;
      case ChangeAIFlyStateAct.NavMeshType.All:
        this.beAiObject.Seeker.graphMask = (GraphMask.FromGraph(Singleton<MapManager>.instance.activeRoom.skyNavGraph) | GraphMask.FromGraph(Singleton<MapManager>.instance.activeRoom.floorNavGraph));
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public override void OnEnd()
  {
    this.flyChangeEnd = false;
    this.inFlyChange = false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.beAiObject = (BeAIObject) null;
    this.flyChangeEnd = false;
    this.inFlyChange = false;
  }

  public enum NavMeshType
  {
    NoChange,
    None,
    Floor,
    Fly,
    All,
  }
}
