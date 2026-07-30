// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.Replace
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Replaces a string with the new string")]
public class Replace : Action
{
  [Tooltip("The target string")]
  public SharedString targetString;
  [Tooltip("The old replace")]
  public SharedString oldString;
  [Tooltip("The new string")]
  public SharedString newString;
  [Tooltip("The stored result")]
  [RequiredField]
  public SharedString storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.targetString.Value.Replace(this.oldString.Value, this.newString.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetString = (SharedString) "";
    this.oldString = (SharedString) "";
    this.newString = (SharedString) "";
    this.storeResult = (SharedString) "";
  }
}
