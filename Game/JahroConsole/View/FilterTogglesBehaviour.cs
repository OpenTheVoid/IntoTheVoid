// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.FilterTogglesBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class FilterTogglesBehaviour : MonoBehaviour
{
  public ConsoleWindowOutputBehaviour Output;
  public Toggle ToggleDebug;
  public Toggle ToggleWarnings;
  public Toggle ToggleErrors;
  public Toggle ToggleCommands;

  private void Awake()
  {
    foreach (Toggle componentsInChild in this.GetComponentsInChildren<Toggle>())
      componentsInChild.onValueChanged.AddListener((UnityAction<bool>) (arg0 => this.Output.SetFilter(this.ToggleDebug.isOn, this.ToggleWarnings.isOn, this.ToggleErrors.isOn, this.ToggleCommands.isOn)));
  }

  public void UpdateStates(bool debug, bool warnings, bool errors, bool commands)
  {
    this.ToggleDebug.SetIsOnWithoutNotify(debug);
    this.ToggleWarnings.SetIsOnWithoutNotify(warnings);
    this.ToggleErrors.SetIsOnWithoutNotify(errors);
    this.ToggleCommands.SetIsOnWithoutNotify(commands);
    this.Output.SetFilter(debug, warnings, errors, commands);
  }
}
