// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.CompareTo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Compares the first string to the second string. Returns an int which indicates whether the first string precedes, matches, or follows the second string.")]
public class CompareTo : Action
{
  [Tooltip("The string to compare")]
  public SharedString firstString;
  [Tooltip("The string to compare to")]
  public SharedString secondString;
  [Tooltip("The stored result")]
  [RequiredField]
  public SharedInt storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.firstString.Value.CompareTo(this.secondString.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.firstString = (SharedString) "";
    this.secondString = (SharedString) "";
    this.storeResult = (SharedInt) 0;
  }
}
