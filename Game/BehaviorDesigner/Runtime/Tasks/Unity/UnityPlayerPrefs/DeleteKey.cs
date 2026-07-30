// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs.DeleteKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs;

[TaskCategory("Unity/PlayerPrefs")]
[TaskDescription("Deletes the specified key from the PlayerPrefs.")]
public class DeleteKey : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The key to delete")]
  public SharedString key;

  public override TaskStatus OnUpdate()
  {
    PlayerPrefs.DeleteKey(this.key.Value);
    return TaskStatus.Success;
  }

  public override void OnReset() => this.key = (SharedString) "";
}
