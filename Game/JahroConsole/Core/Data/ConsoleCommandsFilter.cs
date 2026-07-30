// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Data.ConsoleCommandsFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

#nullable disable
namespace JahroConsole.Core.Data;

internal class ConsoleCommandsFilter
{
  private List<JahroCommandEntity> filteredList = new List<JahroCommandEntity>(1000);
  private bool isFiltering;
  private bool isFilteringFinished;
  private JahroDatasourceFilterSettings filterSettings;

  public event Action<List<JahroCommandEntity>> FilteringFinished;

  public ConsoleCommandsFilter(JahroDatasourceFilterSettings settings)
  {
    this.filterSettings = settings;
  }

  public void Update()
  {
    if (!this.isFiltering || !this.isFilteringFinished)
      return;
    Action<List<JahroCommandEntity>> filteringFinished = this.FilteringFinished;
    if (filteringFinished != null)
      filteringFinished(new List<JahroCommandEntity>((IEnumerable<JahroCommandEntity>) this.filteredList));
    this.isFiltering = false;
    this.filteredList.Clear();
  }

  public void FilterCommands(List<JahroCommandEntity> unfiltered)
  {
    ThreadPool.QueueUserWorkItem(new WaitCallback(this.PerformFiltering), (object) unfiltered);
  }

  private void PerformFiltering(object unfiltered)
  {
    this.isFiltering = true;
    this.isFilteringFinished = false;
    this.filteredList.Clear();
    if (!(unfiltered is List<JahroCommandEntity> jahroCommandEntityList))
      throw new InvalidDataException("Data seems to be corrupted");
    foreach (JahroCommandEntity command in jahroCommandEntityList)
    {
      if (this.IsCommandCorrespondsToFilter(command))
        this.filteredList.Add(command);
    }
    this.isFilteringFinished = true;
  }

  public bool IsCommandCorrespondsToFilter(JahroCommandEntity command)
  {
    EJahroLogType logType = command.LogType;
    return logType == EJahroLogType.JahroInfo || (this.filterSettings.ShowErrors || logType != EJahroLogType.Assert && logType != EJahroLogType.Error && logType != EJahroLogType.Exception) && (this.filterSettings.ShowWarnings || logType != EJahroLogType.Warning) && (this.filterSettings.ShowLogs || logType != EJahroLogType.Log) && (this.filterSettings.ShowJahroLogs || logType != EJahroLogType.JahroCommand && logType != EJahroLogType.JahroDebug && logType != EJahroLogType.JahroError && logType != EJahroLogType.JahroException && logType != EJahroLogType.JahroWarning) && (string.IsNullOrEmpty(this.filterSettings.SearchString) || command.Message.Contains(this.filterSettings.SearchString) || command.StackTrace.Contains(this.filterSettings.SearchString));
  }
}
