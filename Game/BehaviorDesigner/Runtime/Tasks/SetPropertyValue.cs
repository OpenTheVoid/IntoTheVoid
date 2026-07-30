// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.SetPropertyValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Sets the property to the value specified. Returns success if the property was set.")]
[TaskCategory("Reflection")]
[TaskIcon("{SkinColor}ReflectionIcon.png")]
public class SetPropertyValue : Action
{
  [Tooltip("The GameObject to set the property on")]
  public SharedGameObject targetGameObject;
  [Tooltip("The component to set the property on")]
  public SharedString componentName;
  [Tooltip("The name of the property")]
  public SharedString propertyName;
  [Tooltip("The value to set")]
  public SharedVariable propertyValue;

  public override TaskStatus OnUpdate()
  {
    if (this.propertyValue == null)
    {
      Debug.LogWarning((object) "Unable to get field - field value is null");
      return TaskStatus.Failure;
    }
    System.Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
    if (typeWithinAssembly == (System.Type) null)
    {
      Debug.LogWarning((object) "Unable to set property - type is null");
      return TaskStatus.Failure;
    }
    Component component = this.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) ("Unable to set the property with component " + this.componentName.Value));
      return TaskStatus.Failure;
    }
    component.GetType().GetProperty(this.propertyName.Value).SetValue((object) component, this.propertyValue.GetValue(), (object[]) null);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.componentName = (SharedString) null;
    this.propertyName = (SharedString) null;
    this.propertyValue = (SharedVariable) null;
  }
}
