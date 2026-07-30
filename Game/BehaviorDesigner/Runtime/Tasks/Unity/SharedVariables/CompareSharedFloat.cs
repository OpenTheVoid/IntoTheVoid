// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.CompareSharedFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
public class CompareSharedFloat : Conditional
{
  [Tooltip("The first variable to compare")]
  public SharedFloat variable;
  [Tooltip("The variable to compare to")]
  public SharedFloat compareTo;

  public override TaskStatus OnUpdate()
  {
    return !this.variable.Value.Equals(this.compareTo.Value) ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.variable = (SharedFloat) 0.0f;
    this.compareTo = (SharedFloat) 0.0f;
  }
}
