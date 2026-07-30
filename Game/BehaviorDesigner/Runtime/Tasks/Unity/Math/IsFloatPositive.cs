// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.IsFloatPositive
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Is the float a positive value?")]
public class IsFloatPositive : Conditional
{
  [Tooltip("The float to check if positive")]
  public SharedFloat floatVariable;

  public override TaskStatus OnUpdate()
  {
    return (double) this.floatVariable.Value <= 0.0 ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.floatVariable = (SharedFloat) 0.0f;
}
