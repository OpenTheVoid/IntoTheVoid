// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody.AddExplosionForce
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody;

[TaskCategory("Unity/Rigidbody")]
[TaskDescription("Applies a force to the rigidbody that simulates explosion effects. Returns Success.")]
public class AddExplosionForce : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The force of the explosion")]
  public SharedFloat explosionForce;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The position of the explosion")]
  public SharedVector3 explosionPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The radius of the explosion")]
  public SharedFloat explosionRadius;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Applies the force as if it was applied from beneath the object")]
  public float upwardsModifier;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The type of force")]
  public ForceMode forceMode;
  private Rigidbody rigidbody;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.rigidbody == (Object) null)
    {
      Debug.LogWarning((object) "Rigidbody is null");
      return TaskStatus.Failure;
    }
    this.rigidbody.AddExplosionForce(this.explosionForce.Value, this.explosionPosition.Value, this.explosionRadius.Value, this.upwardsModifier, this.forceMode);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.explosionForce = (SharedFloat) 0.0f;
    this.explosionPosition = (SharedVector3) Vector3.zero;
    this.explosionRadius = (SharedFloat) 0.0f;
    this.upwardsModifier = 0.0f;
    this.forceMode = ForceMode.Force;
  }
}
