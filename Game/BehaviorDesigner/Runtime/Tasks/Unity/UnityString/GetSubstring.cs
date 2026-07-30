// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.GetSubstring
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Stores a substring of the target string")]
public class GetSubstring : Action
{
  [Tooltip("The target string")]
  public SharedString targetString;
  [Tooltip("The start substring index")]
  public SharedInt startIndex = (SharedInt) 0;
  [Tooltip("The length of the substring. Don't use if -1")]
  public SharedInt length = -1;
  [Tooltip("The stored result")]
  [RequiredField]
  public SharedString storeResult;

  public override TaskStatus OnUpdate()
  {
    if (this.length.Value != -1)
      this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value, this.length.Value);
    else
      this.storeResult.Value = this.targetString.Value.Substring(this.startIndex.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetString = (SharedString) "";
    this.startIndex = (SharedInt) 0;
    this.length = -1;
    this.storeResult = (SharedString) "";
  }
}
