// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityRenderer.IsVisible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRenderer;

[TaskCategory("Unity/Renderer")]
[TaskDescription("Returns Success if the Renderer is visible, otherwise Failure.")]
public class IsVisible : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  private Renderer renderer;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.renderer = defaultGameObject.GetComponent<Renderer>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.renderer == (Object) null)
    {
      Debug.LogWarning((object) "Renderer is null");
      return TaskStatus.Failure;
    }
    return !this.renderer.isVisible ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.targetGameObject = (SharedGameObject) null;
}
