// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem.GetEnableEmission
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityParticleSystem;

[TaskCategory("Unity/ParticleSystem")]
[TaskDescription("Stores if the Particle System is emitting particles.")]
public class GetEnableEmission : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Is the Particle System emitting particles?")]
  [RequiredField]
  public SharedBool storeResult;
  private ParticleSystem particleSystem;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.particleSystem = defaultGameObject.GetComponent<ParticleSystem>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.particleSystem == (Object) null)
    {
      Debug.LogWarning((object) "ParticleSystem is null");
      return TaskStatus.Failure;
    }
    SharedBool storeResult = this.storeResult;
    ParticleSystem.EmissionModule emission = this.particleSystem.emission;
    int num = (emission).enabled ? 1 : 0;
    storeResult.Value = num != 0;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.storeResult = (SharedBool) false;
  }
}
