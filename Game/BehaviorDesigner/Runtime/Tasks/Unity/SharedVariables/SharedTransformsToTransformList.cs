// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SharedTransformsToTransformList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Sets the SharedTransformList values from the Transforms. Returns Success.")]
public class SharedTransformsToTransformList : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Transforms value")]
  public SharedTransform[] transforms;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The SharedTransformList to set")]
  public SharedTransformList storedTransformList;

  public override void OnAwake() => this.storedTransformList.Value = new List<Transform>();

  public override TaskStatus OnUpdate()
  {
    if (this.transforms == null || this.transforms.Length == 0)
      return TaskStatus.Failure;
    this.storedTransformList.Value.Clear();
    for (int index = 0; index < this.transforms.Length; ++index)
      this.storedTransformList.Value.Add(this.transforms[index].Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.transforms = (SharedTransform[]) null;
    this.storedTransformList = (SharedTransformList) null;
  }
}
