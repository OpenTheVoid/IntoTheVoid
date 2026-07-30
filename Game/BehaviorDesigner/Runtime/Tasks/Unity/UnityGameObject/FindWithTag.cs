// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject.FindWithTag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

[TaskCategory("Unity/GameObject")]
[TaskDescription("Finds a GameObject by tag. Returns Success.")]
public class FindWithTag : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The tag of the GameObject to find")]
  public SharedString tag;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should a random GameObject be found?")]
  public SharedBool random;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object found by name")]
  [RequiredField]
  public SharedGameObject storeValue;

  public override TaskStatus OnUpdate()
  {
    if (this.random.Value)
    {
      GameObject[] gameObjectsWithTag = GameObject.FindGameObjectsWithTag(this.tag.Value);
      this.storeValue.Value = gameObjectsWithTag[Random.Range(0, gameObjectsWithTag.Length - 1)];
    }
    else
      this.storeValue.Value = GameObject.FindWithTag(this.tag.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.tag.Value = (string) null;
    this.storeValue.Value = (GameObject) null;
  }
}
