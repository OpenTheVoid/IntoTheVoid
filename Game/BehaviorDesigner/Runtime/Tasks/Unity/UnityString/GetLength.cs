// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.GetLength
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Stores the length of the string")]
public class GetLength : Action
{
  [Tooltip("The target string")]
  public SharedString targetString;
  [Tooltip("The stored result")]
  [RequiredField]
  public SharedInt storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.targetString.Value.Length;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetString = (SharedString) "";
    this.storeResult = (SharedInt) 0;
  }
}
