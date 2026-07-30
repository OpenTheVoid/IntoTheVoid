// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultLoadResourceAgentHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.FileSystem;
using GameFramework.Resource;
using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultLoadResourceAgentHelper : LoadResourceAgentHelperBase, IDisposable
{
  private string m_FileFullPath;
  private string m_FileName;
  private string m_BytesFullPath;
  private string m_AssetName;
  private float m_LastProgress;
  private bool m_Disposed;
  private UnityWebRequest m_UnityWebRequest;
  private AssetBundleCreateRequest m_FileAssetBundleCreateRequest;
  private AssetBundleCreateRequest m_BytesAssetBundleCreateRequest;
  private AssetBundleRequest m_AssetBundleRequest;
  private AsyncOperation m_AsyncOperation;
  private EventHandler<LoadResourceAgentHelperUpdateEventArgs> m_LoadResourceAgentHelperUpdateEventHandler;
  private EventHandler<LoadResourceAgentHelperReadFileCompleteEventArgs> m_LoadResourceAgentHelperReadFileCompleteEventHandler;
  private EventHandler<LoadResourceAgentHelperReadBytesCompleteEventArgs> m_LoadResourceAgentHelperReadBytesCompleteEventHandler;
  private EventHandler<LoadResourceAgentHelperParseBytesCompleteEventArgs> m_LoadResourceAgentHelperParseBytesCompleteEventHandler;
  private EventHandler<LoadResourceAgentHelperLoadCompleteEventArgs> m_LoadResourceAgentHelperLoadCompleteEventHandler;
  private EventHandler<LoadResourceAgentHelperErrorEventArgs> m_LoadResourceAgentHelperErrorEventHandler;

  public override event EventHandler<LoadResourceAgentHelperUpdateEventArgs> LoadResourceAgentHelperUpdate
  {
    add => this.m_LoadResourceAgentHelperUpdateEventHandler += value;
    remove => this.m_LoadResourceAgentHelperUpdateEventHandler -= value;
  }

  public override event EventHandler<LoadResourceAgentHelperReadFileCompleteEventArgs> LoadResourceAgentHelperReadFileComplete
  {
    add => this.m_LoadResourceAgentHelperReadFileCompleteEventHandler += value;
    remove => this.m_LoadResourceAgentHelperReadFileCompleteEventHandler -= value;
  }

  public override event EventHandler<LoadResourceAgentHelperReadBytesCompleteEventArgs> LoadResourceAgentHelperReadBytesComplete
  {
    add => this.m_LoadResourceAgentHelperReadBytesCompleteEventHandler += value;
    remove => this.m_LoadResourceAgentHelperReadBytesCompleteEventHandler -= value;
  }

  public override event EventHandler<LoadResourceAgentHelperParseBytesCompleteEventArgs> LoadResourceAgentHelperParseBytesComplete
  {
    add => this.m_LoadResourceAgentHelperParseBytesCompleteEventHandler += value;
    remove => this.m_LoadResourceAgentHelperParseBytesCompleteEventHandler -= value;
  }

  public override event EventHandler<LoadResourceAgentHelperLoadCompleteEventArgs> LoadResourceAgentHelperLoadComplete
  {
    add => this.m_LoadResourceAgentHelperLoadCompleteEventHandler += value;
    remove => this.m_LoadResourceAgentHelperLoadCompleteEventHandler -= value;
  }

  public override event EventHandler<LoadResourceAgentHelperErrorEventArgs> LoadResourceAgentHelperError
  {
    add => this.m_LoadResourceAgentHelperErrorEventHandler += value;
    remove => this.m_LoadResourceAgentHelperErrorEventHandler -= value;
  }

  public override void ReadFile(string fullPath)
  {
    if (this.m_LoadResourceAgentHelperReadFileCompleteEventHandler == null || this.m_LoadResourceAgentHelperUpdateEventHandler == null || this.m_LoadResourceAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Load resource agent helper handler is invalid.");
    }
    else
    {
      this.m_FileFullPath = fullPath;
      this.m_FileAssetBundleCreateRequest = AssetBundle.LoadFromFileAsync(fullPath);
    }
  }

  public override void ReadFile(IFileSystem fileSystem, string name)
  {
    if (this.m_LoadResourceAgentHelperReadFileCompleteEventHandler == null || this.m_LoadResourceAgentHelperUpdateEventHandler == null || this.m_LoadResourceAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Load resource agent helper handler is invalid.");
    }
    else
    {
      FileInfo fileInfo = fileSystem.GetFileInfo(name);
      this.m_FileFullPath = fileSystem.FullPath;
      this.m_FileName = name;
      this.m_FileAssetBundleCreateRequest = AssetBundle.LoadFromFileAsync(fileSystem.FullPath, 0U, (ulong) (fileInfo).Offset);
    }
  }

  public override void ReadBytes(string fullPath)
  {
    if (this.m_LoadResourceAgentHelperReadBytesCompleteEventHandler == null || this.m_LoadResourceAgentHelperUpdateEventHandler == null || this.m_LoadResourceAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Load resource agent helper handler is invalid.");
    }
    else
    {
      this.m_BytesFullPath = fullPath;
      this.m_UnityWebRequest = UnityWebRequest.Get(Utility.Path.GetRemotePath(fullPath));
      this.m_UnityWebRequest.SendWebRequest();
    }
  }

  public override void ReadBytes(IFileSystem fileSystem, string name)
  {
    if (this.m_LoadResourceAgentHelperReadBytesCompleteEventHandler == null || this.m_LoadResourceAgentHelperUpdateEventHandler == null || this.m_LoadResourceAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Load resource agent helper handler is invalid.");
    }
    else
    {
      LoadResourceAgentHelperReadBytesCompleteEventArgs e = LoadResourceAgentHelperReadBytesCompleteEventArgs.Create(fileSystem.ReadFile(name));
      this.m_LoadResourceAgentHelperReadBytesCompleteEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }

  public override void ParseBytes(byte[] bytes)
  {
    if (this.m_LoadResourceAgentHelperParseBytesCompleteEventHandler == null || this.m_LoadResourceAgentHelperUpdateEventHandler == null || this.m_LoadResourceAgentHelperErrorEventHandler == null)
      Log.Fatal("Load resource agent helper handler is invalid.");
    else
      this.m_BytesAssetBundleCreateRequest = AssetBundle.LoadFromMemoryAsync(bytes);
  }

  public override void LoadAsset(object resource, string assetName, System.Type assetType, bool isScene)
  {
    if (this.m_LoadResourceAgentHelperLoadCompleteEventHandler == null || this.m_LoadResourceAgentHelperUpdateEventHandler == null || this.m_LoadResourceAgentHelperErrorEventHandler == null)
    {
      Log.Fatal("Load resource agent helper handler is invalid.");
    }
    else
    {
      AssetBundle assetBundle = resource as AssetBundle;
      if ((UnityEngine.Object) assetBundle == (UnityEngine.Object) null)
      {
        LoadResourceAgentHelperErrorEventArgs e = LoadResourceAgentHelperErrorEventArgs.Create((LoadResourceStatus) 4, "Can not load asset bundle from loaded resource which is not an asset bundle.");
        this.m_LoadResourceAgentHelperErrorEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
      }
      else if (string.IsNullOrEmpty(assetName))
      {
        LoadResourceAgentHelperErrorEventArgs e = LoadResourceAgentHelperErrorEventArgs.Create((LoadResourceStatus) 5, "Can not load asset from asset bundle which child name is invalid.");
        this.m_LoadResourceAgentHelperErrorEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
      }
      else
      {
        this.m_AssetName = assetName;
        if (isScene)
        {
          int num1 = assetName.LastIndexOf('/');
          int num2 = assetName.LastIndexOf('.');
          if (num1 <= 0 || num2 <= 0 || num1 > num2)
          {
            LoadResourceAgentHelperErrorEventArgs e = LoadResourceAgentHelperErrorEventArgs.Create((LoadResourceStatus) 5, GameFramework.Utility.Text.Format<string>("Scene name '{0}' is invalid.", assetName));
            this.m_LoadResourceAgentHelperErrorEventHandler((object) this, e);
            ReferencePool.Release((IReference) e);
          }
          else
            this.m_AsyncOperation = SceneManager.LoadSceneAsync(assetName.Substring(num1 + 1, num2 - num1 - 1), LoadSceneMode.Additive);
        }
        else if (assetType != (System.Type) null)
          this.m_AssetBundleRequest = assetBundle.LoadAssetAsync(assetName, assetType);
        else
          this.m_AssetBundleRequest = assetBundle.LoadAssetAsync(assetName);
      }
    }
  }

  public override void Reset()
  {
    this.m_FileFullPath = (string) null;
    this.m_FileName = (string) null;
    this.m_BytesFullPath = (string) null;
    this.m_AssetName = (string) null;
    this.m_LastProgress = 0.0f;
    if (this.m_UnityWebRequest != null)
    {
      this.m_UnityWebRequest.Dispose();
      this.m_UnityWebRequest = (UnityWebRequest) null;
    }
    this.m_FileAssetBundleCreateRequest = (AssetBundleCreateRequest) null;
    this.m_BytesAssetBundleCreateRequest = (AssetBundleCreateRequest) null;
    this.m_AssetBundleRequest = (AssetBundleRequest) null;
    this.m_AsyncOperation = (AsyncOperation) null;
  }

  public void Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  protected virtual void Dispose(bool disposing)
  {
    if (this.m_Disposed)
      return;
    if (disposing && this.m_UnityWebRequest != null)
    {
      this.m_UnityWebRequest.Dispose();
      this.m_UnityWebRequest = (UnityWebRequest) null;
    }
    this.m_Disposed = true;
  }

  private void Update()
  {
    this.UpdateUnityWebRequest();
    this.UpdateFileAssetBundleCreateRequest();
    this.UpdateBytesAssetBundleCreateRequest();
    this.UpdateAssetBundleRequest();
    this.UpdateAsyncOperation();
  }

  private void UpdateUnityWebRequest()
  {
    if (this.m_UnityWebRequest == null)
      return;
    if (this.m_UnityWebRequest.isDone)
    {
      if (string.IsNullOrEmpty(this.m_UnityWebRequest.error))
      {
        LoadResourceAgentHelperReadBytesCompleteEventArgs e = LoadResourceAgentHelperReadBytesCompleteEventArgs.Create(this.m_UnityWebRequest.downloadHandler.data);
        this.m_LoadResourceAgentHelperReadBytesCompleteEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
        this.m_UnityWebRequest.Dispose();
        this.m_UnityWebRequest = (UnityWebRequest) null;
        this.m_BytesFullPath = (string) null;
        this.m_LastProgress = 0.0f;
      }
      else
      {
        LoadResourceAgentHelperErrorEventArgs e = LoadResourceAgentHelperErrorEventArgs.Create((LoadResourceStatus) 1, GameFramework.Utility.Text.Format<string, string>("Can not load asset bundle '{0}' with error message '{1}'.", this.m_BytesFullPath, this.m_UnityWebRequest.result != UnityWebRequest.Result.Success ? this.m_UnityWebRequest.error : (string) null));
        this.m_LoadResourceAgentHelperErrorEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
      }
    }
    else
    {
      if ((double) this.m_UnityWebRequest.downloadProgress == (double) this.m_LastProgress)
        return;
      this.m_LastProgress = this.m_UnityWebRequest.downloadProgress;
      LoadResourceAgentHelperUpdateEventArgs e = LoadResourceAgentHelperUpdateEventArgs.Create((LoadResourceProgress) 1, this.m_UnityWebRequest.downloadProgress);
      this.m_LoadResourceAgentHelperUpdateEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }

  private void UpdateFileAssetBundleCreateRequest()
  {
    if (this.m_FileAssetBundleCreateRequest == null)
      return;
    if (this.m_FileAssetBundleCreateRequest.isDone)
    {
      AssetBundle assetBundle = this.m_FileAssetBundleCreateRequest.assetBundle;
      if ((UnityEngine.Object) assetBundle != (UnityEngine.Object) null)
      {
        AssetBundleCreateRequest bundleCreateRequest = this.m_FileAssetBundleCreateRequest;
        LoadResourceAgentHelperReadFileCompleteEventArgs e = LoadResourceAgentHelperReadFileCompleteEventArgs.Create((object) assetBundle);
        this.m_LoadResourceAgentHelperReadFileCompleteEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
        if (this.m_FileAssetBundleCreateRequest != bundleCreateRequest)
          return;
        this.m_FileAssetBundleCreateRequest = (AssetBundleCreateRequest) null;
        this.m_LastProgress = 0.0f;
      }
      else
      {
        LoadResourceAgentHelperErrorEventArgs e = LoadResourceAgentHelperErrorEventArgs.Create((LoadResourceStatus) 1, GameFramework.Utility.Text.Format<string>("Can not load asset bundle from file '{0}' which is not a valid asset bundle.", this.m_FileName == null ? this.m_FileFullPath : GameFramework.Utility.Text.Format<string, string>("{0} | {1}", this.m_FileFullPath, this.m_FileName)));
        this.m_LoadResourceAgentHelperErrorEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
      }
    }
    else
    {
      if ((double) this.m_FileAssetBundleCreateRequest.progress == (double) this.m_LastProgress)
        return;
      this.m_LastProgress = this.m_FileAssetBundleCreateRequest.progress;
      LoadResourceAgentHelperUpdateEventArgs e = LoadResourceAgentHelperUpdateEventArgs.Create((LoadResourceProgress) 2, this.m_FileAssetBundleCreateRequest.progress);
      this.m_LoadResourceAgentHelperUpdateEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }

  private void UpdateBytesAssetBundleCreateRequest()
  {
    if (this.m_BytesAssetBundleCreateRequest == null)
      return;
    if (this.m_BytesAssetBundleCreateRequest.isDone)
    {
      AssetBundle assetBundle = this.m_BytesAssetBundleCreateRequest.assetBundle;
      if ((UnityEngine.Object) assetBundle != (UnityEngine.Object) null)
      {
        AssetBundleCreateRequest bundleCreateRequest = this.m_BytesAssetBundleCreateRequest;
        LoadResourceAgentHelperParseBytesCompleteEventArgs e = LoadResourceAgentHelperParseBytesCompleteEventArgs.Create((object) assetBundle);
        this.m_LoadResourceAgentHelperParseBytesCompleteEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
        if (this.m_BytesAssetBundleCreateRequest != bundleCreateRequest)
          return;
        this.m_BytesAssetBundleCreateRequest = (AssetBundleCreateRequest) null;
        this.m_LastProgress = 0.0f;
      }
      else
      {
        LoadResourceAgentHelperErrorEventArgs e = LoadResourceAgentHelperErrorEventArgs.Create((LoadResourceStatus) 1, "Can not load asset bundle from memory which is not a valid asset bundle.");
        this.m_LoadResourceAgentHelperErrorEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
      }
    }
    else
    {
      if ((double) this.m_BytesAssetBundleCreateRequest.progress == (double) this.m_LastProgress)
        return;
      this.m_LastProgress = this.m_BytesAssetBundleCreateRequest.progress;
      LoadResourceAgentHelperUpdateEventArgs e = LoadResourceAgentHelperUpdateEventArgs.Create((LoadResourceProgress) 2, this.m_BytesAssetBundleCreateRequest.progress);
      this.m_LoadResourceAgentHelperUpdateEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }

  private void UpdateAssetBundleRequest()
  {
    if (this.m_AssetBundleRequest == null)
      return;
    if (this.m_AssetBundleRequest.isDone)
    {
      if (this.m_AssetBundleRequest.asset != (UnityEngine.Object) null)
      {
        LoadResourceAgentHelperLoadCompleteEventArgs e = LoadResourceAgentHelperLoadCompleteEventArgs.Create((object) this.m_AssetBundleRequest.asset);
        this.m_LoadResourceAgentHelperLoadCompleteEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
        this.m_AssetName = (string) null;
        this.m_LastProgress = 0.0f;
        this.m_AssetBundleRequest = (AssetBundleRequest) null;
      }
      else
      {
        LoadResourceAgentHelperErrorEventArgs e = LoadResourceAgentHelperErrorEventArgs.Create((LoadResourceStatus) 5, GameFramework.Utility.Text.Format<string>("Can not load asset '{0}' from asset bundle which is not exist.", this.m_AssetName));
        this.m_LoadResourceAgentHelperErrorEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
      }
    }
    else
    {
      if ((double) this.m_AssetBundleRequest.progress == (double) this.m_LastProgress)
        return;
      this.m_LastProgress = this.m_AssetBundleRequest.progress;
      LoadResourceAgentHelperUpdateEventArgs e = LoadResourceAgentHelperUpdateEventArgs.Create((LoadResourceProgress) 3, this.m_AssetBundleRequest.progress);
      this.m_LoadResourceAgentHelperUpdateEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }

  private void UpdateAsyncOperation()
  {
    if (this.m_AsyncOperation == null)
      return;
    if (this.m_AsyncOperation.isDone)
    {
      if (this.m_AsyncOperation.allowSceneActivation)
      {
        LoadResourceAgentHelperLoadCompleteEventArgs e = LoadResourceAgentHelperLoadCompleteEventArgs.Create((object) new SceneAsset());
        this.m_LoadResourceAgentHelperLoadCompleteEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
        this.m_AssetName = (string) null;
        this.m_LastProgress = 0.0f;
        this.m_AsyncOperation = (AsyncOperation) null;
      }
      else
      {
        LoadResourceAgentHelperErrorEventArgs e = LoadResourceAgentHelperErrorEventArgs.Create((LoadResourceStatus) 5, GameFramework.Utility.Text.Format<string>("Can not load scene asset '{0}' from asset bundle.", this.m_AssetName));
        this.m_LoadResourceAgentHelperErrorEventHandler((object) this, e);
        ReferencePool.Release((IReference) e);
      }
    }
    else
    {
      if ((double) this.m_AsyncOperation.progress == (double) this.m_LastProgress)
        return;
      this.m_LastProgress = this.m_AsyncOperation.progress;
      LoadResourceAgentHelperUpdateEventArgs e = LoadResourceAgentHelperUpdateEventArgs.Create((LoadResourceProgress) 4, this.m_AsyncOperation.progress);
      this.m_LoadResourceAgentHelperUpdateEventHandler((object) this, e);
      ReferencePool.Release((IReference) e);
    }
  }
}
