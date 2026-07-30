// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.BuildString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Creates a string from multiple other strings.")]
public class BuildString : Action
{
  [Tooltip("The array of strings")]
  public SharedString[] source;
  [Tooltip("The stored result")]
  [RequiredField]
  public SharedString storeResult;

  public override TaskStatus OnUpdate()
  {
    for (int index = 0; index < this.source.Length; ++index)
      this.storeResult.Value += this.source[index]?.ToString();
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.source = (SharedString[]) null;
    this.storeResult = (SharedString) null;
  }
}
