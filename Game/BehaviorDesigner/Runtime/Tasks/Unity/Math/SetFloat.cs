// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.SetFloat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Sets a float value")]
public class SetFloat : Action
{
  [Tooltip("The float value to set")]
  public SharedFloat floatValue;
  [Tooltip("The variable to store the result")]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.floatValue.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.floatValue = (SharedFloat) 0.0f;
    this.storeResult = (SharedFloat) 0.0f;
  }
}
