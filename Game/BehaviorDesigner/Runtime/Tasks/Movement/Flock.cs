// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Flock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Flock around the scene using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}FlockIcon.png")]
public class Flock : NavMeshGroupMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Agents less than this distance apart are neighbors")]
  public SharedFloat neighborDistance = (SharedFloat) 100f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How far the agent should look ahead when determine its pathfinding destination")]
  public SharedFloat lookAheadDistance = (SharedFloat) 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The greater the alignmentWeight is the more likely it is that the agents will be facing the same direction")]
  public SharedFloat alignmentWeight = (SharedFloat) 0.4f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The greater the cohesionWeight is the more likely it is that the agents will be moving towards a common position")]
  public SharedFloat cohesionWeight = (SharedFloat) 0.5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The greater the separationWeight is the more likely it is that the agents will be separated")]
  public SharedFloat separationWeight = (SharedFloat) 0.6f;

  public override TaskStatus OnUpdate()
  {
    for (int index = 0; index < this.agents.Length; ++index)
    {
      Vector3 alignment;
      Vector3 cohesion;
      Vector3 separation;
      this.DetermineFlockParameters(index, out alignment, out cohesion, out separation);
      Vector3 vector3_1 = alignment * this.alignmentWeight.Value + cohesion * this.cohesionWeight.Value + separation * this.separationWeight.Value;
      if (!this.SetDestination(index, this.transforms[index].position + vector3_1 * this.lookAheadDistance.Value))
      {
        Vector3 vector3_2 = vector3_1 * -1f;
        this.SetDestination(index, this.transforms[index].position + vector3_2 * this.lookAheadDistance.Value);
      }
    }
    return TaskStatus.Running;
  }

  private void DetermineFlockParameters(
    int index,
    out Vector3 alignment,
    out Vector3 cohesion,
    out Vector3 separation)
  {
    alignment = cohesion = separation = Vector3.zero;
    int num = 0;
    Vector3 position1 = this.transforms[index].position;
    for (int index1 = 0; index1 < this.agents.Length; ++index1)
    {
      if (index != index1)
      {
        Vector3 position2 = this.transforms[index1].position;
        if ((double) Vector3.Magnitude(position2 - position1) < (double) this.neighborDistance.Value)
        {
          alignment += this.Velocity(index1);
          cohesion += position2;
          separation += position2 - position1;
          ++num;
        }
      }
    }
    if (num == 0)
      return;
    alignment = (alignment / (float) num).normalized;
    cohesion = (cohesion / (float) num - position1).normalized;
    separation = (separation / (float) num * -1f).normalized;
  }

  public override void OnReset() => base.OnReset();
}
