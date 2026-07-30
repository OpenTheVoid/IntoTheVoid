// Decompiled with JetBrains decompiler
// Type: PatchDownloaderManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using YooAsset;

#nullable disable
public class PatchDownloaderManager : Singleton<PatchDownloaderManager>
{
  private string PackageName = "intothevoid";
  private int BackdownloadingMaxNum = 2;
  private int maindownloadingMaxNum = 10;
  private ResourceDownloaderOperation backdownloader;
  private ResourceDownloaderOperation maindownloader;
  private Action<bool> finishCb;
  private Action<float> updateCb;

  public override void Init() => base.Init();

  public void StartBackGroundDownload()
  {
    if (!this.IsNewHandState())
      return;
    this.backdownloader = YooAssets.GetPackage(this.PackageName).CreateResourceDownloader(this.BackdownloadingMaxNum, 3, 300);
    if (this.backdownloader.TotalDownloadCount <= 0)
      return;
    this.backdownloader.BeginDownload();
  }

  public long CheckHasUpdateDownload()
  {
    if (this.backdownloader != null)
      this.backdownloader.CancelDownload();
    this.maindownloader = YooAssets.GetPackage(this.PackageName).CreateResourceDownloader(this.maindownloadingMaxNum, 3, 300);
    return this.maindownloader.TotalDownloadCount > 0 ? this.maindownloader.TotalDownloadBytes : 0L;
  }

  public void MainUpdateDownload(Action<bool> _finishCb, Action<float> _updateCb)
  {
    this.finishCb = _finishCb;
    this.updateCb = _updateCb;
    if (this.maindownloader == null)
      this.maindownloader = YooAssets.GetPackage(this.PackageName).CreateResourceDownloader(this.maindownloadingMaxNum, 3, 300);
    if (this.maindownloader != null && this.maindownloader.TotalDownloadCount > 0)
    {
      ResourceDownloaderOperation maindownloader1 = this.maindownloader;
      maindownloader1.OnDownloadOverCallback = maindownloader1.OnDownloadOverCallback + new DownloaderOperation.OnDownloadOver(this.DownladOverCallback);
      ResourceDownloaderOperation maindownloader2 = this.maindownloader;
      maindownloader2.OnDownloadProgressCallback = maindownloader2.OnDownloadProgressCallback + new DownloaderOperation.OnDownloadProgress(this.ProgressCallback);
      this.maindownloader.BeginDownload();
    }
    else
    {
      Action<bool> finishCb = this.finishCb;
      if (finishCb == null)
        return;
      finishCb(true);
    }
  }

  private void DownladOverCallback(bool isSucceed)
  {
    Action<bool> finishCb = this.finishCb;
    if (finishCb == null)
      return;
    finishCb(isSucceed);
  }

  private void ProgressCallback(
    int totalDownloadCount,
    int currentDownloadCount,
    long totalDownloadSizeBytes,
    long currentDownloadSizeBytes)
  {
    Action<float> updateCb = this.updateCb;
    if (updateCb == null)
      return;
    updateCb((float) (currentDownloadSizeBytes / totalDownloadSizeBytes));
  }

  public void ChangeNewHandState()
  {
  }

  public bool IsNewHandState() => false;
}
