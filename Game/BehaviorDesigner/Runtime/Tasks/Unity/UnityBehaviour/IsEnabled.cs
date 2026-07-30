// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityBehaviour.IsEnabled
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBehaviour;

[TaskCategory("Unity/Behaviour")]
[TaskDescription("Returns Success if the object is enabled, otherwise Failure.")]
public class IsEnabled : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Object to use")]
  public SharedObject specifiedObject;

  public override TaskStatus OnUpdate()
  {
    if (this.specifiedObject == null && !(this.specifiedObject.Value is Behaviour))
    {
      Debug.LogWarning((object) "SpecifiedObject is null or not a subclass of UnityEngine.Behaviour");
      return TaskStatus.Failure;
    }
    return !(this.specifiedObject.Value as Behaviour).enabled ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    if (this.specifiedObject == null)
      return;
    this.specifiedObject.Value = (Object) null;
  }
}
