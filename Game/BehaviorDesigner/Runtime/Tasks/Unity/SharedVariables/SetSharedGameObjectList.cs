// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SetSharedGameObjectList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Sets the SharedGameObjectList variable to the specified object. Returns Success.")]
public class SetSharedGameObjectList : Action
{
  [Tooltip("The value to set the SharedGameObjectList to.")]
  public SharedGameObjectList targetValue;
  [RequiredField]
  [Tooltip("The SharedGameObjectList to set")]
  public SharedGameObjectList targetVariable;

  public override TaskStatus OnUpdate()
  {
    this.targetVariable.Value = this.targetValue.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetValue = (SharedGameObjectList) null;
    this.targetVariable = (SharedGameObjectList) null;
  }
}
