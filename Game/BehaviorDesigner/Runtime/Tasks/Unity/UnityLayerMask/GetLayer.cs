// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityLayerMask.GetLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityLayerMask;

[TaskCategory("Unity/LayerMask")]
[TaskDescription("Gets the layer of a GameObject.")]
public class GetLayer : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject to set the layer of")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The name of the layer to get")]
  [RequiredField]
  public SharedString storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = LayerMask.LayerToName(this.GetDefaultGameObject(this.targetGameObject.Value).layer);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.storeResult = (SharedString) "";
  }
}
