// Decompiled with JetBrains decompiler
// Type: MyInk.DialogueVariables
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Ink.Runtime;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace MyInk;

public class DialogueVariables
{
  private Story globalVariablesStory;

  public Dictionary<string, Ink.Runtime.Object> variables { get; private set; }

  public DialogueVariables(TextAsset loadGlobalsJson)
  {
    this.globalVariablesStory = new Story(loadGlobalsJson.text);
    this.variables = new Dictionary<string, Ink.Runtime.Object>();
    foreach (string str in this.globalVariablesStory.variablesState)
    {
      Ink.Runtime.Object variableWithName = this.globalVariablesStory.variablesState.GetVariableWithName(str);
      this.variables[str] = variableWithName;
    }
  }

  public void SaveVariables()
  {
  }

  public void StartListening(Story story)
  {
    if (!(bool) (Ink.Runtime.Object) story)
      return;
    this.VariablesToStory(story);
    story.variablesState.variableChangedEvent += new VariablesState.VariableChanged(this.VariableChanged);
  }

  public void StopListening(Story story)
  {
    if (!(bool) (Ink.Runtime.Object) story)
      return;
    story.variablesState.variableChangedEvent -= new VariablesState.VariableChanged(this.VariableChanged);
  }

  private void VariableChanged(string name, Ink.Runtime.Object value)
  {
    LogManager.LogError($"Vardable changed: {name} = {value?.ToString()}");
    if (!this.variables.ContainsKey(name))
      return;
    this.variables[name] = value;
  }

  private void VariablesToStory(Story story)
  {
    foreach (KeyValuePair<string, Ink.Runtime.Object> variable in this.variables)
      story.variablesState.SetGlobal(variable.Key, variable.Value);
  }
}
