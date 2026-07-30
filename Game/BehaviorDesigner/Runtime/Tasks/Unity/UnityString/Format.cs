// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityString.Format
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityString;

[TaskCategory("Unity/String")]
[TaskDescription("Stores a string with the specified format.")]
public class Format : BehaviorDesigner.Runtime.Tasks.Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The format of the string")]
  public SharedString format;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Any variables to appear in the string")]
  public SharedGenericVariable[] variables;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The result of the format")]
  [RequiredField]
  public SharedString storeResult;
  private object[] variableValues;

  public override void OnAwake() => this.variableValues = new object[this.variables.Length];

  public override TaskStatus OnUpdate()
  {
    for (int index = 0; index < this.variableValues.Length; ++index)
      this.variableValues[index] = this.variables[index].Value.value.GetValue();
    try
    {
      this.storeResult.Value = string.Format(this.format.Value, this.variableValues);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
      return TaskStatus.Failure;
    }
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.format = (SharedString) "";
    this.variables = (SharedGenericVariable[]) null;
    this.storeResult = (SharedString) null;
  }
}
