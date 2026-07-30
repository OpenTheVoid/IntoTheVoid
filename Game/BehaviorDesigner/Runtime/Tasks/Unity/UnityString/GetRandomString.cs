// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.GetRandomString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Randomly selects a string from the array of strings.")]
public class GetRandomString : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The array of strings")]
  public SharedString[] source;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  [RequiredField]
  public SharedString storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.source[Random.Range(0, this.source.Length)].Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.source = (SharedString[]) null;
    this.storeResult = (SharedString) null;
  }
}
