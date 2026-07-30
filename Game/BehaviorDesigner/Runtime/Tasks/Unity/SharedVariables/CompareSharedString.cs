// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.CompareSharedString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
public class CompareSharedString : Conditional
{
  [Tooltip("The first variable to compare")]
  public SharedString variable;
  [Tooltip("The variable to compare to")]
  public SharedString compareTo;

  public override TaskStatus OnUpdate()
  {
    return !this.variable.Value.Equals(this.compareTo.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.variable = (SharedString) "";
    this.compareTo = (SharedString) "";
  }
}
