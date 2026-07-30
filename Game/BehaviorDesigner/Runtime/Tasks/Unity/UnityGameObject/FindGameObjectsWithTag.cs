// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject.FindGameObjectsWithTag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

[TaskCategory("Unity/GameObject")]
[TaskDescription("Finds a GameObject by tag. Returns Success.")]
public class FindGameObjectsWithTag : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The tag of the GameObject to find")]
  public SharedString tag;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The objects found by name")]
  [RequiredField]
  public SharedGameObjectList storeValue;

  public override TaskStatus OnUpdate()
  {
    foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(this.tag.Value))
      this.storeValue.Value.Add(gameObject);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.tag.Value = (string) null;
    this.storeValue.Value = (List<GameObject>) null;
  }
}
