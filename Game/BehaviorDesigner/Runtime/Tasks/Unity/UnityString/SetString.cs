// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.SetString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Sets the variable string to the value string.")]
public class SetString : Action
{
  [Tooltip("The target string")]
  [RequiredField]
  public SharedString variable;
  [Tooltip("The value string")]
  public SharedString value;

  public override TaskStatus OnUpdate()
  {
    this.variable.Value = this.value.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.variable = (SharedString) "";
    this.value = (SharedString) "";
  }
}
