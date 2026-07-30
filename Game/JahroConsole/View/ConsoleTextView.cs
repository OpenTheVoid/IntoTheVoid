// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleTextView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Logging;
using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ConsoleTextView : ConsoleBaseView
{
  public LayoutElement MobilePlaceholder;
  public GameObject Controls;
  public GameObject ControlsCancelButton;
  public GameObject SelectButton;
  public GameObject CancelButton;
  public GameObject FilterArea;
  private VerticalLayoutGroup _layoutGroup;
  private RectTransform _rectTransform;

  public ConsoleWindowOutputBehaviour OutputBehavior { get; private set; }

  public ConsoleWindowInputBehaviour InputBehavior { get; private set; }

  private void Start()
  {
    this._rectTransform = this.GetComponent<RectTransform>();
    this._layoutGroup = this.GetComponent<VerticalLayoutGroup>();
    this.RefreshSafeArea();
  }

  protected override void OnDeactivate()
  {
    base.OnDeactivate();
    this.CancelSelectMode();
  }

  public override void Init(ConsoleMainWindow mainWindow)
  {
    base.Init(mainWindow);
    this.OutputBehavior = this.GetComponentInChildren<ConsoleWindowOutputBehaviour>();
    this.OutputBehavior.Init(mainWindow.IsMobileMode);
    this.InputBehavior = this.GetComponentInChildren<ConsoleWindowInputBehaviour>();
    this.InputBehavior.DidEnterCommand += new Action<string>(this.DidEnterCommand);
    mainWindow.HeaderPanelBehaviour.LogsIndicator.DataSourceCounter = this.OutputBehavior.DataSource.GetCounter();
    this.CancelSelectMode();
    if (mainWindow.IsMobileMode)
      this.FilterArea.SetActive(false);
    else
      this.FilterArea.SetActive(true);
  }

  public void EnterSelectMode()
  {
    this.InputBehavior.Disable();
    this.Controls.SetActive(true);
    this.OutputBehavior.SelectMode(true);
    this.SelectButton.gameObject.CustomActive(false);
    this.CancelButton.gameObject.CustomActive(true);
    this.OptionsView?.Close();
    if (!this.MainWindow.IsMobileMode)
      return;
    this.ControlsCancelButton.SetActive(true);
  }

  public void CancelSelectMode()
  {
    this.InputBehavior.Enable();
    this.Controls.SetActive(false);
    this.OutputBehavior.SelectMode(false);
    this.SelectButton.gameObject.CustomActive(true);
    this.CancelButton.gameObject.CustomActive(false);
    this.ControlsCancelButton.SetActive(false);
  }

  public void Clear()
  {
    this.CancelSelectMode();
    JahroLogger.ClearAllLogs();
    this.OptionsView?.Close();
  }

  public void CopySelected()
  {
    this.OutputBehavior.CopySelectedItems();
    this.CancelSelectMode();
  }

  public void ShareSelected()
  {
    this.OutputBehavior.ShareSelectedItems();
    this.CancelSelectMode();
  }

  public void SelectAll() => this.OutputBehavior.SelectAll();

  public void SearchQueryUpdated(string searchQuery) => this.OutputBehavior.SetFilter(searchQuery);

  public override void OnStateSave(ConsoleStorage storage)
  {
    base.OnStateSave(storage);
    storage.GeneralSettings.filterDebug = this.OutputBehavior.FilterTogglesBehaviour.ToggleDebug.isOn;
    storage.GeneralSettings.filterWarning = this.OutputBehavior.FilterTogglesBehaviour.ToggleWarnings.isOn;
    storage.GeneralSettings.filterError = this.OutputBehavior.FilterTogglesBehaviour.ToggleErrors.isOn;
    storage.GeneralSettings.filterCommands = this.OutputBehavior.FilterTogglesBehaviour.ToggleCommands.isOn;
  }

  public override void OnStateLoad(ConsoleStorage storage)
  {
    this.OutputBehavior.FilterTogglesBehaviour.UpdateStates(storage.GeneralSettings.filterDebug, storage.GeneralSettings.filterWarning, storage.GeneralSettings.filterError, storage.GeneralSettings.filterCommands);
  }

  internal override void OnWindowRectChanged(Rect rect)
  {
    base.OnWindowRectChanged(rect);
    this.OutputBehavior.OnMainWindowRectChanged(rect);
  }

  private void Update()
  {
    if (this.InputBehavior.IsFocused() && TouchScreenKeyboard.visible)
    {
      Vector2 localPoint;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(this._rectTransform, new Vector2(0.0f, KeyboardTracker.GetSoftKeyboardHeight() * (float) Screen.height), (Camera) null, out localPoint);
      this.MobilePlaceholder.preferredHeight = localPoint.y - this._rectTransform.rect.min.y + 3f;
    }
    else
      this.MobilePlaceholder.preferredHeight = 0.0f;
  }

  private void DidEnterCommand(string obj) => this.OutputBehavior.ScrollToBottom();

  private void RefreshSafeArea()
  {
    int left = (int) Mathf.Max(this.SafeArea.x / this.ScaleFactor, 0.0f);
    int right = (int) Mathf.Max(((float) Screen.width - (this.SafeArea.x + this.SafeArea.width)) / this.ScaleFactor, 0.0f);
    if (!((UnityEngine.Object) this._layoutGroup != (UnityEngine.Object) null))
      return;
    this._layoutGroup.padding = new RectOffset(left, right, 0, 0);
  }

  protected override void OnSafeAreaChanged(Rect safeArea, float scaleFactor)
  {
    base.OnSafeAreaChanged(safeArea, scaleFactor);
    this.RefreshSafeArea();
  }
}
