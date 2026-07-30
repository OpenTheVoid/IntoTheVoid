// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ConsoleWindowOutputBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using JahroConsole.Logging;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace JahroConsole.View;

internal class ConsoleWindowOutputBehaviour : MonoBehaviour
{
  internal FilterTogglesBehaviour FilterTogglesBehaviour;
  [SerializeField]
  internal JahroScrollView JahroScrollView;

  public JahroCommandsDataSource DataSource { get; private set; }

  private void Update() => this.DataSource.Update();

  public void Init(bool mobileMode)
  {
    this.DataSource = new JahroCommandsDataSource(this.JahroScrollView);
    this.FilterTogglesBehaviour = this.GetComponentInChildren<FilterTogglesBehaviour>();
    JahroLogger.OnLogEvent += new JahroCommandInputHandler(this.OnLogEvent);
    JahroLogger.OnClearAllLogs += new Action(this.ClearAll);
    this.JahroScrollView.MobileMode = mobileMode;
    this.JahroScrollView.OnEntityCopy += new Action<JahroCommandEntity>(this.CopyItem);
    this.JahroScrollView.OnEntityShare += new Action<JahroCommandEntity>(this.ShareItem);
  }

  public void ScrollToBottom() => this.JahroScrollView.ScrollDown();

  public void SelectMode(bool enabled)
  {
    if (!enabled)
      this.DataSource?.ResetSelection();
    this.JahroScrollView.SelectMode(enabled);
  }

  public void CopySelectedItems()
  {
    List<JahroCommandEntity> selectedItems = this.DataSource.GetSelectedItems();
    if (selectedItems.Count <= 0)
      return;
    JahroEntriesCopyHelper.CopyToClipboard(JahroLogsFormatter.EntriesToReadableFormat(selectedItems));
  }

  public void ShareSelectedItems()
  {
    List<JahroCommandEntity> selectedItems = this.DataSource.GetSelectedItems();
    if (selectedItems.Count <= 0)
      return;
    JahroShareManager.Share(JahroLogsFormatter.EntriesToReadableFormat(selectedItems));
  }

  public void SelectAll() => this.DataSource?.SelectAll();

  private void CopyItem(JahroCommandEntity item)
  {
    JahroEntriesCopyHelper.CopyToClipboard(JahroLogsFormatter.EntryToReadableFormat(item));
  }

  private void ShareItem(JahroCommandEntity item)
  {
    JahroShareManager.Share(JahroLogsFormatter.EntryToReadableFormat(item));
  }

  public void SetFilter(bool showLogs, bool showWarnings, bool showErrors, bool showCommands)
  {
    this.DataSource?.SetFilter(showLogs, showWarnings, showErrors, showCommands);
  }

  public void SetFilter(string messageString) => this.DataSource?.SetFilter(messageString);

  public void OnMainWindowRectChanged(Rect rect)
  {
    this.DataSource.UpdateReferenceSize(rect);
    this.JahroScrollView.UpdateOnScreenChanged();
  }

  private void ClearAll() => this.DataSource?.Clear();

  private void OnLogEvent(string message, string context, EJahroLogType logType)
  {
    this.DataSource?.Append(message, context, logType);
  }

  private void OnDestroy()
  {
    JahroLogger.OnLogEvent -= new JahroCommandInputHandler(this.OnLogEvent);
    JahroLogger.OnClearAllLogs -= new Action(this.ClearAll);
  }
}
