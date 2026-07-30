// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DownloadComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Download;
using GameFramework.Event;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Download")]
public sealed class DownloadComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private const int OneMegaBytes = 1048576 /*0x100000*/;
  private IDownloadManager m_DownloadManager;
  private EventComponent m_EventComponent;
  [SerializeField]
  private Transform m_InstanceRoot;
  [SerializeField]
  private string m_DownloadAgentHelperTypeName = "UnityGameFramework.Runtime.UnityWebRequestDownloadAgentHelper";
  [SerializeField]
  private DownloadAgentHelperBase m_CustomDownloadAgentHelper;
  [SerializeField]
  private int m_DownloadAgentHelperCount = 3;
  [SerializeField]
  private float m_Timeout = 30f;
  [SerializeField]
  private int m_FlushSize = 1048576 /*0x100000*/;

  public bool Paused
  {
    get => this.m_DownloadManager.Paused;
    set => this.m_DownloadManager.Paused = value;
  }

  public int TotalAgentCount => this.m_DownloadManager.TotalAgentCount;

  public int FreeAgentCount => this.m_DownloadManager.FreeAgentCount;

  public int WorkingAgentCount => this.m_DownloadManager.WorkingAgentCount;

  public int WaitingTaskCount => this.m_DownloadManager.WaitingTaskCount;

  public float Timeout
  {
    get => this.m_DownloadManager.Timeout;
    set => this.m_DownloadManager.Timeout = this.m_Timeout = value;
  }

  public int FlushSize
  {
    get => this.m_DownloadManager.FlushSize;
    set => this.m_DownloadManager.FlushSize = this.m_FlushSize = value;
  }

  public float CurrentSpeed => this.m_DownloadManager.CurrentSpeed;

  protected override void Awake()
  {
    base.Awake();
    this.m_DownloadManager = GameFrameworkEntry.GetModule<IDownloadManager>();
    if (this.m_DownloadManager == null)
    {
      Log.Fatal("Download manager is invalid.");
    }
    else
    {
      this.m_DownloadManager.DownloadStart += (this.OnDownloadStart);
      this.m_DownloadManager.DownloadUpdate += (this.OnDownloadUpdate);
      this.m_DownloadManager.DownloadSuccess += (this.OnDownloadSuccess);
      this.m_DownloadManager.DownloadFailure += (this.OnDownloadFailure);
      this.m_DownloadManager.FlushSize = this.m_FlushSize;
      this.m_DownloadManager.Timeout = this.m_Timeout;
    }
  }

  private void Start()
  {
    this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
    if ((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null)
    {
      Log.Fatal("Event component is invalid.");
    }
    else
    {
      if ((UnityEngine.Object) this.m_InstanceRoot == (UnityEngine.Object) null)
      {
        this.m_InstanceRoot = new GameObject("Download Agent Instances").transform;
        this.m_InstanceRoot.SetParent(this.gameObject.transform);
        this.m_InstanceRoot.localScale = Vector3.one;
      }
      for (int index = 0; index < this.m_DownloadAgentHelperCount; ++index)
        this.AddDownloadAgentHelper(index);
    }
  }

  public TaskInfo GetDownloadInfo(int serialId) => this.m_DownloadManager.GetDownloadInfo(serialId);

  public TaskInfo[] GetDownloadInfos(string tag) => this.m_DownloadManager.GetDownloadInfos(tag);

  public void GetDownloadInfos(string tag, List<TaskInfo> results)
  {
    this.m_DownloadManager.GetDownloadInfos(tag, results);
  }

  public TaskInfo[] GetAllDownloadInfos() => this.m_DownloadManager.GetAllDownloadInfos();

  public void GetAllDownloadInfos(List<TaskInfo> results)
  {
    this.m_DownloadManager.GetAllDownloadInfos(results);
  }

  public int AddDownload(string downloadPath, string downloadUri)
  {
    return this.AddDownload(downloadPath, downloadUri, (string) null, 0, (object) null);
  }

  public int AddDownload(string downloadPath, string downloadUri, string tag)
  {
    return this.AddDownload(downloadPath, downloadUri, tag, 0, (object) null);
  }

  public int AddDownload(string downloadPath, string downloadUri, int priority)
  {
    return this.AddDownload(downloadPath, downloadUri, (string) null, priority, (object) null);
  }

  public int AddDownload(string downloadPath, string downloadUri, object userData)
  {
    return this.AddDownload(downloadPath, downloadUri, (string) null, 0, userData);
  }

  public int AddDownload(string downloadPath, string downloadUri, string tag, int priority)
  {
    return this.AddDownload(downloadPath, downloadUri, tag, priority, (object) null);
  }

  public int AddDownload(string downloadPath, string downloadUri, string tag, object userData)
  {
    return this.AddDownload(downloadPath, downloadUri, tag, 0, userData);
  }

  public int AddDownload(string downloadPath, string downloadUri, int priority, object userData)
  {
    return this.AddDownload(downloadPath, downloadUri, (string) null, priority, userData);
  }

  public int AddDownload(
    string downloadPath,
    string downloadUri,
    string tag,
    int priority,
    object userData)
  {
    return this.m_DownloadManager.AddDownload(downloadPath, downloadUri, tag, priority, userData);
  }

  public bool RemoveDownload(int serialId) => this.m_DownloadManager.RemoveDownload(serialId);

  public int RemoveDownloads(string tag) => this.m_DownloadManager.RemoveDownloads(tag);

  public int RemoveAllDownloads() => this.m_DownloadManager.RemoveAllDownloads();

  private void AddDownloadAgentHelper(int index)
  {
    DownloadAgentHelperBase helper = Helper.CreateHelper<DownloadAgentHelperBase>(this.m_DownloadAgentHelperTypeName, this.m_CustomDownloadAgentHelper, index);
    if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
    {
      Log.Error("Can not create download agent helper.");
    }
    else
    {
      helper.name = GameFramework.Utility.Text.Format<int>("Download Agent Helper - {0}", index);
      Transform transform = helper.transform;
      transform.SetParent(this.m_InstanceRoot);
      transform.localScale = Vector3.one;
      this.m_DownloadManager.AddDownloadAgentHelper((IDownloadAgentHelper) helper);
    }
  }

  private void OnDownloadStart(object sender, GameFramework.Download.DownloadStartEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) DownloadStartEventArgs.Create(e));
  }

  private void OnDownloadUpdate(object sender, GameFramework.Download.DownloadUpdateEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) DownloadUpdateEventArgs.Create(e));
  }

  private void OnDownloadSuccess(object sender, GameFramework.Download.DownloadSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) DownloadSuccessEventArgs.Create(e));
  }

  private void OnDownloadFailure(object sender, GameFramework.Download.DownloadFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) DownloadFailureEventArgs.Create(e));
  }
}
