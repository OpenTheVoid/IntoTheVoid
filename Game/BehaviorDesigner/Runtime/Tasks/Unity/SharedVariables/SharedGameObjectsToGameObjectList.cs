// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SharedGameObjectsToGameObjectList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Sets the SharedGameObjectList values from the GameObjects. Returns Success.")]
public class SharedGameObjectsToGameObjectList : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObjects value")]
  public SharedGameObject[] gameObjects;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The SharedTransformList to set")]
  public SharedGameObjectList storedGameObjectList;

  public override void OnAwake() => this.storedGameObjectList.Value = new List<GameObject>();

  public override TaskStatus OnUpdate()
  {
    if (this.gameObjects == null || this.gameObjects.Length == 0)
      return TaskStatus.Failure;
    this.storedGameObjectList.Value.Clear();
    for (int index = 0; index < this.gameObjects.Length; ++index)
      this.storedGameObjectList.Value.Add(this.gameObjects[index].Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.gameObjects = (SharedGameObject[]) null;
    this.storedGameObjectList = (SharedGameObjectList) null;
  }
}
