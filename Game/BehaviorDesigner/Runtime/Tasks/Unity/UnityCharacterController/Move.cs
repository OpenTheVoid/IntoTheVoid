// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController.Move
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController;

[TaskCategory("Unity/CharacterController")]
[TaskDescription("A more complex move function taking absolute movement deltas. Returns Success.")]
public class Move : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount to move")]
  public SharedVector3 motion;
  private CharacterController characterController;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.characterController = defaultGameObject.GetComponent<CharacterController>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.characterController == (Object) null)
    {
      Debug.LogWarning((object) "CharacterController is null");
      return TaskStatus.Failure;
    }
    int num = (int) this.characterController.Move(this.motion.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.motion = (SharedVector3) Vector3.zero;
  }
}
