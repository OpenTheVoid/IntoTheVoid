// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.AutocompliteCommandEntry
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Registry;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class AutocompliteCommandEntry : MonoBehaviour
{
  private const string JAHRO_COMMAND_PARAMETERS = "<color=#6A6A6A>{0}</color>";
  private Text _textComponent;
  private ConsoleCommandEntry _currentCommand;
  private Action<ConsoleCommandEntry> _onSubmitAction;

  private void Awake()
  {
    this._textComponent = this.GetComponentInChildren<Text>();
    this.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClicked));
  }

  public void Init(Action<ConsoleCommandEntry> onSubmitAction)
  {
    this._onSubmitAction = onSubmitAction;
  }

  public void Show(ConsoleCommandEntry entry)
  {
    this._currentCommand = entry;
    this._textComponent.text = this._currentCommand.Name + $"<color=#6A6A6A>{this._currentCommand.GetReadableParameters()}</color>";
    LayoutRebuilder.ForceRebuildLayoutImmediate(this._textComponent.GetComponent<RectTransform>());
    this.gameObject.CustomActive(true);
  }

  public void Hide() => this.gameObject.CustomActive(false);

  private void OnClicked() => this._onSubmitAction(this._currentCommand);
}
