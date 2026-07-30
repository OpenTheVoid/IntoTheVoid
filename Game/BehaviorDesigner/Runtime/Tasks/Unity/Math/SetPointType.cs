// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.SetPointType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("RORCustom/PointType")]
[TaskDescription("Sets PointType Value")]
public class SetPointType : Action
{
  [Tooltip("The pointtype value to set")]
  public SharedPointType pointType;
  [Tooltip("The variable to store the result")]
  public SharedPointType storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.pointType.Value;
    return TaskStatus.Success;
  }

  public override void OnReset() => base.OnReset();
}
