// Decompiled with JetBrains decompiler
// Type: TPSFramework.ProcedureUpdateResources
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using GameFramework;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using GameFramework.Resource;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

using ResourceUpdateChangedEventArgs = UnityGameFramework.Runtime.ResourceUpdateChangedEventArgs;
using ResourceUpdateFailureEventArgs = UnityGameFramework.Runtime.ResourceUpdateFailureEventArgs;
using ResourceUpdateStartEventArgs = UnityGameFramework.Runtime.ResourceUpdateStartEventArgs;
using ResourceUpdateSuccessEventArgs = UnityGameFramework.Runtime.ResourceUpdateSuccessEventArgs;

#nullable disable
namespace TPSFramework;

public class ProcedureUpdateResources : ProcedureBase
{
  private bool m_UpdateResourcesComplete;
  private int m_UpdateCount;
  private long m_UpdateTotalCompressedLength;
  private int m_UpdateSuccessCount;
  private List<ProcedureUpdateResources.UpdateLengthData> m_UpdateLengthData = new List<ProcedureUpdateResources.UpdateLengthData>();

  protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
  {
    base.OnEnter(procedureOwner);
    this.m_UpdateResourcesComplete = false;
    this.m_UpdateCount = (int) procedureOwner.GetData<VarInt32>("UpdateResourceCount");
    procedureOwner.RemoveData("UpdateResourceCount");
    this.m_UpdateTotalCompressedLength = (long) procedureOwner.GetData<VarInt64>("UpdateResourceTotalCompressedLength");
    procedureOwner.RemoveData("UpdateResourceTotalCompressedLength");
    this.m_UpdateSuccessCount = 0;
    this.m_UpdateLengthData.Clear();
    GameEntry.Event.Subscribe(ResourceUpdateStartEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceUpdateStart));
    GameEntry.Event.Subscribe(ResourceUpdateChangedEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceUpdateChanged));
    GameEntry.Event.Subscribe(ResourceUpdateSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceUpdateSuccess));
    GameEntry.Event.Subscribe(ResourceUpdateFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceUpdateFailure));
    if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
      LoginSceneManager.Instance.ShowDialog(new UpdateDialogWindowData()
      {
        title = "正在使用移动数据",
        content = $"最新数据 {this.GetByteLengthString(this.m_UpdateTotalCompressedLength)}，是否继续使用移动数据下载？",
        confirmBtnData = {
          text = "下载",
          action = (Action) (() => this.StartUpdateResources((object) null))
        },
        cancelBtnData = {
          text = "退出",
          action = (Action) (() => UnityGameFramework.Runtime.GameEntry.Shutdown(ShutdownType.Quit))
        }
      });
    else
      LoginSceneManager.Instance.ShowDialog(new UpdateDialogWindowData()
      {
        title = "有可下载的资源",
        content = "最新数据 " + this.GetByteLengthString(this.m_UpdateTotalCompressedLength),
        confirmBtnData = {
          text = "下载",
          action = (Action) (() => this.StartUpdateResources((object) null))
        }
      });
  }

  protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
  {
    GameEntry.Event.Unsubscribe(ResourceUpdateStartEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceUpdateStart));
    GameEntry.Event.Unsubscribe(ResourceUpdateChangedEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceUpdateChanged));
    GameEntry.Event.Unsubscribe(ResourceUpdateSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceUpdateSuccess));
    GameEntry.Event.Unsubscribe(ResourceUpdateFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnResourceUpdateFailure));
    base.OnLeave(procedureOwner, isShutdown);
  }

  protected override void OnUpdate(
    IFsm<IProcedureManager> procedureOwner,
    float elapseSeconds,
    float realElapseSeconds)
  {
    base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
    if (!this.m_UpdateResourcesComplete)
      return;
    (this).ChangeState<ProcedureLaunch>(procedureOwner);
  }

  private void StartUpdateResources(object userData)
  {
    GameEntry.Resource.UpdateResources(new UpdateResourcesCompleteCallback(this.OnUpdateResourcesComplete));
  }

  private void RefreshProgress()
  {
    long byteLength = 0;
    for (int index = 0; index < this.m_UpdateLengthData.Count; ++index)
      byteLength += (long) this.m_UpdateLengthData[index].Length;
    float progress = (float) byteLength / (float) this.m_UpdateTotalCompressedLength;
    string description = $"{this.m_UpdateSuccessCount.ToString()}/{this.m_UpdateCount.ToString()}, {this.GetByteLengthString(byteLength)}/{this.GetByteLengthString(this.m_UpdateTotalCompressedLength)}, {progress:P0}, {this.GetByteLengthString((long) (int) GameEntry.Download.CurrentSpeed)}/s";
    LoginSceneManager.Instance.SetProgress(progress, description);
  }

  private string GetByteLengthString(long byteLength)
  {
    if (byteLength < 1024L /*0x0400*/)
      return GameFramework.Utility.Text.Format<long>("{0} Bytes", byteLength);
    if (byteLength < 1048576L /*0x100000*/)
      return GameFramework.Utility.Text.Format<float>("{0:F2} KB", (float) byteLength / 1024f);
    if (byteLength < 1073741824L /*0x40000000*/)
      return GameFramework.Utility.Text.Format<float>("{0:F2} MB", (float) byteLength / 1048576f);
    if (byteLength < 1099511627776L /*0x010000000000*/)
      return GameFramework.Utility.Text.Format<float>("{0:F2} GB", (float) byteLength / 1.07374182E+09f);
    if (byteLength < 1125899906842624L /*0x04000000000000*/)
      return GameFramework.Utility.Text.Format<float>("{0:F2} TB", (float) byteLength / 1.09951163E+12f);
    return byteLength < 1152921504606846976L /*0x1000000000000000*/ ? GameFramework.Utility.Text.Format<float>("{0:F2} PB", (float) byteLength / 1.12589991E+15f) : GameFramework.Utility.Text.Format<float>("{0:F2} EB", (float) byteLength / 1.1529215E+18f);
  }

  private void OnUpdateResourcesComplete(IResourceGroup resourceGroup, bool result)
  {
    if (result)
      this.m_UpdateResourcesComplete = true;
    else
      Log.Error("Update resources complete with errors.");
  }

  private void OnResourceUpdateStart(object sender, GameEventArgs e)
  {
    ResourceUpdateStartEventArgs updateStartEventArgs = (ResourceUpdateStartEventArgs) e;
    for (int index = 0; index < this.m_UpdateLengthData.Count; ++index)
    {
      if (this.m_UpdateLengthData[index].Name == updateStartEventArgs.Name)
      {
        this.m_UpdateLengthData[index].Length = 0;
        this.RefreshProgress();
        return;
      }
    }
    this.m_UpdateLengthData.Add(new ProcedureUpdateResources.UpdateLengthData(updateStartEventArgs.Name));
  }

  private void OnResourceUpdateChanged(object sender, GameEventArgs e)
  {
    ResourceUpdateChangedEventArgs changedEventArgs = (ResourceUpdateChangedEventArgs) e;
    for (int index = 0; index < this.m_UpdateLengthData.Count; ++index)
    {
      if (this.m_UpdateLengthData[index].Name == changedEventArgs.Name)
      {
        this.m_UpdateLengthData[index].Length = changedEventArgs.CurrentLength;
        this.RefreshProgress();
        break;
      }
    }
  }

  private void OnResourceUpdateSuccess(object sender, GameEventArgs e)
  {
    ResourceUpdateSuccessEventArgs successEventArgs = (ResourceUpdateSuccessEventArgs) e;
    for (int index = 0; index < this.m_UpdateLengthData.Count; ++index)
    {
      if (this.m_UpdateLengthData[index].Name == successEventArgs.Name)
      {
        this.m_UpdateLengthData[index].Length = successEventArgs.CompressedLength;
        ++this.m_UpdateSuccessCount;
        this.RefreshProgress();
        break;
      }
    }
  }

  private void OnResourceUpdateFailure(object sender, GameEventArgs e)
  {
    ResourceUpdateFailureEventArgs failureEventArgs = (ResourceUpdateFailureEventArgs) e;
    if (failureEventArgs.RetryCount >= failureEventArgs.TotalRetryCount)
    {
      Log.Error<string, string, string, string>("Update resource '{0}' failure from '{1}' with error message '{2}', retry count '{3}'.", failureEventArgs.Name, failureEventArgs.DownloadUri, failureEventArgs.ErrorMessage, failureEventArgs.RetryCount.ToString());
    }
    else
    {
      for (int index = 0; index < this.m_UpdateLengthData.Count; ++index)
      {
        if (this.m_UpdateLengthData[index].Name == failureEventArgs.Name)
        {
          this.m_UpdateLengthData.Remove(this.m_UpdateLengthData[index]);
          this.RefreshProgress();
          break;
        }
      }
    }
  }

  private class UpdateLengthData
  {
    private readonly string m_Name;

    public UpdateLengthData(string name) => this.m_Name = name;

    public string Name => this.m_Name;

    public int Length { get; set; }
  }
}
