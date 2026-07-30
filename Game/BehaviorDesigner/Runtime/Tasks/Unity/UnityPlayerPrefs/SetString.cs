// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs.SetString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs;

[TaskCategory("Unity/PlayerPrefs")]
[TaskDescription("Sets the value with the specified key from the PlayerPrefs.")]
public class SetString : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The key to store")]
  public SharedString key;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The value to set")]
  public SharedString value;

  public override TaskStatus OnUpdate()
  {
    PlayerPrefs.SetString(this.key.Value, this.value.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.key = (SharedString) "";
    this.value = (SharedString) "";
  }
}
