// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SetSharedObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Sets the SharedObject variable to the specified object. Returns Success.")]
public class SetSharedObject : Action
{
  [Tooltip("The value to set the SharedObject to")]
  public SharedObject targetValue;
  [RequiredField]
  [Tooltip("The SharedTransform to set")]
  public SharedObject targetVariable;

  public override TaskStatus OnUpdate()
  {
    this.targetVariable.Value = this.targetValue.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetValue = (SharedObject) null;
    this.targetVariable = (SharedObject) null;
  }
}
