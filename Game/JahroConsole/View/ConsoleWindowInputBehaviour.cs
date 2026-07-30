// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleWindowInputBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Core.Registry;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ConsoleWindowInputBehaviour : MonoBehaviour
{
  private AutocompliteHolder autocompliteHolder;
  private LayoutElement _layoutElement;
  private float _targetLayoutElementHeight;
  private CommandsQueue _commandsQueue;
  private TouchScreenKeyboard _keyboard;
  private string _previousAutocomliteText;
  private bool _enabled;
  public InputField CommandsInputField;
  public Button CommandSubmitButton;

  public event Action<string> DidEnterCommand = s => { };

  private void Awake()
  {
    this._layoutElement = this.GetComponent<LayoutElement>();
    this.CommandsInputField.onValueChanged.AddListener(new UnityAction<string>(this.OnInputChanged));
    this.CommandSubmitButton.onClick.AddListener(new UnityAction(this.OnSubmitButtonClick));
    this.autocompliteHolder = this.GetComponentInChildren<AutocompliteHolder>();
    this.autocompliteHolder.OnAutocompliteCommandPress += new Action<ConsoleCommandEntry>(this.OnAutocompliteCommandFill);
  }

  private void Start()
  {
    this.SetAutocomplitePanel(false);
    this._commandsQueue = ConsoleStorageController.Instance.ConsoleStorage.CommandsQueue;
    this._commandsQueue.ResetIndex();
    this.CommandsInputField.GetComponent<JahroInputField>().onSubmit += new Action<string>(this.OnSubmitEvent);
  }

  private void Update()
  {
    if (!this._enabled || !this.CommandsInputField.isFocused)
      return;
    if (Input.GetKeyDown(KeyCode.UpArrow))
    {
      this.CommandsInputField.text = this._commandsQueue.GetUp();
      this.CommandsInputField.caretPosition = this.CommandsInputField.text.Length;
    }
    else
    {
      if (!Input.GetKeyDown(KeyCode.DownArrow))
        return;
      this.CommandsInputField.text = this._commandsQueue.GetDown();
      this.CommandsInputField.caretPosition = this.CommandsInputField.text.Length;
    }
  }

  public void OnSubmitEvent(string text) => this.OnCommandEntered(this.CommandsInputField.text);

  public bool IsFocused() => this.CommandsInputField.isFocused;

  public void Disable()
  {
    this._enabled = false;
    this.CommandsInputField.text = "";
    this.SetAutocomplitePanel(false);
  }

  public void Enable() => this._enabled = true;

  private void OnSubmitButtonClick() => this.OnCommandEntered(this.CommandsInputField.text);

  private void OnInputChanged(string input)
  {
    input = input.Trim();
    if (input.Length == 0)
    {
      this.autocompliteHolder.Clear();
      this.SetAutocomplitePanel(false);
    }
    else
    {
      if (input.Equals(this._previousAutocomliteText))
        return;
      if (this.CommandsInputField.caretPosition != input.Length)
        this.CommandsInputField.MoveTextEnd(true);
      this._previousAutocomliteText = input;
      List<ConsoleCommandEntry> possibleCommandsNames = ConsoleCommandsRegistry.Holder.GetPossibleCommandsNames(input);
      this.autocompliteHolder.UpdateEntries(possibleCommandsNames);
      if (possibleCommandsNames.Count <= 0)
        return;
      this.SetAutocomplitePanel(true);
    }
  }

  private void OnAutocompliteCommandFill(ConsoleCommandEntry command)
  {
    this._previousAutocomliteText = command.Name;
    this.autocompliteHolder.Clear();
    this.SetAutocomplitePanel(false);
    this.CommandsInputField.SetTextWithoutNotify(command.Name + " ");
    this.CommandsInputField.caretPosition = this.CommandsInputField.text.Length;
    if (Application.isMobilePlatform)
      return;
    this.CommandsInputField.ActivateInputField();
    this.StartCoroutine(this.ResetSelection());
  }

  private void OnCommandEntered(string commandText)
  {
    string[] parameters;
    ConsoleCommandsRegistry.InvokeCommand(ConsoleCommandValidator.SplitInput(commandText, out parameters), parameters);
    this.DidEnterCommand(commandText);
    this._commandsQueue.PushCommand(commandText);
    this.CommandsInputField.text = "";
    if (Application.isMobilePlatform)
      return;
    this.CommandsInputField.Select();
    this.CommandsInputField.ActivateInputField();
  }

  private IEnumerator ResetSelection()
  {
    yield return (object) 0;
    this.CommandsInputField.MoveTextEnd(false);
  }

  private void SetAutocomplitePanel(bool visible)
  {
    this._targetLayoutElementHeight = !visible ? 40f : 78f;
    this._layoutElement.preferredHeight = this._targetLayoutElementHeight;
  }
}
