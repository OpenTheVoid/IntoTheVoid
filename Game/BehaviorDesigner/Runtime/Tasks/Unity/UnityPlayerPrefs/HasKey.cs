// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs.HasKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPlayerPrefs;

[TaskCategory("Unity/PlayerPrefs")]
[TaskDescription("Retruns success if the specified key exists.")]
public class HasKey : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The key to check")]
  public SharedString key;

  public override TaskStatus OnUpdate()
  {
    return !PlayerPrefs.HasKey(this.key.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.key = (SharedString) "";
}
