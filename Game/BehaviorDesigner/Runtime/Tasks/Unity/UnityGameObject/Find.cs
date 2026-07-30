// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject.Find
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

[TaskCategory("Unity/GameObject")]
[TaskDescription("Finds a GameObject by name. Returns Success.")]
public class Find : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject name to find")]
  public SharedString gameObjectName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object found by name")]
  [RequiredField]
  public SharedGameObject storeValue;

  public override TaskStatus OnUpdate()
  {
    this.storeValue.Value = GameObject.Find(this.gameObjectName.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.gameObjectName = (SharedString) null;
    this.storeValue = (SharedGameObject) null;
  }
}
