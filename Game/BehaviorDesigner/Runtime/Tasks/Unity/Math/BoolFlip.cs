// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.BoolFlip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Flips the value of the bool.")]
public class BoolFlip : Action
{
  [Tooltip("The bool to flip the value of")]
  public SharedBool boolVariable;

  public override TaskStatus OnUpdate()
  {
    this.boolVariable.Value = !this.boolVariable.Value;
    return TaskStatus.Success;
  }

  public override void OnReset() => this.boolVariable.Value = false;
}
