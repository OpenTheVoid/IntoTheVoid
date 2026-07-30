// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject.GetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

[TaskCategory("Unity/GameObject")]
[TaskDescription("Returns the component of Type type if the game object has one attached, null if it doesn't. Returns Success.")]
public class GetComponent : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The type of component")]
  public SharedString type;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The component")]
  [RequiredField]
  public SharedObject storeValue;

  public override TaskStatus OnUpdate()
  {
    this.storeValue.Value = (Object) this.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(this.type.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.type.Value = "";
    this.storeValue.Value = (Object) null;
  }
}
