// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.JahroCommandsDataSource
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Logging;
using JahroConsole.View;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace JahroConsole.Core.Data;

internal class JahroCommandsDataSource
{
  public const int DEFAULT_SCROLL_CAPACITY = 1000;
  private const int DEFAULT_ITEM_SIZE = 20;
  private const int SEPARATORS_FOR_PORTRAIGHT = 9;
  private const int SEPARATORS_FOR_LANDSCAPE = 2;
  private List<JahroCommandEntity> allCommandsCache = new List<JahroCommandEntity>(1000);
  private List<JahroCommandEntity> filteredCommandsCache = new List<JahroCommandEntity>(1000);
  private List<JahroCommandEntity> commandsBatch = new List<JahroCommandEntity>(1000);
  private JahroDatasourceFilterSettings filterSettings = new JahroDatasourceFilterSettings();
  private ConsoleCommandsFilter filter;
  private JahroScrollView jahroScrollView;
  private JahroCommandsDataSourceCounter counter = new JahroCommandsDataSourceCounter();

  internal JahroCommandsDataSource(JahroScrollView scrollView)
  {
    this.jahroScrollView = scrollView;
    this.filter = new ConsoleCommandsFilter(this.filterSettings);
    this.filter.FilteringFinished += new Action<List<JahroCommandEntity>>(this.OnFilteringFinished);
    int index1 = Screen.height > Screen.width ? 9 : 2;
    for (int index2 = 0; index2 < index1; ++index2)
      this.allCommandsCache.Insert(0, new JahroCommandEntity(string.Empty, string.Empty, EJahroLogType.JahroInfo));
    this.allCommandsCache.Insert(index1, new JahroCommandEntity(MessagesResource.LogWelcomeMessage, string.Empty, EJahroLogType.JahroInfo));
    this.jahroScrollView.OnGetHeightForIndexPath += new JahroScrollView.HeightItem(this.ScrollOnGetOnGetHeightForIndexPath);
    this.jahroScrollView.OnFillAtIndexPath += new Action<int, JahroScrollItem>(this.OnFillAtIndexPath);
    this.jahroScrollView.OnItemExpanded += new Action<JahroScrollItem>(this.OnItemExpanded);
    this.jahroScrollView.OnResetExpand += new Action(this.OnResetExpand);
    JahroScrollItem component = this.jahroScrollView.Prefab.GetComponent<JahroScrollItem>();
    TextHeightCaluculator.Instance.SetTextComponents(component.ConsoleCommandTextComponent, component.ConsoleDetailsTextComponent);
  }

  private void OnFilteringFinished(List<JahroCommandEntity> obj)
  {
    this.filteredCommandsCache = obj;
    this.ResetScroller();
  }

  public void Update()
  {
    bool flag = false;
    if (this.commandsBatch.Count > 0)
    {
      flag = this.commandsBatch.Any<JahroCommandEntity>((Func<JahroCommandEntity, bool>) (x => x.LogType == EJahroLogType.JahroCommand));
      this.allCommandsCache.AddRange((IEnumerable<JahroCommandEntity>) this.commandsBatch);
      this.filter.FilterCommands(this.allCommandsCache);
      this.commandsBatch.Clear();
    }
    this.filter.Update();
    if (!flag)
      return;
    this.jahroScrollView.ScrollDown();
  }

  public void SelectAll()
  {
    foreach (JahroCommandEntity jahroCommandEntity in this.filteredCommandsCache)
    {
      if (jahroCommandEntity.Selectable)
        jahroCommandEntity.Selected = true;
    }
    this.jahroScrollView.SelectAll();
  }

  public void ResetSelection()
  {
    foreach (JahroCommandEntity jahroCommandEntity in this.filteredCommandsCache)
      jahroCommandEntity.Selected = false;
  }

  public List<JahroCommandEntity> GetSelectedItems()
  {
    List<JahroCommandEntity> selectedItems = new List<JahroCommandEntity>();
    foreach (JahroCommandEntity jahroCommandEntity in this.filteredCommandsCache)
    {
      if (jahroCommandEntity.Selected)
        selectedItems.Add(jahroCommandEntity);
    }
    return selectedItems;
  }

  public JahroCommandsDataSourceCounter GetCounter() => this.counter;

  public void UpdateReferenceSize(Rect rect)
  {
    TextHeightCaluculator.Instance.UpdateReferenceSize(rect.width - 80f);
  }

  private void OnFillAtIndexPath(int arg1, JahroScrollItem item)
  {
    item.gameObject.CustomActive(true);
    item.SetUp(this.filteredCommandsCache[arg1], this.filterSettings.SearchString, this.jahroScrollView.IsSelectMode);
  }

  private int ScrollOnGetOnGetHeightForIndexPath(int index) => this.GetHeightAtIndexPath(index);

  private void OnItemExpanded(JahroScrollItem item)
  {
  }

  private void OnResetExpand()
  {
  }

  public void Append(string message, string context, EJahroLogType logType)
  {
    this.commandsBatch.Add(new JahroCommandEntity(message, context, logType));
    this.counter.AppendLog(logType);
  }

  public void Clear()
  {
    this.allCommandsCache.Clear();
    this.filter.FilterCommands(this.allCommandsCache);
    this.counter.Clear();
  }

  public void SetFilter(string searchedString)
  {
    this.filterSettings.SearchString = searchedString;
    this.filter.FilterCommands(this.allCommandsCache);
  }

  public void SetFilter(bool showLog, bool showWarning, bool showError, bool showJahroLogs)
  {
    this.filterSettings.ShowLogs = showLog;
    this.filterSettings.ShowErrors = showError;
    this.filterSettings.ShowWarnings = showWarning;
    this.filterSettings.ShowJahroLogs = showJahroLogs;
    this.filter.FilterCommands(this.allCommandsCache);
  }

  private void ResetScroller() => this.jahroScrollView.UpdateData(this.filteredCommandsCache.Count);

  private int GetHeightAtIndexPath(int index)
  {
    JahroCommandEntity jahroCommandEntity = this.filteredCommandsCache[index];
    if (jahroCommandEntity == null)
      return 0;
    string message = jahroCommandEntity.Message;
    if (string.IsNullOrEmpty(message))
      return Mathf.RoundToInt(20f);
    if (message == MessagesResource.LogWelcomeMessage)
      return 150;
    int mainTextHeight = TextHeightCaluculator.Instance.GetMainTextHeight(message);
    if (jahroCommandEntity.Expanded)
      mainTextHeight += TextHeightCaluculator.Instance.GetDetailsTextHeight(jahroCommandEntity.StackTrace);
    return mainTextHeight;
  }
}
