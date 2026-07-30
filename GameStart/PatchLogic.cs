// Decompiled with JetBrains decompiler
// Type: PatchLogic
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using AOTSDKManager;
using HoTView;
using HybridCLR;
using LitJson;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Networking;
using YooAsset;

#nullable disable
public class PatchLogic
{
  private string PackageName = "intothevoid";
  private string PackageRawName = "intothevoidRaw";
  public int playMode = 2;
  public List<ResourceDownloaderOperation> resDownloader;
  private int m_UpdateResourceCount;
  private long m_UpdateTotalCompressedLength;
  private float oldTime;
  private float startTime;
  private long oldSize;
  private long oldSpeed;
  private int downOverNum;
  private int downSuccesNum;
  private bool is_prod;
  private const string Review = "Review";
  private string prod_version;
  public int appChannelNum;
  public string packageVersion = "";
  public List<string> hotDlls = new List<string>()
  {
    "Assets/ABResources/Data/Dlls/HotUpdateAssemblies/Assembly-CSharp-firstpass.dll.bytes",
    "Assets/ABResources/Data/Dlls/HotUpdateAssemblies/Assembly-CSharp.dll.bytes"
  };
  private PatchView patchView;
  private Action patchFinshAction;
  private PatchLogic.GameStartState oldState;
  private PatchLogic.GameStartState currentState;
  private bool isWindows;

  public PatchLogic(PatchView _patchView, Action _finish)
  {
    if (Application.platform == RuntimePlatform.WindowsPlayer)
      this.isWindows = true;
    this.patchView = _patchView;
    this.patchFinshAction = _finish;
    this.currentState = PatchLogic.GameStartState.LogoShow;
    this.patchView.Init();
    this.InitChannelNun();
    this.UpLoadTracking(PatchLogic.TrackingType.RECORD_TYPE_GAME_START);
  }

  public void GameError() => this.patchView.ShowErrorDialog(true, "CsTip_GameError");

  public void OnUpdate()
  {
    if (this.oldState == this.currentState)
      return;
    this.oldState = this.currentState;
    if (this.currentState == PatchLogic.GameStartState.LogoShow)
      this.EnterLogoShow();
    else if (this.currentState == PatchLogic.GameStartState.PlatformDiff)
      this.EnterPlatformDiff();
    else if (this.currentState == PatchLogic.GameStartState.CheckVersion)
      this.EnterCheckVersion();
    else if (this.currentState == PatchLogic.GameStartState.UpdateVersion)
      this.EnterUpdateVersion();
    else if (this.currentState == PatchLogic.GameStartState.CheckResources)
      this.EnterCheckResources();
    else if (this.currentState == PatchLogic.GameStartState.UpdateResources)
      this.EnterUpdateResources();
    else if (this.currentState == PatchLogic.GameStartState.InitResources)
      this.EnterInitResources();
    else if (this.currentState == PatchLogic.GameStartState.PreResource)
    {
      this.EnterPreResource();
    }
    else
    {
      if (this.currentState != PatchLogic.GameStartState.EndFinish)
        return;
      this.EnterEndFinish();
    }
  }

  private void EnterLogoShow()
  {
    this.patchView.OpenWindow((Action) (() => this.currentState = PatchLogic.GameStartState.PlatformDiff));
  }

  private void EnterPlatformDiff()
  {
    this.patchView.OpeLoading();
    this.patchView.SetProgress(0.0f, this.patchView.GetTipsText("CsTip_GameInit"), true);
    this.playMode = !APPCofing.instance.openHot ? 1 : 2;
    if (this.playMode == 0 || this.playMode == 1)
    {
      this.InitYooPackage((Action) (() => this.currentState = PatchLogic.GameStartState.PreResource), (Action) (() => this.patchView.ShowErrorDialog(false, "CsTip_ViervionInitFail", notClose: true))).Forget();
    }
    else
    {
      if (this.playMode != 2)
        return;
      this.currentState = PatchLogic.GameStartState.CheckVersion;
    }
  }

  private void EnterCheckVersion()
  {
    Debug.Log((object) Application.version);
    this.patchView.SetAppversion(Application.version, (int) APPCofing.instance.channelType, APPCofing.instance.channelReviewState);
    this.patchView.SetProgress(0.2f, this.patchView.GetTipsText("CsTip_GetViervion"), true);
    if (Application.platform == RuntimePlatform.IPhonePlayer && !APPCofing.instance.is_iosJumpCheck)
    {
      Debug.Log((object) "IOS开始审核服判断");
      this.PostWebRequest(APPCofing.instance.server_url, new JsonData()
      {
        ["version"] = ((JsonData) Application.version)
      }.ToJson(), new Action<string>(this.OnVersionStateRequestSuccess), new Action<string>(this.OnVersionStateWebRequestFailure));
    }
    else if (APPCofing.instance.channelReviewState)
    {
      Debug.Log((object) "开始审核服判断");
      ServicePointManager.DnsRefreshTimeout = 0;
      ServicePointManager.UseNagleAlgorithm = false;
      ServicePointManager.Expect100Continue = false;
      string str1 = this.ConvertVersion(Application.version);
      string str2 = APPCofing.instance.channelType.ToString().ToLower();
      if (APPCofing.instance.channelType == APPCofing.ChannelType.TapTap_PC)
        str2 = "tap";
      this.GetWebRequest($"https://{str2}v{str1}cweb.jinzhangshu.com:8183/checkstatus", new Action<string>(this.OnAndroidVersionStateRequestSuccess), new Action<string>(this.OnVersionStateWebRequestFailure));
    }
    else
      this.StartCheckVersion();
  }

  private string ConvertVersion(string version)
  {
    return string.Join("", ((IEnumerable<string>) version.Split('.', StringSplitOptions.None)).Select<string, string>((Func<string, string>) (p => int.Parse(p).ToString("D2"))));
  }

  private void OnVersionStateRequestSuccess(string str)
  {
    JsonData jsonData = JsonMapper.ToObject(str);
    if (jsonData == null)
    {
      this.patchView.ShowErrorDialog(false, "CsTip_GetServerViervionFail", new Action(this.EnterCheckVersion));
    }
    else
    {
      this.is_prod = (bool) jsonData["is_prod"];
      this.prod_version = (string) jsonData["version"];
      string appURL = "";
      appURL = !jsonData.Keys.Contains("ios_url") ? APPCofing.instance.iosJump_url : (string) jsonData["ios_url"];
      if (this.is_prod)
      {
        if (this.IsChangApp(Application.version, this.prod_version))
        {
          Debug.Log((object) "强制更新游戏");
          this.patchView.ShowErrorDialog(false, "CsTip_ReadViervionGoto", (Action) (() => SDKManager.OpenURL(appURL)), true);
          return;
        }
        APPCofing.instance.is_prod = this.is_prod;
        APPCofing.instance.hotUrl = !jsonData.Keys.Contains("release_url") ? APPCofing.instance.iosOfficial_url : (string) jsonData["release_url"];
      }
      this.StartCheckVersion();
    }
  }

  private void OnAndroidVersionStateRequestSuccess(string str)
  {
    JsonData jsonData1 = JsonMapper.ToObject(str);
    if (jsonData1 == null)
    {
      this.patchView.ShowErrorDialog(false, "CsTip_GetServerViervionFail", new Action(this.EnterCheckVersion));
    }
    else
    {
      bool flag;
      if (jsonData1.Keys.Contains("IsReview"))
      {
        JsonData jsonData2 = jsonData1["IsReview"];
        if (jsonData2.IsBoolean)
          flag = (bool) jsonData2;
        else if (jsonData2.IsString)
        {
          bool result;
          if (bool.TryParse((string) jsonData2, out result))
          {
            flag = result;
          }
          else
          {
            flag = false;
            Debug.LogWarning((object) "IsReview 字段的字符串值无法解析为布尔值，使用默认值 false");
          }
        }
        else
        {
          flag = false;
          Debug.LogWarning((object) "IsReview 字段类型不支持，使用默认值 false");
        }
      }
      else
      {
        flag = false;
        Debug.LogWarning((object) "JSON 中缺少 IsReview 字段，使用默认值 false");
      }
      APPCofing.instance.isReview = flag;
      this.StartCheckVersion();
    }
  }

  private void OnVersionStateWebRequestFailure(string str)
  {
    Debug.Log((object) $"Check version failure, error message is '{str}'.");
    this.patchView.ShowErrorDialog(false, "CsTip_GetServerViervionFail", new Action(this.EnterCheckVersion));
  }

  private void StartCheckVersion()
  {
    string url = $"{APPCofing.instance.hotUrl}/{this.GetChannelPath()}/{this.GetPlatformPath()}/Version.txt";
    Debug.Log((object) ("versionUrl:" + url));
    this.GetWebRequest(url, new Action<string>(this.OnVersionWebRequestSuccess), new Action<string>(this.OnVersionWebRequestFailure));
  }

  private void OnVersionWebRequestSuccess(string str)
  {
    JsonData jsonData1 = JsonMapper.ToObject(str);
    if (jsonData1 == null)
    {
      this.patchView.ShowErrorDialog(true, "CsTip_ReadViervionFail");
    }
    else
    {
      JsonData jsonData2 = jsonData1["LatestGameVersion"];
      JsonData jsonData3 = jsonData1["InternalGameVersion"];
      this.packageVersion = $"{jsonData2?.ToString()}.{jsonData3?.ToString()}";
      Debug.Log((object) ("使用资源版本号 : " + this.packageVersion));
      this.InitPackageVersion($"{APPCofing.instance.hotUrl}/{this.GetChannelPath()}/{this.GetPlatformPath()}/{jsonData2}.{jsonData3}");
    }
  }

  private bool IsChangApp(string local, string remote)
  {
    string[] strArray1 = local.Split('.', StringSplitOptions.None);
    string[] strArray2 = remote.Split('.', StringSplitOptions.None);
    if (strArray1.Length >= 2 && strArray2.Length >= 2)
    {
      int num1 = int.Parse(strArray1[0]);
      int num2 = int.Parse(strArray1[1]);
      int num3 = int.Parse(strArray1[2]);
      int num4 = int.Parse(strArray2[0]);
      int num5 = int.Parse(strArray2[1]);
      int num6 = int.Parse(strArray2[2]);
      if (num4 > num1 || num4 == num1 && num5 > num2 || num4 == num1 && num5 == num2 && num6 > num3)
        return true;
    }
    return false;
  }

  private void OnVersionWebRequestFailure(string str)
  {
    Debug.Log((object) $"Check version failure, error message is '{str}'.");
    this.patchView.ShowErrorDialog(false, "CsTip_GetViervionFail", new Action(this.EnterCheckVersion));
  }

  private void InitPackageVersion(string hotUrlPath)
  {
    this.InitYooPackage((Action) (() => this.currentState = PatchLogic.GameStartState.UpdateVersion), (Action) (() => this.patchView.ShowErrorDialog(false, "CsTip_ViervionInitFail", notClose: true)), hotUrlPath).Forget();
  }

  private void EnterUpdateVersion()
  {
    this.patchView.SetProgress(0.4f, this.patchView.GetTipsText("CsTip_CheckManifest"), true);
    this.UpdatePackageManifest().Forget();
  }

  private async UniTask UpdatePackageManifest()
  {
    Debug.Log((object) "开始获取资源清单");
    UpdatePackageManifestOperation operation = YooAssets.TryGetPackage(this.PackageName).UpdatePackageManifestAsync(this.packageVersion);
    await (IEnumerator) operation;
    if (operation.Status == EOperationStatus.Succeed)
    {
      Debug.Log((object) "获取资源清单成功");
      operation.SavePackageVersion();
      UpdatePackageManifestOperation rawOperation = YooAssets.TryGetPackage(this.PackageRawName).UpdatePackageManifestAsync(this.packageVersion);
      await (IEnumerator) rawOperation;
      if (rawOperation.Status == EOperationStatus.Succeed)
      {
        Debug.Log((object) "获取原生资源清单成功");
        GC.Collect();
        this.currentState = PatchLogic.GameStartState.CheckResources;
      }
      else
        this.GetManifestFail();
      rawOperation = (UpdatePackageManifestOperation) null;
      operation = (UpdatePackageManifestOperation) null;
    }
    else
    {
      this.GetManifestFail();
      operation = (UpdatePackageManifestOperation) null;
    }
  }

  private void GetManifestFail()
  {
    Debug.Log((object) "获取资源清单失败");
    this.patchView.ShowErrorDialog(false, "CsTip_GetManifestFail2", (Action) (() => this.EnterUpdateVersion()));
  }

  private void EnterCheckResources()
  {
    this.patchView.SetProgress(0.6f, this.patchView.GetTipsText("CsTip_GetManifestSuccess"), true);
    int num = 10;
    int failedTryAgain1 = 3;
    int timeout1 = 300;
    ResourcePackage package1 = YooAssets.GetPackage(this.PackageName);
    ResourcePackage package2 = YooAssets.GetPackage(this.PackageRawName);
    ResourceDownloaderOperation downloaderOperation = !this.isNewHandState() ? package1.CreateResourceDownloader(num, failedTryAgain1, timeout1) : this.CreateNewHandAssetDownloader(package1, num, failedTryAgain1, timeout1);
    int downloadingMaxNumber = num;
    int failedTryAgain2 = failedTryAgain1;
    int timeout2 = timeout1;
    ResourceDownloaderOperation resourceDownloader = package2.CreateResourceDownloader(downloadingMaxNumber, failedTryAgain2, timeout2);
    if (downloaderOperation.TotalDownloadCount + resourceDownloader.TotalDownloadCount == 0)
    {
      if (this.isNewHandState())
      {
        this.CopyBakBankAndContinue().Forget();
      }
      else
      {
        Debug.Log((object) "没有文件需要下载!");
        this.currentState = PatchLogic.GameStartState.PreResource;
      }
    }
    else
    {
      Debug.Log((object) "有资源需要下载");
      this.resDownloader = new List<ResourceDownloaderOperation>()
      {
        downloaderOperation,
        resourceDownloader
      };
      this.currentState = PatchLogic.GameStartState.UpdateResources;
    }
  }

  private bool isNewHandState()
  {
    return APPCofing.instance.basePackageType == 1 && PlayerPrefs.GetInt(nameof (isNewHandState), 0) == 0;
  }

  private ResourceDownloaderOperation CreateNewHandAssetDownloader(
    ResourcePackage package,
    int downloadingMaxNum,
    int failedTryAgain,
    int timeout)
  {
    try
    {
      TextAsset textAsset = Resources.Load<TextAsset>("newHandAssetList");
      if ((UnityEngine.Object) textAsset == (UnityEngine.Object) null)
      {
        Debug.LogWarning((object) "未找到newHandAssetList.json文件");
        return (ResourceDownloaderOperation) null;
      }
      JsonData jsonData1 = JsonMapper.ToObject(textAsset.text);
      if (jsonData1 == null || !jsonData1.Keys.Contains("AssetPaths"))
      {
        Debug.LogWarning((object) "newHandAssetList.json格式错误，缺少AssetPaths字段");
        return (ResourceDownloaderOperation) null;
      }
      JsonData jsonData2 = jsonData1["AssetPaths"];
      if (jsonData2 == null || !jsonData2.IsArray)
      {
        Debug.LogWarning((object) "AssetPaths字段不是数组格式");
        return (ResourceDownloaderOperation) null;
      }
      List<AssetInfo> assetInfoList = new List<AssetInfo>();
      for (int index = 0; index < jsonData2.Count; ++index)
      {
        string location = (string) jsonData2[index];
        if (!string.IsNullOrEmpty(location))
        {
          try
          {
            AssetInfo assetInfo = package.GetAssetInfo(location);
            if (assetInfo != null)
              assetInfoList.Add(assetInfo);
            else
              Debug.LogWarning((object) ("无法找到资源: " + location));
          }
          catch (Exception ex)
          {
            Debug.LogWarning((object) $"获取资源信息失败 {location}: {ex.Message}");
          }
        }
      }
      if (assetInfoList.Count == 0)
      {
        Debug.LogWarning((object) "newHandAssetList中没有有效的资源路径");
        return (ResourceDownloaderOperation) null;
      }
      Debug.Log((object) $"从newHandAssetList中读取到 {assetInfoList.Count} 个资源");
      ResourceDownloaderOperation bundleDownloader = package.CreateBundleDownloader(assetInfoList.ToArray(), downloadingMaxNum, failedTryAgain, timeout);
      bundleDownloader.Combine((DownloaderOperation) package.CreateResourceDownloader("sync", downloadingMaxNum, failedTryAgain, timeout));
      return bundleDownloader;
    }
    catch (Exception ex)
    {
      return (ResourceDownloaderOperation) null;
    }
  }

  private void EnterUpdateResources()
  {
    this.UpLoadTracking(PatchLogic.TrackingType.ENTRY_RECORD_TYPE_GAME_IN_FIRST_DOWNLOAD);
    this.patchView.SetProgress(0.7f, this.patchView.GetTipsText("CsTip_NeedUpdateRes"));
    this.m_UpdateResourceCount = 0;
    this.m_UpdateTotalCompressedLength = 0L;
    this.oldTime = 0.0f;
    this.startTime = 0.0f;
    this.oldSize = 0L;
    this.oldSpeed = 0L;
    this.downOverNum = 0;
    this.downSuccesNum = 0;
    if (this.resDownloader != null)
    {
      for (int index = 0; index < this.resDownloader.Count; ++index)
      {
        this.m_UpdateResourceCount += this.resDownloader[index].TotalDownloadCount;
        this.m_UpdateTotalCompressedLength += this.resDownloader[index].TotalDownloadBytes;
      }
    }
    if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
      this.patchView.ShowDialog(new UpdateDialogWindowData()
      {
        title = this.patchView.GetTipsText("CsTip_UseMobileNetwork"),
        content = string.Format(this.patchView.GetTipsText("CsTip_newSizeTips"), (object) this.GetByteLengthString(this.m_UpdateTotalCompressedLength)),
        confirmBtnData = {
          text = this.patchView.GetTipsText("CsTip_Dow"),
          action = (Action) (() => this.StartUpdateResources((object) null))
        },
        cancelBtnData = {
          text = this.patchView.GetTipsText("CsTip_Quit"),
          action = (Action) (() => Application.Quit())
        }
      });
    else
      this.patchView.ShowDialog(new UpdateDialogWindowData()
      {
        title = this.patchView.GetTipsText("CsTip_NewDowTips"),
        content = string.Format(this.patchView.GetTipsText("CsTip_NewSizeTips2"), (object) this.GetByteLengthString(this.m_UpdateTotalCompressedLength)),
        confirmBtnData = {
          text = this.patchView.GetTipsText("CsTip_Dow"),
          action = (Action) (() => this.StartUpdateResources((object) null))
        }
      });
  }

  private void StartUpdateResources(object userData)
  {
    this.oldTime = Time.time;
    this.startTime = Time.time;
    Debug.Log((object) "Start update resources...");
    if (this.resDownloader != null)
    {
      for (int index = 0; index < this.resDownloader.Count; ++index)
      {
        this.resDownloader[index].OnDownloadOverCallback = new DownloaderOperation.OnDownloadOver(this.DownladOverCallback);
        this.resDownloader[index].OnDownloadProgressCallback = new DownloaderOperation.OnDownloadProgress(this.ProgressCallback);
        this.resDownloader[index].BeginDownload();
      }
    }
    this.UpdateProgress();
  }

  public void DownladOverCallback(bool isSucceed)
  {
    Debug.Log((object) ("包下载完成:" + isSucceed.ToString()));
    ++this.downOverNum;
    if (isSucceed)
      ++this.downSuccesNum;
    if (this.downOverNum < this.resDownloader.Count)
      return;
    if (this.downSuccesNum == this.downOverNum)
    {
      this.currentState = PatchLogic.GameStartState.InitResources;
      this.UpLoadTracking(PatchLogic.TrackingType.RECORD_TYPE_GAME_IN_FIRST_DOWNLOADED);
    }
    else
      this.patchView.ShowErrorDialog(false, "CsTip_DowResFail", (Action) (() => this.currentState = PatchLogic.GameStartState.CheckResources));
  }

  public void UpdateProgress()
  {
    this.ProgressCallback(this.m_UpdateResourceCount, 0, this.m_UpdateTotalCompressedLength, 0L);
  }

  public void ProgressCallback(
    int totalDownloadCount,
    int currentDownloadCount,
    long totalDownloadSizeBytes,
    long currentDownloadSizeBytes)
  {
    int num1 = 0;
    int num2 = 0;
    long byteLength1 = 0;
    long byteLength2 = 0;
    for (int index = 0; index < this.resDownloader.Count; ++index)
    {
      num1 += this.resDownloader[index].TotalDownloadCount;
      num2 += this.resDownloader[index].CurrentDownloadCount;
      byteLength1 += this.resDownloader[index].TotalDownloadBytes;
      byteLength2 += this.resDownloader[index].CurrentDownloadBytes;
    }
    if ((double) Time.time - (double) this.startTime < 1.0)
    {
      this.oldSpeed = 0L;
    }
    else
    {
      long num3 = (long) ((double) Time.time - (double) this.oldTime);
      if (num3 > 1L)
      {
        this.oldSpeed = (byteLength2 - this.oldSize) / num3;
        this.oldTime = Time.time;
        this.oldSize = byteLength2;
      }
    }
    float progress = (float) byteLength2 / (float) byteLength1;
    string desc = $"{num2.ToString()}/{num1.ToString()}, {this.GetByteLengthString(byteLength2)}/{this.GetByteLengthString(byteLength1)}, {progress:P0}, {this.GetByteLengthString(this.oldSpeed)}/s";
    this.patchView.SetProgress(progress, desc);
  }

  private void EnterInitResources() => this.InitResources();

  private async void InitResources()
  {
    GC.Collect();
    this.patchView.SetProgress(0.8f, this.patchView.GetTipsText("CsTip_StartUnzipRes"), true);
    await this.CopyBakBank();
    UniTask<int> uniTask = UniTask.DelayFrame(1);
    int num1 = await uniTask;
    ResourcePackage rawPackage = YooAssets.GetPackage(this.PackageRawName);
    this.patchView.SetProgress(0.8f, this.patchView.GetTipsText("CsTip_StartClearRes"), true);
    uniTask = UniTask.DelayFrame(1);
    int num2 = await uniTask;
    Debug.Log((object) "开启清理无用资源.");
    await rawPackage.ClearUnusedCacheFilesAsync().Task;
    Debug.Log((object) "原生资源清理完成.");
    await YooAssets.GetPackage(this.PackageName).ClearUnusedCacheFilesAsync().Task;
    Debug.Log((object) "所有资源清理完成.");
    GC.Collect();
    uniTask = UniTask.DelayFrame(1);
    int num3 = await uniTask;
    await this.LoadShadervariants();
    GC.Collect();
    this.currentState = PatchLogic.GameStartState.PreResource;
    rawPackage = (ResourcePackage) null;
  }

  private async UniTask CopyBakBankAndContinue()
  {
    await this.CopyBakBank();
    this.currentState = PatchLogic.GameStartState.PreResource;
  }

  private async UniTask CopyBakBank()
  {
    UniTask<int> uniTask = UniTask.DelayFrame(1);
    int num1 = await uniTask;
    ResourcePackage rawPackage = YooAssets.GetPackage(this.PackageRawName);
    int filesPerFrame = 10;
    int num2 = 0;
    string savePath = Application.persistentDataPath;
    if (this.isWindows)
      savePath = Application.dataPath;
    AssetInfo[] infos = rawPackage.GetAssetInfos("AudioBnk");
    Debug.Log((object) "开始copy原生资源到沙盒目录");
    int num3 = infos.Length;
    Debug.Log((object) ("原生文件数量" + num3.ToString()));
    string startStr = "GeneratedSoundBanks";
    for (int i = 0; i < infos.Length; num3 = i++)
    {
      RawFileHandle rawFileHandle = rawPackage.LoadRawFileSync(infos[i]);
      string rawFilePath = rawFileHandle.GetRawFilePath();
      string assetPath = infos[i].AssetPath;
      int startIndex = assetPath.IndexOf(startStr, StringComparison.OrdinalIgnoreCase);
      if (startIndex != -1)
      {
        string str = $"{savePath}/{assetPath.Substring(startIndex)}";
        string directoryName = Path.GetDirectoryName(str);
        if (!Directory.Exists(directoryName))
          Directory.CreateDirectory(directoryName);
        if (!string.IsNullOrEmpty(rawFilePath) && System.IO.File.Exists(rawFilePath))
          System.IO.File.Copy(rawFilePath, str, true);
        else
          continue;
      }
      rawFileHandle.Release();
      if (this.isWindows)
      {
        float progress = (float) Math.Round((double) i / (double) infos.Length, 2);
        this.patchView.SetProgress(progress, string.Format(this.patchView.GetTipsText("CsTip_ProcessUnzipRes"), (object) $"{(ValueType) (float) ((double) progress * 100.0)}%"));
        ++num2;
        if (num2 >= filesPerFrame)
        {
          uniTask = UniTask.DelayFrame(1);
          int num4 = await uniTask;
          num2 = 0;
        }
      }
    }
    rawPackage.UnloadUnusedAssets();
    Debug.Log((object) "Init resources complete.");
    uniTask = UniTask.DelayFrame(1);
    int num5 = await uniTask;
    rawPackage = (ResourcePackage) null;
    savePath = (string) null;
    infos = (AssetInfo[]) null;
    startStr = (string) null;
  }

  private void CopyFileInChunks(string sourceFilePath, string destFilePath, int bufferSize = 8192 /*0x2000*/)
  {
    try
    {
      using (FileStream fileStream1 = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read))
      {
        using (FileStream fileStream2 = new FileStream(destFilePath, FileMode.Create, FileAccess.Write))
        {
          byte[] buffer = new byte[bufferSize];
          int count;
          while ((count = fileStream1.Read(buffer, 0, buffer.Length)) > 0)
            fileStream2.Write(buffer, 0, count);
        }
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("移动音效失败" + ex.Message));
    }
  }

  protected async UniTask LoadShadervariants()
  {
    string ShaderVariantPath = "Assets/ABResources/Base/Shader/ShaderVariant/";
    int num1 = 300;
    int hasMaxNum = 0;
    for (int index = 0; index < num1 && YooAssets.CheckLocationValid($"{ShaderVariantPath}ShaderVariantCollection_{index}.shadervariants"); ++index)
      hasMaxNum = index;
    int finishCount = 0;
    this.patchView.SetProgress(0.0f, this.patchView.GetTipsText("CsTip_StartCVS"));
    for (int i = 0; i < hasMaxNum + 1; ++i)
    {
      AssetHandle assetHandle = YooAssets.LoadAssetSync<ShaderVariantCollection>($"{ShaderVariantPath}ShaderVariantCollection_{i}.shadervariants");
      if (assetHandle.Status == EOperationStatus.Succeed)
      {
        ShaderVariantCollection assetObject = assetHandle.AssetObject as ShaderVariantCollection;
        if ((bool) (UnityEngine.Object) assetObject)
        {
          assetObject.WarmUp();
          assetHandle.Release();
          ++finishCount;
          float progress = (float) Math.Round((double) finishCount / (double) hasMaxNum, 2);
          this.patchView.SetProgress(progress, string.Format(this.patchView.GetTipsText("CsTip_ProcessCVS"), (object) $"{(ValueType) (float) ((double) progress * 100.0)}%"));
          int num2 = await UniTask.DelayFrame(1);
        }
        else
          break;
      }
    }
    this.patchView.SetProgress(1f, this.patchView.GetTipsText("CsTip_FinishCVS"));
    this.patchView.HideProgress();
    ShaderVariantPath = (string) null;
  }

  private void EnterPreResource()
  {
    if (YooAssets.TryGetPackage(this.PackageRawName) != null)
      YooAssets.DestroyPackage(this.PackageRawName);
    this.LoadDll();
  }

  private async void LoadDll()
  {
    this.patchView.SetProgress(0.9f, this.patchView.GetTipsText("CsTip_PreResource"), true);
    UniTask<int> uniTask = UniTask.DelayFrame(1);
    int num1 = await uniTask;
    Debug.Log((object) ("openHot:" + APPCofing.instance.openHot.ToString()));
    Debug.Log((object) ("closeHotlDll:" + APPCofing.instance.closeHotlDll.ToString()));
    if (APPCofing.instance.openHot && !APPCofing.instance.closeHotlDll)
    {
      int filesPerFrame = 10;
      int num2 = 0;
      HomologousImageMode mode = HomologousImageMode.SuperSet;
      ResourcePackage package = YooAssets.GetPackage("intothevoid");
      AssetInfo[] infos = package.GetAssetInfos("AOTAssemblies");
      Debug.Log((object) ("AOTAssemblies:" + infos.Length.ToString()));
      for (int i = 0; i < infos.Length; ++i)
      {
        AssetHandle assetHandle = package.LoadAssetSync<TextAsset>(infos[i].AssetPath);
        if (assetHandle.IsDone && assetHandle.AssetObject != (UnityEngine.Object) null)
        {
          TextAsset assetObject = assetHandle.AssetObject as TextAsset;
          try
          {
            int num3 = (int) RuntimeApi.LoadMetadataForAOTAssembly(assetObject.bytes, mode);
          }
          catch (Exception ex)
          {
            Debug.LogError((object) ex.Message);
          }
          assetHandle.Release();
        }
        ++num2;
        if (num2 >= filesPerFrame)
        {
          uniTask = UniTask.DelayFrame(1);
          int num4 = await uniTask;
          num2 = 0;
        }
      }
      this.patchView.SetProgress(0.9f, this.patchView.GetTipsText("CsTip_PreLoadDll"), true);
      uniTask = UniTask.DelayFrame(1);
      int num5 = await uniTask;
      if (APPCofing.instance.useLocalHotlDll)
      {
        this.DownlocalDll();
        return;
      }
      for (int index = 0; index < this.hotDlls.Count; ++index)
      {
        AssetHandle assetHandle = package.LoadAssetSync<TextAsset>(this.hotDlls[index]);
        if (assetHandle.IsDone && assetHandle.AssetObject != (UnityEngine.Object) null)
        {
          TextAsset assetObject = assetHandle.AssetObject as TextAsset;
          try
          {
            Assembly.Load(assetObject.bytes);
            Debug.Log((object) ("LoadHotUpdateAssemblies:" + this.hotDlls[index]));
          }
          catch (Exception ex)
          {
            Debug.LogError((object) ex.Message);
          }
          assetHandle.Release();
        }
      }
      package = (ResourcePackage) null;
      infos = (AssetInfo[]) null;
    }
    else
      Debug.Log((object) "不加载热更代码");
    this.currentState = PatchLogic.GameStartState.EndFinish;
  }

  private void DownlocalDll()
  {
    List<string> stringList = new List<string>();
    for (int index = 0; index < this.hotDlls.Count; ++index)
      stringList.Add(Path.GetFileName(this.hotDlls[index]));
    string localDllUrl = APPCofing.instance.localDllUrl;
    int allLength = stringList.Count;
    int allLoadSize = 0;
    for (int index = 0; index < stringList.Count; ++index)
    {
      string currentDll = stringList[index];
      UnityWebRequest request = UnityWebRequest.Get(localDllUrl + currentDll);
      request.SendWebRequest().completed += (Action<AsyncOperation>) (operation =>
      {
        if (request.result == UnityWebRequest.Result.Success)
        {
          Assembly.Load(request.downloadHandler.data);
          Debug.Log((object) $"加载本地代码:{currentDll}成功");
        }
        else
          Debug.LogError((object) $"加载本地代码:{currentDll}失败");
        request.Dispose();
        ++allLoadSize;
        if (allLoadSize < allLength)
          return;
        Debug.Log((object) "所有本地代码加载完成");
        this.currentState = PatchLogic.GameStartState.EndFinish;
      });
    }
  }

  private void EnterEndFinish() => this.LoadGame();

  private async void LoadGame()
  {
    this.patchView.SetProgress(1f, this.patchView.GetTipsText("CsTip_InitGame"), true);
    int num = await UniTask.DelayFrame(1);
    Action patchFinshAction = this.patchFinshAction;
    if (patchFinshAction == null)
      return;
    patchFinshAction();
  }

  private string GetChannelPath()
  {
    if (APPCofing.instance.isReview)
      return "Review";
    return APPCofing.instance.channelType != APPCofing.ChannelType.Developer ? APPCofing.ChannelType.Official.ToString() : APPCofing.instance.channelType.ToString();
  }

  private string GetPlatformPath()
  {
    switch (Application.platform)
    {
      case RuntimePlatform.OSXEditor:
      case RuntimePlatform.OSXPlayer:
        return "MacOS";
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.WindowsEditor:
        return "Windows";
      case RuntimePlatform.IPhonePlayer:
        return "IOS";
      case RuntimePlatform.Android:
        return "Android";
      default:
        Debug.LogError((object) ("not supported:" + Application.platform.ToString()));
        return string.Empty;
    }
  }

  private void GetWebRequest(string url, Action<string> succeedCB, Action<string> faidCB)
  {
    UnityWebRequest request = UnityWebRequest.Get(url);
    request.SendWebRequest().completed += (Action<AsyncOperation>) (operation =>
    {
      if (request.result == UnityWebRequest.Result.Success)
      {
        Debug.Log((object) $"Get:{url}__{request.downloadHandler.text}");
        Action<string> action = succeedCB;
        if (action != null)
          action(request.downloadHandler.text);
      }
      else
      {
        Action<string> action = faidCB;
        if (action != null)
          action(request.error);
      }
      request.Dispose();
    });
  }

  private void PostWebRequest(
    string url,
    string jsonData,
    Action<string> succeedCB,
    Action<string> faidCB)
  {
    UnityWebRequest request = new UnityWebRequest(url, "POST");
    byte[] bytes = Encoding.UTF8.GetBytes(jsonData);
    request.uploadHandler = (UploadHandler) new UploadHandlerRaw(bytes);
    request.downloadHandler = (DownloadHandler) new DownloadHandlerBuffer();
    request.SetRequestHeader("Content-Type", "application/json");
    request.SendWebRequest().completed += (Action<AsyncOperation>) (operation =>
    {
      if (request.result == UnityWebRequest.Result.Success)
      {
        Debug.Log((object) $"POST:{url}__{jsonData}__{request.downloadHandler.text}");
        Action<string> action = succeedCB;
        if (action != null)
          action(request.downloadHandler.text);
      }
      else
      {
        Action<string> action = faidCB;
        if (action != null)
          action(request.error);
      }
      request.Dispose();
    });
  }

  public async UniTask InitYooPackage(Action finishCb = null, Action failCb = null, string hotUrl = "")
  {
    Debug.Log((object) "初始化YooAssets");
    YooAssets.Initialize();
    Debug.Log((object) "初始化YooAssets完成");
    ResourcePackage package = YooAssets.TryGetPackage(this.PackageName) ?? YooAssets.CreatePackage(this.PackageName);
    if (package != null)
      YooAssets.SetDefaultPackage(package);
    ResourcePackage rawPackage = (ResourcePackage) null;
    rawPackage = YooAssets.TryGetPackage(this.PackageRawName) ?? YooAssets.CreatePackage(this.PackageRawName);
    InitializationOperation initializationOperation;
    InitializationOperation initializationRawOperation;
    if (package != null && rawPackage != null)
    {
      if (this.playMode == 0)
      {
        Action action = finishCb;
        if (action == null)
        {
          rawPackage = (ResourcePackage) null;
        }
        else
        {
          action();
          rawPackage = (ResourcePackage) null;
        }
      }
      else if (this.playMode == 1)
      {
        OfflinePlayModeParameters createParameters = new OfflinePlayModeParameters();
        createParameters.DecryptionServices = (IDecryptionServices) new FileStreamDecryption();
        initializationOperation = package.InitializeAsync((InitializeParameters) createParameters);
        UniTask uniTask = initializationOperation.ToUniTask();
        await uniTask;
        if (initializationOperation.Status != EOperationStatus.Succeed)
        {
          Debug.Log((object) "默认包初始化失败");
          Action action = finishCb;
          if (action != null)
            action();
        }
        else
        {
          initializationRawOperation = rawPackage.InitializeAsync((InitializeParameters) createParameters);
          uniTask = initializationRawOperation.ToUniTask();
          await uniTask;
          if (initializationRawOperation.Status != EOperationStatus.Succeed)
          {
            Debug.Log((object) "原生包初始化失败");
            Action action = finishCb;
            if (action != null)
              action();
          }
          else
          {
            Debug.Log((object) ("Init resource package version : " + initializationRawOperation.PackageVersion));
            Action action = finishCb;
            if (action != null)
              action();
          }
          initializationRawOperation = (InitializationOperation) null;
        }
        createParameters = (OfflinePlayModeParameters) null;
        initializationOperation = (InitializationOperation) null;
        rawPackage = (ResourcePackage) null;
      }
      else if (this.playMode != 2)
      {
        rawPackage = (ResourcePackage) null;
      }
      else
      {
        Debug.Log((object) "资源包开始初始化");
        string defaultHostServer = hotUrl;
        string fallbackHostServer = defaultHostServer;
        HostPlayModeParameters parameters1 = new HostPlayModeParameters();
        parameters1.DecryptionServices = (IDecryptionServices) new FileStreamDecryption();
        parameters1.BuildinQueryServices = (IBuildinQueryServices) new GameQueryServices();
        parameters1.RemoteServices = (IRemoteServices) new RemoteServices(defaultHostServer, fallbackHostServer);
        initializationOperation = package.InitializeAsync((InitializeParameters) parameters1);
        await (IEnumerator) initializationOperation;
        if (initializationOperation.Status == EOperationStatus.Succeed)
        {
          Debug.Log((object) "资源包初始化成功！");
          HostPlayModeParameters parameters2 = new HostPlayModeParameters();
          parameters2.DecryptionServices = (IDecryptionServices) new FileStreamDecryption();
          parameters2.BuildinQueryServices = (IBuildinQueryServices) new GameQueryServices();
          parameters2.RemoteServices = (IRemoteServices) new RemoteServices(defaultHostServer, fallbackHostServer);
          parameters2.CacheFileAppendExtension = true;
          initializationRawOperation = rawPackage.InitializeAsync((InitializeParameters) parameters2);
          await (IEnumerator) initializationRawOperation;
          if (initializationRawOperation.Status == EOperationStatus.Succeed)
          {
            Debug.Log((object) "原生包初始化成功！");
            Action action = finishCb;
            if (action != null)
              action();
          }
          else
          {
            Debug.Log((object) "原生初始化失败！");
            Action action = failCb;
            if (action != null)
              action();
          }
          initializationRawOperation = (InitializationOperation) null;
        }
        else
        {
          Debug.Log((object) "资源包初始化失败！");
          Action action = failCb;
          if (action != null)
            action();
        }
        defaultHostServer = (string) null;
        fallbackHostServer = (string) null;
        initializationOperation = (InitializationOperation) null;
        rawPackage = (ResourcePackage) null;
      }
    }
    else
    {
      Debug.LogError((object) "资源包初始化失败");
      Action action = failCb;
      if (action == null)
      {
        rawPackage = (ResourcePackage) null;
      }
      else
      {
        action();
        rawPackage = (ResourcePackage) null;
      }
    }
  }

  private string GetByteLengthString(long byteLength)
  {
    if (byteLength < 1024L /*0x0400*/)
      return $"{(ValueType) 0.0f} KB";
    if (byteLength < 1048576L /*0x100000*/)
      return $"{(ValueType) (float) ((double) byteLength / 1024.0):F2} KB";
    if (byteLength < 1073741824L /*0x40000000*/)
      return $"{(ValueType) (float) ((double) byteLength / 1048576.0):F2} MB";
    if (byteLength < 1099511627776L /*0x010000000000*/)
      return $"{(ValueType) (float) ((double) byteLength / 1073741824.0):F2} GB";
    if (byteLength < 1125899906842624L /*0x04000000000000*/)
      return $"{(ValueType) (float) ((double) byteLength / 1099511627776.0):F2} TB";
    return byteLength < 1152921504606846976L /*0x1000000000000000*/ ? $"{(ValueType) (float) ((double) byteLength / 1.12589990684262E+15):F2} PB" : $"{(ValueType) (float) ((double) byteLength / 1.15292150460685E+18):F2} EB";
  }

  private void UpLoadTracking(PatchLogic.TrackingType trackingType)
  {
    if (APPCofing.instance.debug || APPCofing.instance.netType != APPCofing.NetType.IOS送审服 && APPCofing.instance.netType != APPCofing.NetType.渠道审核服 && APPCofing.instance.netType != APPCofing.NetType.公测正式服)
      return;
    PatchLogic.RecordType recordType = PatchLogic.RecordType.None;
    switch (trackingType)
    {
      case PatchLogic.TrackingType.RECORD_TYPE_GAME_START:
        recordType = Application.platform != RuntimePlatform.WindowsPlayer ? PatchLogic.RecordType.RECORD_TYPE_APP_START : PatchLogic.RecordType.RECORD_TYPE_PC_GAME_START;
        break;
      case PatchLogic.TrackingType.ENTRY_RECORD_TYPE_GAME_IN_FIRST_DOWNLOAD:
        PatchLogic.TrackingType trackingType1 = PatchLogic.TrackingType.ENTRY_RECORD_TYPE_GAME_IN_FIRST_DOWNLOAD;
        if (PlayerPrefs.GetInt(trackingType1.ToString(), 0) == 1)
          return;
        trackingType1 = PatchLogic.TrackingType.ENTRY_RECORD_TYPE_GAME_IN_FIRST_DOWNLOAD;
        PlayerPrefs.SetInt(trackingType1.ToString(), 1);
        recordType = Application.platform != RuntimePlatform.WindowsPlayer ? PatchLogic.RecordType.RECORD_TYPE_APP_GAME_IN_FIRST_DOWNLOAD : PatchLogic.RecordType.ENTRY_RECORD_TYPE_PC_GAME_IN_FIRST_DOWNLOAD;
        break;
      case PatchLogic.TrackingType.RECORD_TYPE_GAME_IN_FIRST_DOWNLOADED:
        PatchLogic.TrackingType trackingType2 = PatchLogic.TrackingType.RECORD_TYPE_GAME_IN_FIRST_DOWNLOADED;
        if (PlayerPrefs.GetInt(trackingType2.ToString(), 0) == 1)
          return;
        trackingType2 = PatchLogic.TrackingType.RECORD_TYPE_GAME_IN_FIRST_DOWNLOADED;
        PlayerPrefs.SetInt(trackingType2.ToString(), 1);
        recordType = Application.platform != RuntimePlatform.WindowsPlayer ? PatchLogic.RecordType.RECORD_TYPE_APP_GAME_IN_FIRST_DOWNLOADED : PatchLogic.RecordType.RECORD_TYPE_PC_GAME_IN_FIRST_DOWNLOADED;
        break;
    }
    if (recordType == PatchLogic.RecordType.None)
      return;
    this.PostWebRequest("https://cweb.jinzhangshu.com/ReportClientDownload", new JsonData()
    {
      ["device_id"] = ((JsonData) SystemInfo.deviceUniqueIdentifier.ToString()),
      ["record_type"] = ((JsonData) (int) recordType),
      ["app_channel"] = ((JsonData) this.appChannelNum)
    }.ToJson(), (Action<string>) null, (Action<string>) null);
  }

  public void InitChannelNun()
  {
    this.appChannelNum = (int) APPCofing.instance.channelType;
    if (Application.platform != RuntimePlatform.WindowsPlayer)
      return;
    try
    {
      string path = Path.Combine(Application.streamingAssetsPath, "config.json");
      if (!System.IO.File.Exists(path))
        return;
      string json = System.IO.File.ReadAllText(path);
      if (string.IsNullOrWhiteSpace(json))
        return;
      JObject jobject = JObject.Parse(json);
      if (jobject["channel"] == null)
        return;
      int num = (int) jobject["channel"];
      if (num == 0)
        num = 2;
      this.appChannelNum = num;
    }
    catch (Exception ex)
    {
    }
  }

  private enum GameStartState
  {
    Default,
    LogoShow,
    PlatformDiff,
    CheckVersion,
    UpdateVersion,
    CheckResources,
    UpdateResources,
    InitResources,
    PreResource,
    EndFinish,
  }

  private enum TrackingType
  {
    RECORD_TYPE_GAME_START = 1,
    ENTRY_RECORD_TYPE_GAME_IN_FIRST_DOWNLOAD = 2,
    RECORD_TYPE_GAME_IN_FIRST_DOWNLOADED = 3,
  }

  private enum RecordType
  {
    None = 0,
    RECORD_TYPE_PC_GAME_START = 3,
    ENTRY_RECORD_TYPE_PC_GAME_IN_FIRST_DOWNLOAD = 4,
    RECORD_TYPE_PC_GAME_IN_FIRST_DOWNLOADED = 5,
    RECORD_TYPE_APP_START = 6,
    RECORD_TYPE_APP_GAME_IN_FIRST_DOWNLOAD = 7,
    RECORD_TYPE_APP_GAME_IN_FIRST_DOWNLOADED = 8,
  }
}
