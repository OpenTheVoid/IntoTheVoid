// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.InvokeMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Invokes the specified method with the specified parameters. Can optionally store the return value. Returns success if the method was invoked.")]
[TaskCategory("Reflection")]
[TaskIcon("{SkinColor}ReflectionIcon.png")]
public class InvokeMethod : Action
{
  [Tooltip("The GameObject to invoke the method on")]
  public SharedGameObject targetGameObject;
  [Tooltip("The component to invoke the method on")]
  public SharedString componentName;
  [Tooltip("The name of the method")]
  public SharedString methodName;
  [Tooltip("The first parameter of the method")]
  public SharedVariable parameter1;
  [Tooltip("The second parameter of the method")]
  public SharedVariable parameter2;
  [Tooltip("The third parameter of the method")]
  public SharedVariable parameter3;
  [Tooltip("The fourth parameter of the method")]
  public SharedVariable parameter4;
  [Tooltip("Store the result of the invoke call")]
  public SharedVariable storeResult;

  public override TaskStatus OnUpdate()
  {
    System.Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
    if (typeWithinAssembly == (System.Type) null)
    {
      Debug.LogWarning((object) "Unable to invoke - type is null");
      return TaskStatus.Failure;
    }
    Component component = this.GetDefaultGameObject(this.targetGameObject.Value).GetComponent(typeWithinAssembly);
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) ("Unable to invoke method with component " + this.componentName.Value));
      return TaskStatus.Failure;
    }
    List<object> objectList = new List<object>();
    List<System.Type> typeList = new List<System.Type>();
    for (int index = 0; index < 4 && this.GetType().GetField("parameter" + (index + 1).ToString()).GetValue((object) this) is SharedVariable sharedVariable; ++index)
    {
      objectList.Add(sharedVariable.GetValue());
      typeList.Add(sharedVariable.GetType().GetProperty("Value").PropertyType);
    }
    MethodInfo method = component.GetType().GetMethod(this.methodName.Value, typeList.ToArray());
    if (method == (MethodInfo) null)
    {
      Debug.LogWarning((object) $"Unable to invoke method {this.methodName.Value} on component {this.componentName.Value}");
      return TaskStatus.Failure;
    }
    object obj = method.Invoke((object) component, objectList.ToArray());
    if (this.storeResult != null)
      this.storeResult.SetValue(obj);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.componentName = (SharedString) null;
    this.methodName = (SharedString) null;
    this.parameter1 = (SharedVariable) null;
    this.parameter2 = (SharedVariable) null;
    this.parameter3 = (SharedVariable) null;
    this.parameter4 = (SharedVariable) null;
    this.storeResult = (SharedVariable) null;
  }
}
