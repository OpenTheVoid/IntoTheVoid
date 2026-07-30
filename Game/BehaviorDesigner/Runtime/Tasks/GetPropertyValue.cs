// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GetPropertyValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Gets the value from the property specified. Returns success if the property was retrieved.")]
[TaskCategory("Reflection")]
[TaskIcon("{SkinColor}ReflectionIcon.png")]
public class GetPropertyValue : Action
{
  [Tooltip("The GameObject to get the property of")]
  public SharedGameObject targetGameObject;
  [Tooltip("The component to get the property of")]
  public SharedString componentName;
  [Tooltip("The name of the property")]
  public SharedString propertyName;
  [Tooltip("The value of the property")]
  [RequiredField]
  public SharedVariable propertyValue;

  public override TaskStatus OnUpdate()
  {
    if (this.propertyValue == null)
    {
      Debug.LogWarning((object) "Unable to get property - property value is null");
      return TaskStatus.Failure;
    }
    System.Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
    if (typeWithinAssembly == (System.Type) null)
    {
      Debug.LogWarning((object) "Unable to get property - type is null");
      return TaskStatus.Failure;
    }
    Component component = this.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) ("Unable to get the property with component " + this.componentName.Value));
      return TaskStatus.Failure;
    }
    this.propertyValue.SetValue(component.GetType().GetProperty(this.propertyName.Value).GetValue((object) component, (object[]) null));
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
