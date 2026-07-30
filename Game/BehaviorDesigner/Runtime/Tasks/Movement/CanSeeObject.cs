// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.CanSeeObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Check to see if the any objects are within sight of the agent.")]
[TaskCategory("Judge")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}CanSeeObjectIcon.png")]
public class CanSeeObject : Conditional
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
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The LayerMask of the objects to ignore when performing the line of sight check")]
  public LayerMask ignoreLayerMask;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The field of view angle of the agent (in degrees)")]
  public SharedFloat fieldOfViewAngle = (SharedFloat) 90f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance that the agent can see")]
  public SharedFloat viewDistance = (SharedFloat) 1000f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("�������Ŀ���ȡ")]
  public PointType agentBone;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The raycast offset relative to the pivot position")]
  public SharedVector3 offset;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target raycast offset relative to the pivot position")]
  public SharedVector3 targetOffset;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The offset to apply to 2D angles")]
  public SharedFloat angleOffset2D;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the target bone be used?")]
  public SharedBool useTargetBone;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target's bone if the target is a humanoid")]
  public HumanBodyBones targetBone;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should a debug look ray be drawn to the scene view?")]
  public SharedBool drawDebugRay;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the agent's layer be disabled before the Can See Object check is executed?")]
  public SharedBool disableAgentColliderLayer;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object that is within sight")]
  public SharedGameObject returnedObject;
  private GameObject[] agentColliderGameObjects;
  private int[] originalColliderLayer;
  private Collider[] overlapColliders;
  private Collider2D[] overlap2DColliders;
  private int ignoreRaycastLayer = LayerMask.NameToLayer("Ignore Raycast");
  private BeObject m_BeObj;

  public override void OnAwake() => this.m_BeObj = this.gameObject.GetComponent<BeObject>();

  public override TaskStatus OnUpdate()
  {
    if (this.disableAgentColliderLayer.Value)
    {
      if (this.agentColliderGameObjects == null)
      {
        if (this.usePhysics2D)
        {
          Collider2D[] componentsInChildren = this.gameObject.GetComponentsInChildren<Collider2D>();
          this.agentColliderGameObjects = new GameObject[componentsInChildren.Length];
          for (int index = 0; index < this.agentColliderGameObjects.Length; ++index)
            this.agentColliderGameObjects[index] = componentsInChildren[index].gameObject;
        }
        else
        {
          Collider[] componentsInChildren = this.gameObject.GetComponentsInChildren<Collider>();
          this.agentColliderGameObjects = new GameObject[componentsInChildren.Length];
          for (int index = 0; index < this.agentColliderGameObjects.Length; ++index)
            this.agentColliderGameObjects[index] = componentsInChildren[index].gameObject;
        }
        this.originalColliderLayer = new int[this.agentColliderGameObjects.Length];
      }
      for (int index = 0; index < this.agentColliderGameObjects.Length; ++index)
      {
        this.originalColliderLayer[index] = this.agentColliderGameObjects[index].layer;
        this.agentColliderGameObjects[index].layer = this.ignoreRaycastLayer;
      }
    }
    if (this.agentBone != PointType.Null)
    {
      Transform transform = this.m_BeObj.GetPointGameObject(this.agentBone)?.transform;
      if ((Object) transform != (Object) null)
        this.offset.Value = transform.position - this.transform.position;
    }
    if (this.usePhysics2D)
    {
      if (this.targetObjects.Value != null && this.targetObjects.Value.Count > 0)
      {
        GameObject gameObject1 = (GameObject) null;
        float num = float.PositiveInfinity;
        for (int index = 0; index < this.targetObjects.Value.Count; ++index)
        {
          float angle;
          GameObject gameObject2;
          if ((Object) (gameObject2 = MovementUtility.WithinSight(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, this.targetObjects.Value[index], this.targetOffset.Value, true, this.angleOffset2D.Value, out angle, (int) this.ignoreLayerMask, this.useTargetBone.Value, this.targetBone, this.drawDebugRay.Value)) != (Object) null && (double) angle < (double) num)
          {
            num = angle;
            gameObject1 = gameObject2;
          }
        }
        this.returnedObject.Value = gameObject1;
      }
      else if ((Object) this.targetObject.Value != (Object) null)
        this.returnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, this.targetObject.Value, this.targetOffset.Value, this.angleOffset2D.Value, this.ignoreLayerMask, this.useTargetBone.Value, this.targetBone, this.drawDebugRay.Value);
      else if (!string.IsNullOrEmpty(this.targetTag.Value))
      {
        GameObject gameObject3 = (GameObject) null;
        float num = float.PositiveInfinity;
        foreach (GameObject targetObject in GameObject.FindGameObjectsWithTag(this.targetTag.Value))
        {
          float angle;
          GameObject gameObject4;
          if ((Object) (gameObject4 = MovementUtility.WithinSight(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, targetObject, this.targetOffset.Value, true, this.angleOffset2D.Value, out angle, (int) this.ignoreLayerMask, this.useTargetBone.Value, this.targetBone, this.drawDebugRay.Value)) != (Object) null && (double) angle < (double) num)
          {
            num = angle;
            gameObject3 = gameObject4;
          }
        }
        this.returnedObject.Value = gameObject3;
      }
      else
      {
        if (this.overlap2DColliders == null)
          this.overlap2DColliders = new Collider2D[this.maxCollisionCount];
        this.returnedObject.Value = MovementUtility.WithinSight2D(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, this.overlap2DColliders, this.objectLayerMask, this.targetOffset.Value, this.angleOffset2D.Value, this.ignoreLayerMask, this.drawDebugRay.Value);
      }
    }
    else if (this.targetObjects.Value != null && this.targetObjects.Value.Count > 0)
    {
      GameObject gameObject5 = (GameObject) null;
      float num = float.PositiveInfinity;
      for (int index = 0; index < this.targetObjects.Value.Count; ++index)
      {
        float angle;
        GameObject gameObject6;
        if ((Object) (gameObject6 = MovementUtility.WithinSight(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, this.targetObjects.Value[index], this.targetOffset.Value, false, this.angleOffset2D.Value, out angle, (int) this.ignoreLayerMask, this.useTargetBone.Value, this.targetBone, this.drawDebugRay.Value)) != (Object) null && (double) angle < (double) num)
        {
          num = angle;
          gameObject5 = gameObject6;
        }
      }
      this.returnedObject.Value = gameObject5;
    }
    else if ((Object) this.targetObject.Value != (Object) null)
      this.returnedObject.Value = MovementUtility.WithinSight(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, this.targetObject.Value, this.targetOffset.Value, this.ignoreLayerMask, this.useTargetBone.Value, this.targetBone, this.drawDebugRay.Value);
    else if (!string.IsNullOrEmpty(this.targetTag.Value))
    {
      GameObject gameObject7 = (GameObject) null;
      float num = float.PositiveInfinity;
      foreach (GameObject targetObject in GameObject.FindGameObjectsWithTag(this.targetTag.Value))
      {
        float angle;
        GameObject gameObject8;
        if ((Object) (gameObject8 = MovementUtility.WithinSight(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, targetObject, this.targetOffset.Value, false, this.angleOffset2D.Value, out angle, (int) this.ignoreLayerMask, this.useTargetBone.Value, this.targetBone, this.drawDebugRay.Value)) != (Object) null && (double) angle < (double) num)
        {
          num = angle;
          gameObject7 = gameObject8;
        }
      }
      this.returnedObject.Value = gameObject7;
    }
    else
    {
      if (this.overlapColliders == null)
        this.overlapColliders = new Collider[this.maxCollisionCount];
      this.returnedObject.Value = MovementUtility.WithinSight(this.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.viewDistance.Value, this.overlapColliders, this.objectLayerMask, this.targetOffset.Value, this.ignoreLayerMask, this.useTargetBone.Value, this.targetBone, this.drawDebugRay.Value);
    }
    if (this.disableAgentColliderLayer.Value)
    {
      for (int index = 0; index < this.agentColliderGameObjects.Length; ++index)
        this.agentColliderGameObjects[index].layer = this.originalColliderLayer[index];
    }
    return (Object) this.returnedObject.Value != (Object) null ? TaskStatus.Success : TaskStatus.Failure;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.agentColliderGameObjects = (GameObject[]) null;
    this.originalColliderLayer = (int[]) null;
    this.overlapColliders = (Collider[]) null;
    this.overlap2DColliders = (Collider2D[]) null;
  }

  public override void OnDrawGizmos()
  {
    MovementUtility.DrawLineOfSight(this.Owner.transform, this.offset.Value, this.fieldOfViewAngle.Value, this.angleOffset2D.Value, this.viewDistance.Value, this.usePhysics2D);
  }

  public override void OnBehaviorComplete() => MovementUtility.ClearCache();
}
