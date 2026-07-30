// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ComparePropertyValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Compares the property value to the value specified. Returns success if the values are the same.")]
[TaskCategory("Reflection")]
[TaskIcon("{SkinColor}ReflectionIcon.png")]
public class ComparePropertyValue : Conditional
{
  [Tooltip("The GameObject to compare the property of")]
  public SharedGameObject targetGameObject;
  [Tooltip("The component to compare the property of")]
  public SharedString componentName;
  [Tooltip("The name of the property")]
  public SharedString propertyName;
  [Tooltip("The value to compare to")]
  public SharedVariable compareValue;

  public override TaskStatus OnUpdate()
  {
    if (this.compareValue == null)
    {
      Debug.LogWarning((object) "Unable to compare field - compare value is null");
      return TaskStatus.Failure;
    }
    System.Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
    if (typeWithinAssembly == (System.Type) null)
    {
      Debug.LogWarning((object) "Unable to compare property - type is null");
      return TaskStatus.Failure;
    }
    Component component = this.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) ("Unable to compare the property with component " + this.componentName.Value));
      return TaskStatus.Failure;
    }
    object obj = component.GetType().GetProperty(this.propertyName.Value).GetValue((object) component, (object[]) null);
    return obj == null && this.compareValue.GetValue() == null || obj.Equals(this.compareValue.GetValue()) ? TaskStatus.Success : TaskStatus.Failure;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.componentName = (SharedString) null;
    this.propertyName = (SharedString) null;
    this.compareValue = (SharedVariable) null;
  }
}
