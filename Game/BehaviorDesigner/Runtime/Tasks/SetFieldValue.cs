// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.SetFieldValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Sets the field to the value specified. Returns success if the field was set.")]
[TaskCategory("Reflection")]
[TaskIcon("{SkinColor}ReflectionIcon.png")]
public class SetFieldValue : Action
{
  [Tooltip("The GameObject to set the field on")]
  public SharedGameObject targetGameObject;
  [Tooltip("The component to set the field on")]
  public SharedString componentName;
  [Tooltip("The name of the field")]
  public SharedString fieldName;
  [Tooltip("The value to set")]
  public SharedVariable fieldValue;

  public override TaskStatus OnUpdate()
  {
    if (this.fieldValue == null)
    {
      Debug.LogWarning((object) "Unable to get field - field value is null");
      return TaskStatus.Failure;
    }
    System.Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
    if (typeWithinAssembly == (System.Type) null)
    {
      Debug.LogWarning((object) "Unable to set field - type is null");
      return TaskStatus.Failure;
    }
    Component component = this.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) ("Unable to set the field with component " + this.componentName.Value));
      return TaskStatus.Failure;
    }
    component.GetType().GetField(this.fieldName.Value).SetValue((object) component, this.fieldValue.GetValue());
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.componentName = (SharedString) null;
    this.fieldName = (SharedString) null;
    this.fieldValue = (SharedVariable) null;
  }
}
