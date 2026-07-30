// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.CanHearObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Check to see if the any objects are within hearing range of the current agent.")]
[TaskCategory("Judge")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}CanHearObjectIcon.png")]
public class CanHearObject : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the 2D version be used?")]
  public bool usePhysics2D;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object that we are searching for")]
  public SharedGameObject targetObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The objects that we are searching for")]
  public SharedGameObjectList targetObjects;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The tag of the object that we are searching for")]
  public SharedString targetTag;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The LayerMask of the objects that we are searching for")]
  public LayerMask objectLayerMask;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("If using the object layer mask, specifies the maximum number of colliders that the physics cast can collide with")]
  public int maxCollisionCount = 200;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How far away the unit can hear")]
  public SharedFloat hearingRadius = (SharedFloat) 50f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The further away a sound source is the less likely the agent will be able to hear it. Set a threshold for the the minimum audibility level that the agent can hear")]
  public SharedFloat audibilityThreshold = (SharedFloat) 0.05f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The hearing offset relative to the pivot position")]
  public SharedVector3 offset;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The returned object that is heard")]
  public SharedGameObject returnedObject;
  private Collider[] overlapColliders;
  private Collider2D[] overlap2DColliders;

  public override TaskStatus OnUpdate()
  {
    if (this.targetObjects.Value != null && this.targetObjects.Value.Count > 0)
    {
      GameObject gameObject1 = (GameObject) null;
      for (int index = 0; index < this.targetObjects.Value.Count; ++index)
      {
        float audibility = 0.0f;
        GameObject gameObject2;
        if ((double) Vector3.Distance(this.targetObjects.Value[index].transform.position, this.transform.position) < (double) this.hearingRadius.Value && (Object) (gameObject2 = MovementUtility.WithinHearingRange(this.transform, this.offset.Value, this.audibilityThreshold.Value, this.targetObjects.Value[index], ref audibility)) != (Object) null)
          gameObject1 = gameObject2;
      }
      this.returnedObject.Value = gameObject1;
    }
    else if ((Object) this.targetObject.Value == (Object) null)
    {
      if (this.usePhysics2D)
      {
        if (this.overlap2DColliders == null)
          this.overlap2DColliders = new Collider2D[this.maxCollisionCount];
        this.returnedObject.Value = MovementUtility.WithinHearingRange2D(this.transform, this.offset.Value, this.audibilityThreshold.Value, this.hearingRadius.Value, this.overlap2DColliders, this.objectLayerMask);
      }
      else
      {
        if (this.overlapColliders == null)
          this.overlapColliders = new Collider[this.maxCollisionCount];
        this.returnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.offset.Value, this.audibilityThreshold.Value, this.hearingRadius.Value, this.overlapColliders, this.objectLayerMask);
      }
    }
    else if (!string.IsNullOrEmpty(this.targetTag.Value))
    {
      GameObject gameObject3 = (GameObject) null;
      GameObject[] gameObjectsWithTag = GameObject.FindGameObjectsWithTag(this.targetTag.Value);
      for (int index = 0; index < gameObjectsWithTag.Length; ++index)
      {
        float audibility = 0.0f;
        GameObject gameObject4;
        if ((double) Vector3.Distance(this.targetObjects.Value[index].transform.position, this.transform.position) < (double) this.hearingRadius.Value && (Object) (gameObject4 = MovementUtility.WithinHearingRange(this.transform, this.offset.Value, this.audibilityThreshold.Value, this.targetObjects.Value[index], ref audibility)) != (Object) null)
          gameObject3 = gameObject4;
      }
      this.returnedObject.Value = gameObject3;
    }
    else if ((double) Vector3.Distance(this.targetObject.Value.transform.position, this.transform.position) < (double) this.hearingRadius.Value)
      this.returnedObject.Value = MovementUtility.WithinHearingRange(this.transform, this.offset.Value, this.audibilityThreshold.Value, this.targetObject.Value);
    return (Object) this.returnedObject.Value != (Object) null ? TaskStatus.Success : TaskStatus.Failure;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.overlapColliders = (Collider[]) null;
    this.overlap2DColliders = (Collider2D[]) null;
  }

  public override void OnDrawGizmos()
  {
  }

  public override void OnBehaviorComplete() => MovementUtility.ClearCache();
}
