// Decompiled with JetBrains decompiler
// Type: TPS.Net.TableVersionData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Threading;
using TPS.RunTime;
using TPSData;
using UniRx.Async;

#nullable disable
namespace TPS.Net;

public class TableVersionData
{
  public static readonly int code_version = 1;
  private static string _cachedTableVersion = string.Empty;
  private static bool _tableVersionInitialized = false;
  private static readonly object _tableVersionLock = new object();

  public static void InitializeTableVersion()
  {
    if (Thread.CurrentThread.ManagedThreadId != 1)
      return;
    int key = 1;
    DataTableVersionSht dataTableVersionSht = Singleton<ExcelDataLoader>.GetInstance().Get<DataTableVersionSht>(key);
    if (dataTableVersionSht != null)
    {
      lock (TableVersionData._tableVersionLock)
      {
        TableVersionData._cachedTableVersion = dataTableVersionSht.Version.ToString();
        TableVersionData._tableVersionInitialized = true;
      }
    }
    else
      LogManager.LogError($"DataTableVersionSht获取失败,ID = {key}>>>>>>>");
  }

  public static string GetClientTableVersion()
  {
    bool flag = Thread.CurrentThread.ManagedThreadId == PlayerLoopHelper.MainThreadId;
    if (flag && !TableVersionData._tableVersionInitialized)
      TableVersionData.InitializeTableVersion();
    lock (TableVersionData._tableVersionLock)
    {
      if (TableVersionData._tableVersionInitialized)
        return TableVersionData._cachedTableVersion;
    }
    if (!flag)
      return string.Empty;
    int key = 1;
    DataTableVersionSht dataTableVersionSht = Singleton<ExcelDataLoader>.GetInstance().Get<DataTableVersionSht>(key);
    if (dataTableVersionSht != null)
    {
      string clientTableVersion = dataTableVersionSht.Version.ToString();
      lock (TableVersionData._tableVersionLock)
      {
        TableVersionData._cachedTableVersion = clientTableVersion;
        TableVersionData._tableVersionInitialized = true;
      }
      return clientTableVersion;
    }
    LogManager.LogError($"DataTableVersionSht获取失败,ID = {key}>>>>>>>");
    return string.Empty;
  }
}
