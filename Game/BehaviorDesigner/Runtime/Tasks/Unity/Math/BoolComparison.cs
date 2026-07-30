// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.BoolComparison
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Performs a comparison between two bools.")]
public class BoolComparison : Conditional
{
  [Tooltip("The first bool")]
  public SharedBool bool1;
  [Tooltip("The second bool")]
  public SharedBool bool2;

  public override TaskStatus OnUpdate()
  {
    return this.bool1.Value != this.bool2.Value ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.bool1 = (SharedBool) false;
    this.bool2 = (SharedBool) false;
  }
}
