// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.IsIntPositive
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Is the int a positive value?")]
public class IsIntPositive : Conditional
{
  [Tooltip("The int to check if positive")]
  public SharedInt intVariable;

  public override TaskStatus OnUpdate()
  {
    return this.intVariable.Value <= 0 ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset() => this.intVariable = (SharedInt) 0;
}
