// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.IsNullOrEmpty
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Returns success if the string is null or empty")]
public class IsNullOrEmpty : Conditional
{
  [Tooltip("The target string")]
  public SharedString targetString;

  public override TaskStatus OnUpdate()
  {
    return !string.IsNullOrEmpty(this.targetString.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.targetString = (SharedString) "";
}
