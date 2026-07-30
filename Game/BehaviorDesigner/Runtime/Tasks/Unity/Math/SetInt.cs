// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.SetInt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Sets an int value")]
public class SetInt : Action
{
  [Tooltip("The int value to set")]
  public SharedInt intValue;
  [Tooltip("The variable to store the result")]
  public SharedInt storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.intValue.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.intValue = (SharedInt) 0;
    this.storeResult = (SharedInt) 0;
  }
}
