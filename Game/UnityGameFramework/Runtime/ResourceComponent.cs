// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ResourceComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Download;
using GameFramework.Event;
using GameFramework.FileSystem;
using GameFramework.ObjectPool;
using GameFramework.Resource;
using System;
using System.Collections.Generic;
using TPSFramework;
using Unity.Mathematics;
using UnityEngine;
using YooAsset;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Resource")]
public sealed class ResourceComponent : GameFrameworkComponent
{
  private const int DefaultPriority = 0;
  private const int OneMegaBytes = 1048576 /*0x100000*/;
  private IResourceManager m_ResourceManager;
  private EventComponent m_EventComponent;
  private bool m_EditorResourceMode;
  private bool m_ForceUnloadUnusedAssets;
  private bool m_PreorderUnloadUnusedAssets;
  private bool m_PerformGCCollect;
  private AsyncOperation m_AsyncOperation;
  private float m_LastUnloadUnusedAssetsOperationElapseSeconds;
  private float m_LastUnloadYooAssetsSeconds;
  private ResourceHelperBase m_ResourceHelper;
  [SerializeField]
  private ResourceMode m_ResourceMode = (ResourceMode) 1;
  [SerializeField]
  private ReadWritePathType m_ReadWritePathType;
  [SerializeField]
  private float m_MinUnloadUnusedAssetsInterval = 60f;
  [SerializeField]
  public float UnloadYooAssetsInterval = 20f;
  [SerializeField]
  private float m_MaxUnloadUnusedAssetsInterval = 300f;
  [SerializeField]
  private float m_AssetAutoReleaseInterval = 60f;
  [SerializeField]
  private int m_AssetCapacity = 64 /*0x40*/;
  [SerializeField]
  private float m_AssetExpireTime = 60f;
  [SerializeField]
  private int m_AssetPriority;
  [SerializeField]
  private float m_ResourceAutoReleaseInterval = 60f;
  [SerializeField]
  private int m_ResourceCapacity = 16 /*0x10*/;
  [SerializeField]
  private float m_ResourceExpireTime = 60f;
  [SerializeField]
  private int m_ResourcePriority;
  [SerializeField]
  private string m_UpdatePrefixUri;
  [SerializeField]
  private int m_GenerateReadWriteVersionListLength = 1048576 /*0x100000*/;
  [SerializeField]
  private int m_UpdateRetryCount = 3;
  [SerializeField]
  private Transform m_InstanceRoot;
  [SerializeField]
  private string m_ResourceHelperTypeName = "UnityGameFramework.Runtime.DefaultResourceHelper";
  [SerializeField]
  private ResourceHelperBase m_CustomResourceHelper;
  [SerializeField]
  private string m_LoadResourceAgentHelperTypeName = "UnityGameFramework.Runtime.DefaultLoadResourceAgentHelper";
  [SerializeField]
  private LoadResourceAgentHelperBase m_CustomLoadResourceAgentHelper;
  [SerializeField]
  private int m_LoadResourceAgentHelperCount = 3;
  [SerializeField]
  public string PackageName = "intothevoid";
  public string PackageRawName = "intothevoidRaw";
  public bool initResFinsh;
  public List<ResourceDownloaderOperation> downloader;
  private ResourcePathProvider resPathProvider;

  public EPlayMode YooAssetMode
  {
    get
    {
      return !GameEntry.GetComponent<BaseComponent>().EditorResourceMode
        ? (this.ResourceMode != (ResourceMode)1 ? EPlayMode.HostPlayMode : EPlayMode.OfflinePlayMode)
        : EPlayMode.EditorSimulateMode;
    }
  }

  public ResourcePathProvider ResPathProvider
  {
    get => this.resPathProvider ?? (this.resPathProvider = new ResourcePathProvider());
  }

  public string ReadOnlyPath => this.m_ResourceManager.ReadOnlyPath;

  public string ReadWritePath => this.m_ResourceManager.ReadWritePath;

  public ResourceMode ResourceMode => this.m_ResourceManager.ResourceMode;

  public ReadWritePathType ReadWritePathType => this.m_ReadWritePathType;

  public string CurrentVariant => this.m_ResourceManager.CurrentVariant;

  public PackageVersionListSerializer PackageVersionListSerializer
  {
    get => this.m_ResourceManager.PackageVersionListSerializer;
  }

  public UpdatableVersionListSerializer UpdatableVersionListSerializer
  {
    get => this.m_ResourceManager.UpdatableVersionListSerializer;
  }

  public ReadOnlyVersionListSerializer ReadOnlyVersionListSerializer
  {
    get => this.m_ResourceManager.ReadOnlyVersionListSerializer;
  }

  public ReadWriteVersionListSerializer ReadWriteVersionListSerializer
  {
    get => this.m_ResourceManager.ReadWriteVersionListSerializer;
  }

  public ResourcePackVersionListSerializer ResourcePackVersionListSerializer
  {
    get => this.m_ResourceManager.ResourcePackVersionListSerializer;
  }

  public float LastUnloadUnusedAssetsOperationElapseSeconds
  {
    get => this.m_LastUnloadUnusedAssetsOperationElapseSeconds;
  }

  public float MinUnloadUnusedAssetsInterval
  {
    get => this.m_MinUnloadUnusedAssetsInterval;
    set => this.m_MinUnloadUnusedAssetsInterval = value;
  }

  public float MaxUnloadUnusedAssetsInterval
  {
    get => this.m_MaxUnloadUnusedAssetsInterval;
    set => this.m_MaxUnloadUnusedAssetsInterval = value;
  }

  public string ApplicableGameVersion => this.m_ResourceManager.ApplicableGameVersion;

  public int InternalResourceVersion => this.m_ResourceManager.InternalResourceVersion;

  public int AssetCount => this.m_ResourceManager.AssetCount;

  public int ResourceCount => this.m_ResourceManager.ResourceCount;

  public int ResourceGroupCount => this.m_ResourceManager.ResourceGroupCount;

  public string UpdatePrefixUri
  {
    get => this.m_ResourceManager.UpdatePrefixUri;
    set => this.m_ResourceManager.UpdatePrefixUri = this.m_UpdatePrefixUri = value;
  }

  public int GenerateReadWriteVersionListLength
  {
    get => this.m_ResourceManager.GenerateReadWriteVersionListLength;
    set
    {
      this.m_ResourceManager.GenerateReadWriteVersionListLength = this.m_GenerateReadWriteVersionListLength = value;
    }
  }

  public string ApplyingResourcePackPath => this.m_ResourceManager.ApplyingResourcePackPath;

  public int ApplyWaitingCount => this.m_ResourceManager.ApplyWaitingCount;

  public int UpdateRetryCount
  {
    get => this.m_ResourceManager.UpdateRetryCount;
    set => this.m_ResourceManager.UpdateRetryCount = this.m_UpdateRetryCount = value;
  }

  public IResourceGroup UpdatingResourceGroup => this.m_ResourceManager.UpdatingResourceGroup;

  public int UpdateWaitingCount => this.m_ResourceManager.UpdateWaitingCount;

  public int UpdateWaitingWhilePlayingCount
  {
    get => this.m_ResourceManager.UpdateWaitingWhilePlayingCount;
  }

  public int UpdateCandidateCount => this.m_ResourceManager.UpdateCandidateCount;

  public int LoadTotalAgentCount => this.m_ResourceManager.LoadTotalAgentCount;

  public int LoadFreeAgentCount => this.m_ResourceManager.LoadFreeAgentCount;

  public int LoadWorkingAgentCount => this.m_ResourceManager.LoadWorkingAgentCount;

  public int LoadWaitingTaskCount => this.m_ResourceManager.LoadWaitingTaskCount;

  public float AssetAutoReleaseInterval
  {
    get => this.m_ResourceManager.AssetAutoReleaseInterval;
    set
    {
      this.m_ResourceManager.AssetAutoReleaseInterval = this.m_AssetAutoReleaseInterval = value;
    }
  }

  public int AssetCapacity
  {
    get => this.m_ResourceManager.AssetCapacity;
    set => this.m_ResourceManager.AssetCapacity = this.m_AssetCapacity = value;
  }

  public float AssetExpireTime
  {
    get => this.m_ResourceManager.AssetExpireTime;
    set => this.m_ResourceManager.AssetExpireTime = this.m_AssetExpireTime = value;
  }

  public int AssetPriority
  {
    get => this.m_ResourceManager.AssetPriority;
    set => this.m_ResourceManager.AssetPriority = this.m_AssetPriority = value;
  }

  public float ResourceAutoReleaseInterval
  {
    get => this.m_ResourceManager.ResourceAutoReleaseInterval;
    set
    {
      this.m_ResourceManager.ResourceAutoReleaseInterval = this.m_ResourceAutoReleaseInterval = value;
    }
  }

  public int ResourceCapacity
  {
    get => this.m_ResourceManager.ResourceCapacity;
    set => this.m_ResourceManager.ResourceCapacity = this.m_ResourceCapacity = value;
  }

  public float ResourceExpireTime
  {
    get => this.m_ResourceManager.ResourceExpireTime;
    set => this.m_ResourceManager.ResourceExpireTime = this.m_ResourceExpireTime = value;
  }

  public int ResourcePriority
  {
    get => this.m_ResourceManager.ResourcePriority;
    set => this.m_ResourceManager.ResourcePriority = this.m_ResourcePriority = value;
  }

  protected override void Awake() => base.Awake();

  private void Start()
  {
    BaseComponent component = GameEntry.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Log.Fatal("Base component is invalid.");
    }
    else
    {
      this.m_EventComponent = GameEntry.GetComponent<EventComponent>();
      if ((UnityEngine.Object) this.m_EventComponent == (UnityEngine.Object) null)
      {
        Log.Fatal("Event component is invalid.");
      }
      else
      {
        this.m_EditorResourceMode = component.EditorResourceMode;
        if (this.m_EditorResourceMode)
        {
          this.m_ResourceManager = component.EditorResourceHelper;
          if (this.m_ResourceManager == null)
          {
            Log.Fatal("Resource manager is invalid.");
          }
          else
          {
            this.m_ResourceManager.ResourceVerifyStart       += new EventHandler<GameFramework.Resource.ResourceVerifyStartEventArgs>(this.OnResourceVerifyStart);
            this.m_ResourceManager.ResourceVerifySuccess     += new EventHandler<GameFramework.Resource.ResourceVerifySuccessEventArgs>(this.OnResourceVerifySuccess);
            this.m_ResourceManager.ResourceVerifyFailure     += new EventHandler<GameFramework.Resource.ResourceVerifyFailureEventArgs>(this.OnResourceVerifyFailure);
            this.m_ResourceManager.ResourceApplyStart        += new EventHandler<GameFramework.Resource.ResourceApplyStartEventArgs>(this.OnResourceApplyStart);
            this.m_ResourceManager.ResourceApplySuccess      += new EventHandler<GameFramework.Resource.ResourceApplySuccessEventArgs>(this.OnResourceApplySuccess);
            this.m_ResourceManager.ResourceApplyFailure      += new EventHandler<GameFramework.Resource.ResourceApplyFailureEventArgs>(this.OnResourceApplyFailure);
            this.m_ResourceManager.ResourceUpdateStart       += new EventHandler<GameFramework.Resource.ResourceUpdateStartEventArgs>(this.OnResourceUpdateStart);
            this.m_ResourceManager.ResourceUpdateChanged     += new EventHandler<GameFramework.Resource.ResourceUpdateChangedEventArgs>(this.OnResourceUpdateChanged);
            this.m_ResourceManager.ResourceUpdateSuccess     += new EventHandler<GameFramework.Resource.ResourceUpdateSuccessEventArgs>(this.OnResourceUpdateSuccess);
            this.m_ResourceManager.ResourceUpdateFailure     += new EventHandler<GameFramework.Resource.ResourceUpdateFailureEventArgs>(this.OnResourceUpdateFailure);
            this.m_ResourceManager.ResourceUpdateAllComplete += new EventHandler<GameFramework.Resource.ResourceUpdateAllCompleteEventArgs>(this.OnResourceUpdateAllComplete);
            this.m_ResourceManager.SetReadOnlyPath(Application.streamingAssetsPath);
            if (this.m_ReadWritePathType == ReadWritePathType.TemporaryCache)
            {
              this.m_ResourceManager.SetReadWritePath(Application.temporaryCachePath);
            }
            else
            {
              if (this.m_ReadWritePathType == ReadWritePathType.Unspecified)
                this.m_ReadWritePathType = ReadWritePathType.PersistentData;
              this.m_ResourceManager.SetReadWritePath(Application.persistentDataPath);
            }
            if (this.m_EditorResourceMode)
              return;
            if (Application.platform == RuntimePlatform.WindowsPlayer)
              this.m_ResourceMode = (ResourceMode) 1;
            this.SetResourceMode(this.m_ResourceMode);
            this.m_ResourceManager.SetObjectPoolManager(GameFrameworkEntry.GetModule<IObjectPoolManager>());
            this.m_ResourceManager.SetFileSystemManager(GameFrameworkEntry.GetModule<IFileSystemManager>());
            this.m_ResourceManager.SetDownloadManager(GameFrameworkEntry.GetModule<IDownloadManager>());
            this.m_ResourceManager.AssetAutoReleaseInterval = this.m_AssetAutoReleaseInterval;
            this.m_ResourceManager.AssetCapacity = this.m_AssetCapacity;
            this.m_ResourceManager.AssetExpireTime = this.m_AssetExpireTime;
            this.m_ResourceManager.AssetPriority = this.m_AssetPriority;
            this.m_ResourceManager.ResourceAutoReleaseInterval = this.m_ResourceAutoReleaseInterval;
            this.m_ResourceManager.ResourceCapacity = this.m_ResourceCapacity;
            this.m_ResourceManager.ResourceExpireTime = this.m_ResourceExpireTime;
            this.m_ResourceManager.ResourcePriority = this.m_ResourcePriority;
            if (this.m_ResourceMode == (ResourceMode)2 || this.m_ResourceMode == (ResourceMode)3)
            {
              this.m_ResourceManager.UpdatePrefixUri = this.m_UpdatePrefixUri;
              this.m_ResourceManager.GenerateReadWriteVersionListLength = this.m_GenerateReadWriteVersionListLength;
              this.m_ResourceManager.UpdateRetryCount = this.m_UpdateRetryCount;
            }
            this.m_ResourceHelper = Helper.CreateHelper<ResourceHelperBase>(this.m_ResourceHelperTypeName, this.m_CustomResourceHelper);
            if ((UnityEngine.Object) this.m_ResourceHelper == (UnityEngine.Object) null)
            {
              Log.Error("Can not create resource helper.");
            }
            else
            {
              this.m_ResourceHelper.name = "Resource Helper";
              Transform transform = this.m_ResourceHelper.transform;
              transform.SetParent(this.transform);
              transform.localScale = Vector3.one;
              this.m_ResourceManager.SetResourceHelper((IResourceHelper) this.m_ResourceHelper);
              if ((UnityEngine.Object) this.m_InstanceRoot == (UnityEngine.Object) null)
              {
                this.m_InstanceRoot = new GameObject("Load Resource Agent Instances").transform;
                this.m_InstanceRoot.SetParent(this.gameObject.transform);
                this.m_InstanceRoot.localScale = Vector3.one;
              }
              for (int index = 0; index < this.m_LoadResourceAgentHelperCount; ++index)
                this.AddLoadResourceAgentHelper(index);
            }
          }
        }
        else
        {
          this.m_ResourceManager = GameFrameworkEntry.GetModule<IResourceManager>();
          if (Application.platform == RuntimePlatform.WindowsPlayer)
            this.m_ResourceManager.SetResourceMode((ResourceMode) 1);
          this.m_ResourceManager.SetReadOnlyPath(Application.streamingAssetsPath);
          this.m_ResourceManager.SetReadWritePath(Application.persistentDataPath);
          this.m_ResourceManager.SetObjectPoolManager(GameFrameworkEntry.GetModule<IObjectPoolManager>());
        }
      }
    }
  }

  private void Update()
  {
    this.m_LastUnloadUnusedAssetsOperationElapseSeconds += Time.unscaledDeltaTime;
    this.m_LastUnloadYooAssetsSeconds += Time.unscaledDeltaTime;
    if ((double) this.m_LastUnloadYooAssetsSeconds > (double) this.UnloadYooAssetsInterval)
    {
      this.UnLoadUseAsset();
      this.m_LastUnloadYooAssetsSeconds = 0.0f;
    }
    if (this.m_AsyncOperation == null && (this.m_ForceUnloadUnusedAssets || (double) this.m_LastUnloadUnusedAssetsOperationElapseSeconds >= (double) this.m_MaxUnloadUnusedAssetsInterval || this.m_PreorderUnloadUnusedAssets && (double) this.m_LastUnloadUnusedAssetsOperationElapseSeconds >= (double) this.m_MinUnloadUnusedAssetsInterval))
    {
      this.m_ForceUnloadUnusedAssets = false;
      this.m_PreorderUnloadUnusedAssets = false;
      this.m_LastUnloadUnusedAssetsOperationElapseSeconds = 0.0f;
      this.UnLoadUseAsset();
      this.m_AsyncOperation = Resources.UnloadUnusedAssets();
    }
    if (this.m_AsyncOperation == null || !this.m_AsyncOperation.isDone)
      return;
    this.m_AsyncOperation = (AsyncOperation) null;
    if (!this.m_PerformGCCollect)
      return;
    this.m_PerformGCCollect = false;
    GC.Collect();
    Resources.UnloadUnusedAssets();
  }

  public void SetResourceMode(ResourceMode resourceMode)
  {
    this.m_ResourceManager.SetResourceMode(resourceMode);
    if (resourceMode != (ResourceMode)1)
    {
      if (resourceMode - 2 > (ResourceMode)1)
        return;
      ((GameFrameworkSerializer<UpdatableVersionList>) this.m_ResourceManager.UpdatableVersionListSerializer).RegisterDeserializeCallback((byte) 0, new GameFrameworkSerializer<UpdatableVersionList>.DeserializeCallback(BuiltinVersionListSerializer.UpdatableVersionListDeserializeCallback_V0));
      ((GameFrameworkSerializer<UpdatableVersionList>) this.m_ResourceManager.UpdatableVersionListSerializer).RegisterDeserializeCallback((byte) 1, new GameFrameworkSerializer<UpdatableVersionList>.DeserializeCallback(BuiltinVersionListSerializer.UpdatableVersionListDeserializeCallback_V1));
      ((GameFrameworkSerializer<UpdatableVersionList>) this.m_ResourceManager.UpdatableVersionListSerializer).RegisterDeserializeCallback((byte) 2, new GameFrameworkSerializer<UpdatableVersionList>.DeserializeCallback(BuiltinVersionListSerializer.UpdatableVersionListDeserializeCallback_V2));
      ((GameFrameworkSerializer<UpdatableVersionList>) this.m_ResourceManager.UpdatableVersionListSerializer).RegisterTryGetValueCallback((byte) 0, new GameFrameworkSerializer<UpdatableVersionList>.TryGetValueCallback(BuiltinVersionListSerializer.UpdatableVersionListTryGetValueCallback_V0));
      ((GameFrameworkSerializer<UpdatableVersionList>) this.m_ResourceManager.UpdatableVersionListSerializer).RegisterTryGetValueCallback((byte) 1, new GameFrameworkSerializer<UpdatableVersionList>.TryGetValueCallback(BuiltinVersionListSerializer.UpdatableVersionListTryGetValueCallback_V1_V2));
      ((GameFrameworkSerializer<UpdatableVersionList>) this.m_ResourceManager.UpdatableVersionListSerializer).RegisterTryGetValueCallback((byte) 2, new GameFrameworkSerializer<UpdatableVersionList>.TryGetValueCallback(BuiltinVersionListSerializer.UpdatableVersionListTryGetValueCallback_V1_V2));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadOnlyVersionListSerializer).RegisterDeserializeCallback((byte) 0, new GameFrameworkSerializer<LocalVersionList>.DeserializeCallback(BuiltinVersionListSerializer.LocalVersionListDeserializeCallback_V0));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadOnlyVersionListSerializer).RegisterDeserializeCallback((byte) 1, new GameFrameworkSerializer<LocalVersionList>.DeserializeCallback(BuiltinVersionListSerializer.LocalVersionListDeserializeCallback_V1));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadOnlyVersionListSerializer).RegisterDeserializeCallback((byte) 2, new GameFrameworkSerializer<LocalVersionList>.DeserializeCallback(BuiltinVersionListSerializer.LocalVersionListDeserializeCallback_V2));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadWriteVersionListSerializer).RegisterSerializeCallback((byte) 0, new GameFrameworkSerializer<LocalVersionList>.SerializeCallback(BuiltinVersionListSerializer.LocalVersionListSerializeCallback_V0));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadWriteVersionListSerializer).RegisterSerializeCallback((byte) 1, new GameFrameworkSerializer<LocalVersionList>.SerializeCallback(BuiltinVersionListSerializer.LocalVersionListSerializeCallback_V1));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadWriteVersionListSerializer).RegisterSerializeCallback((byte) 2, new GameFrameworkSerializer<LocalVersionList>.SerializeCallback(BuiltinVersionListSerializer.LocalVersionListSerializeCallback_V2));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadWriteVersionListSerializer).RegisterDeserializeCallback((byte) 0, new GameFrameworkSerializer<LocalVersionList>.DeserializeCallback(BuiltinVersionListSerializer.LocalVersionListDeserializeCallback_V0));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadWriteVersionListSerializer).RegisterDeserializeCallback((byte) 1, new GameFrameworkSerializer<LocalVersionList>.DeserializeCallback(BuiltinVersionListSerializer.LocalVersionListDeserializeCallback_V1));
      ((GameFrameworkSerializer<LocalVersionList>) this.m_ResourceManager.ReadWriteVersionListSerializer).RegisterDeserializeCallback((byte) 2, new GameFrameworkSerializer<LocalVersionList>.DeserializeCallback(BuiltinVersionListSerializer.LocalVersionListDeserializeCallback_V2));
      ((GameFrameworkSerializer<ResourcePackVersionList>) this.m_ResourceManager.ResourcePackVersionListSerializer).RegisterDeserializeCallback((byte) 0, new GameFrameworkSerializer<ResourcePackVersionList>.DeserializeCallback(BuiltinVersionListSerializer.ResourcePackVersionListDeserializeCallback_V0));
    }
    else
    {
      ((GameFrameworkSerializer<PackageVersionList>) this.m_ResourceManager.PackageVersionListSerializer).RegisterDeserializeCallback((byte) 0, new GameFrameworkSerializer<PackageVersionList>.DeserializeCallback(BuiltinVersionListSerializer.PackageVersionListDeserializeCallback_V0));
      ((GameFrameworkSerializer<PackageVersionList>) this.m_ResourceManager.PackageVersionListSerializer).RegisterDeserializeCallback((byte) 1, new GameFrameworkSerializer<PackageVersionList>.DeserializeCallback(BuiltinVersionListSerializer.PackageVersionListDeserializeCallback_V1));
      ((GameFrameworkSerializer<PackageVersionList>) this.m_ResourceManager.PackageVersionListSerializer).RegisterDeserializeCallback((byte) 2, new GameFrameworkSerializer<PackageVersionList>.DeserializeCallback(BuiltinVersionListSerializer.PackageVersionListDeserializeCallback_V2));
    }
  }

  public void UnLoadUseAsset()
  {
    if (!this.initResFinsh)
      return;
    this.m_ResourceManager?.UnloadUnusedAssets();
  }

  public void SetCurrentVariant(string currentVariant)
  {
    this.m_ResourceManager.SetCurrentVariant(!string.IsNullOrEmpty(currentVariant) ? currentVariant : (string) null);
  }

  public void SetDecryptResourceCallback(DecryptResourceCallback decryptResourceCallback)
  {
    this.m_ResourceManager.SetDecryptResourceCallback(decryptResourceCallback);
  }

  public void UnloadUnusedAssets(bool performGCCollect)
  {
    this.m_PreorderUnloadUnusedAssets = true;
    if (!performGCCollect)
      return;
    this.m_PerformGCCollect = performGCCollect;
  }

  public void ForceUnloadUnusedAssets(bool performGCCollect)
  {
    this.m_ForceUnloadUnusedAssets = true;
    if (!performGCCollect)
      return;
    this.m_PerformGCCollect = performGCCollect;
  }

  public void InitResources(
    InitResourcesCompleteCallback initResourcesCompleteCallback)
  {
    this.m_ResourceManager.InitResources(initResourcesCompleteCallback);
  }

  public CheckVersionListResult CheckVersionList(int latestInternalResourceVersion)
  {
    return this.m_ResourceManager.CheckVersionList(latestInternalResourceVersion);
  }

  public void UpdateVersionList(
    int versionListLength,
    int versionListHashCode,
    int versionListCompressedLength,
    int versionListCompressedHashCode,
    UpdateVersionListCallbacks updateVersionListCallbacks)
  {
    this.m_ResourceManager.UpdateVersionList(versionListLength, versionListHashCode, versionListCompressedLength, versionListCompressedHashCode, updateVersionListCallbacks);
  }

  public void VerifyResources(
    VerifyResourcesCompleteCallback verifyResourcesCompleteCallback)
  {
    this.m_ResourceManager.VerifyResources(1048576 /*0x100000*/, verifyResourcesCompleteCallback);
  }

  public void VerifyResources(
    int verifyResourceLengthPerFrame,
    VerifyResourcesCompleteCallback verifyResourcesCompleteCallback)
  {
    this.m_ResourceManager.VerifyResources(verifyResourceLengthPerFrame, verifyResourcesCompleteCallback);
  }

  public void CheckResources(
    CheckResourcesCompleteCallback checkResourcesCompleteCallback)
  {
    this.m_ResourceManager.CheckResources(false, checkResourcesCompleteCallback);
  }

  public void CheckResources(
    bool ignoreOtherVariant,
    CheckResourcesCompleteCallback checkResourcesCompleteCallback)
  {
    this.m_ResourceManager.CheckResources(ignoreOtherVariant, checkResourcesCompleteCallback);
  }

  public void ApplyResources(
    string resourcePackPath,
    ApplyResourcesCompleteCallback applyResourcesCompleteCallback)
  {
    this.m_ResourceManager.ApplyResources(resourcePackPath, applyResourcesCompleteCallback);
  }

  public void UpdateResources(
    UpdateResourcesCompleteCallback updateResourcesCompleteCallback)
  {
    this.m_ResourceManager.UpdateResources(updateResourcesCompleteCallback);
  }

  public void UpdateResources(
    string resourceGroupName,
    UpdateResourcesCompleteCallback updateResourcesCompleteCallback)
  {
    this.m_ResourceManager.UpdateResources(resourceGroupName, updateResourcesCompleteCallback);
  }

  public void StopUpdateResources() => this.m_ResourceManager.StopUpdateResources();

  public bool VerifyResourcePack(string resourcePackPath)
  {
    return this.m_ResourceManager.VerifyResourcePack(resourcePackPath);
  }

  public TaskInfo[] GetAllLoadAssetInfos() => this.m_ResourceManager.GetAllLoadAssetInfos();

  public void GetAllLoadAssetInfos(List<TaskInfo> results)
  {
    this.m_ResourceManager.GetAllLoadAssetInfos(results);
  }

  public HasAssetResult HasAsset(string assetName) => this.m_ResourceManager.HasAsset(assetName);

  public void LoadAsset(string assetName, LoadAssetCallbacks loadAssetCallbacks)
  {
    this.LoadAsset(assetName, (System.Type) null, 0, loadAssetCallbacks, (object) null);
  }

  public void LoadAsset(string assetName, System.Type assetType, LoadAssetCallbacks loadAssetCallbacks)
  {
    this.LoadAsset(assetName, assetType, 0, loadAssetCallbacks, (object) null);
  }

  public void LoadAsset(string assetName, int priority, LoadAssetCallbacks loadAssetCallbacks)
  {
    this.LoadAsset(assetName, (System.Type) null, priority, loadAssetCallbacks, (object) null);
  }

  public void LoadAsset(string assetName, LoadAssetCallbacks loadAssetCallbacks, object userData)
  {
    this.LoadAsset(assetName, (System.Type) null, 0, loadAssetCallbacks, userData);
  }

  public void LoadAsset(
    string assetName,
    System.Type assetType,
    int priority,
    LoadAssetCallbacks loadAssetCallbacks)
  {
    this.LoadAsset(assetName, assetType, priority, loadAssetCallbacks, (object) null);
  }

  public void LoadAsset(
    string assetName,
    System.Type assetType,
    LoadAssetCallbacks loadAssetCallbacks,
    object userData)
  {
    this.LoadAsset(assetName, assetType, 0, loadAssetCallbacks, userData);
  }

  public void LoadAsset(
    string assetName,
    int priority,
    LoadAssetCallbacks loadAssetCallbacks,
    object userData)
  {
    this.LoadAsset(assetName, (System.Type) null, priority, loadAssetCallbacks, userData);
  }

  public void LoadAsset(
    string assetName,
    System.Type assetType,
    int priority,
    LoadAssetCallbacks loadAssetCallbacks,
    object userData)
  {
    if (string.IsNullOrEmpty(assetName))
      Log.Error("Asset name is invalid.");
    else if (!assetName.StartsWith("Assets/", StringComparison.Ordinal))
      Log.Error<string>("Asset name '{0}' is invalid.", assetName);
    else
      this.m_ResourceManager.LoadAsset(assetName, assetType, priority, loadAssetCallbacks, userData);
  }

  public UnityEngine.Object LoadAssetSync(string assetName, System.Type assetType)
  {
    return this.m_ResourceManager.LoadAssetSync(assetName, assetType);
  }

  public void UnloadAsset(object asset) => this.m_ResourceManager.UnloadAsset(asset);

  public string GetBinaryPath(string binaryAssetName)
  {
    return this.m_ResourceManager.GetBinaryPath(binaryAssetName);
  }

  public bool GetBinaryPath(
    string binaryAssetName,
    out bool storageInReadOnly,
    out bool storageInFileSystem,
    out string relativePath,
    out string fileName)
  {
    return this.m_ResourceManager.GetBinaryPath(binaryAssetName, out storageInReadOnly, out storageInFileSystem, out relativePath, out fileName);
  }

  public int GetBinaryLength(string binaryAssetName)
  {
    return this.m_ResourceManager.GetBinaryLength(binaryAssetName);
  }

  public void LoadBinary(string binaryAssetName, LoadBinaryCallbacks loadBinaryCallbacks)
  {
    this.LoadBinary(binaryAssetName, loadBinaryCallbacks, (object) null);
  }

  public void LoadBinary(
    string binaryAssetName,
    LoadBinaryCallbacks loadBinaryCallbacks,
    object userData)
  {
    if (string.IsNullOrEmpty(binaryAssetName))
      Log.Error("Binary asset name is invalid.");
    else if (!binaryAssetName.StartsWith("Assets/", StringComparison.Ordinal))
      Log.Error<string>("Binary asset name '{0}' is invalid.", binaryAssetName);
    else
      this.m_ResourceManager.LoadBinary(binaryAssetName, loadBinaryCallbacks, userData);
  }

  public byte[] LoadBinaryFromFileSystem(string binaryAssetName)
  {
    if (string.IsNullOrEmpty(binaryAssetName))
    {
      Log.Error("Binary asset name is invalid.");
      return (byte[]) null;
    }
    if (binaryAssetName.StartsWith("Assets/", StringComparison.Ordinal))
      return this.m_ResourceManager.LoadBinaryFromFileSystem(binaryAssetName);
    Log.Error<string>("Binary asset name '{0}' is invalid.", binaryAssetName);
    return (byte[]) null;
  }

  public int LoadBinaryFromFileSystem(string binaryAssetName, byte[] buffer)
  {
    if (buffer != null)
      return this.LoadBinaryFromFileSystem(binaryAssetName, buffer, 0, buffer.Length);
    Log.Error("Buffer is invalid.");
    return 0;
  }

  public int LoadBinaryFromFileSystem(string binaryAssetName, byte[] buffer, int startIndex)
  {
    if (buffer != null)
      return this.LoadBinaryFromFileSystem(binaryAssetName, buffer, startIndex, buffer.Length - startIndex);
    Log.Error("Buffer is invalid.");
    return 0;
  }

  public int LoadBinaryFromFileSystem(
    string binaryAssetName,
    byte[] buffer,
    int startIndex,
    int length)
  {
    if (string.IsNullOrEmpty(binaryAssetName))
    {
      Log.Error("Binary asset name is invalid.");
      return 0;
    }
    if (!binaryAssetName.StartsWith("Assets/", StringComparison.Ordinal))
    {
      Log.Error<string>("Binary asset name '{0}' is invalid.", binaryAssetName);
      return 0;
    }
    if (buffer != null)
      return this.m_ResourceManager.LoadBinaryFromFileSystem(binaryAssetName, buffer, startIndex, length);
    Log.Error("Buffer is invalid.");
    return 0;
  }

  public byte[] LoadBinarySegmentFromFileSystem(string binaryAssetName, int length)
  {
    return this.LoadBinarySegmentFromFileSystem(binaryAssetName, 0, length);
  }

  public byte[] LoadBinarySegmentFromFileSystem(string binaryAssetName, int offset, int length)
  {
    if (string.IsNullOrEmpty(binaryAssetName))
    {
      Log.Error("Binary asset name is invalid.");
      return (byte[]) null;
    }
    if (binaryAssetName.StartsWith("Assets/", StringComparison.Ordinal))
      return this.m_ResourceManager.LoadBinarySegmentFromFileSystem(binaryAssetName, offset, length);
    Log.Error<string>("Binary asset name '{0}' is invalid.", binaryAssetName);
    return (byte[]) null;
  }

  public int LoadBinarySegmentFromFileSystem(string binaryAssetName, byte[] buffer)
  {
    if (buffer != null)
      return this.LoadBinarySegmentFromFileSystem(binaryAssetName, 0, buffer, 0, buffer.Length);
    Log.Error("Buffer is invalid.");
    return 0;
  }

  public int LoadBinarySegmentFromFileSystem(string binaryAssetName, byte[] buffer, int length)
  {
    return this.LoadBinarySegmentFromFileSystem(binaryAssetName, 0, buffer, 0, length);
  }

  public int LoadBinarySegmentFromFileSystem(
    string binaryAssetName,
    byte[] buffer,
    int startIndex,
    int length)
  {
    return this.LoadBinarySegmentFromFileSystem(binaryAssetName, 0, buffer, startIndex, length);
  }

  public int LoadBinarySegmentFromFileSystem(string binaryAssetName, int offset, byte[] buffer)
  {
    if (buffer != null)
      return this.LoadBinarySegmentFromFileSystem(binaryAssetName, offset, buffer, 0, buffer.Length);
    Log.Error("Buffer is invalid.");
    return 0;
  }

  public int LoadBinarySegmentFromFileSystem(
    string binaryAssetName,
    int offset,
    byte[] buffer,
    int length)
  {
    return this.LoadBinarySegmentFromFileSystem(binaryAssetName, offset, buffer, 0, length);
  }

  public int LoadBinarySegmentFromFileSystem(
    string binaryAssetName,
    int offset,
    byte[] buffer,
    int startIndex,
    int length)
  {
    if (string.IsNullOrEmpty(binaryAssetName))
    {
      Log.Error("Binary asset name is invalid.");
      return 0;
    }
    if (!binaryAssetName.StartsWith("Assets/", StringComparison.Ordinal))
    {
      Log.Error<string>("Binary asset name '{0}' is invalid.", binaryAssetName);
      return 0;
    }
    if (buffer != null)
      return this.m_ResourceManager.LoadBinarySegmentFromFileSystem(binaryAssetName, offset, buffer, startIndex, length);
    Log.Error("Buffer is invalid.");
    return 0;
  }

  public bool HasResourceGroup(string resourceGroupName)
  {
    return this.m_ResourceManager.HasResourceGroup(resourceGroupName);
  }

  public IResourceGroup GetResourceGroup() => this.m_ResourceManager.GetResourceGroup();

  public IResourceGroup GetResourceGroup(string resourceGroupName)
  {
    return this.m_ResourceManager.GetResourceGroup(resourceGroupName);
  }

  public IResourceGroup[] GetAllResourceGroups() => this.m_ResourceManager.GetAllResourceGroups();

  public void GetAllResourceGroups(List<IResourceGroup> results)
  {
    this.m_ResourceManager.GetAllResourceGroups(results);
  }

  public IResourceGroupCollection GetResourceGroupCollection(params string[] resourceGroupNames)
  {
    return this.m_ResourceManager.GetResourceGroupCollection(resourceGroupNames);
  }

  public IResourceGroupCollection GetResourceGroupCollection(List<string> resourceGroupNames)
  {
    return this.m_ResourceManager.GetResourceGroupCollection(resourceGroupNames);
  }

  public void DynamicSetLoadResourceAgentHelper(int count)
  {
    count = math.min(count, 256 /*0x0100*/);
    this.m_ResourceManager.SetLoadResourceAgentCount(count);
  }

  private void AddLoadResourceAgentHelper(int index)
  {
    LoadResourceAgentHelperBase helper = Helper.CreateHelper<LoadResourceAgentHelperBase>(this.m_LoadResourceAgentHelperTypeName, this.m_CustomLoadResourceAgentHelper, index);
    if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
    {
      Log.Error("Can not create load resource agent helper.");
    }
    else
    {
      helper.name = GameFramework.Utility.Text.Format<int>("Load Resource Agent Helper - {0}", index);
      Transform transform = helper.transform;
      transform.SetParent(this.m_InstanceRoot);
      transform.localScale = Vector3.one;
      this.m_ResourceManager.AddLoadResourceAgentHelper((ILoadResourceAgentHelper) helper);
    }
  }

  private void RemoveLoadResourceAgentHelper(int index)
  {
    LoadResourceAgentHelperBase helper = Helper.CreateHelper<LoadResourceAgentHelperBase>(this.m_LoadResourceAgentHelperTypeName, this.m_CustomLoadResourceAgentHelper, index);
    if ((UnityEngine.Object) helper == (UnityEngine.Object) null)
    {
      Log.Error("Can not create load resource agent helper.");
    }
    else
    {
      helper.name = GameFramework.Utility.Text.Format<int>("Load Resource Agent Helper - {0}", index);
      Transform transform = helper.transform;
      transform.SetParent(this.m_InstanceRoot);
      transform.localScale = Vector3.one;
      this.m_ResourceManager.AddLoadResourceAgentHelper((ILoadResourceAgentHelper) helper);
    }
  }

  private void OnResourceVerifyStart(object sender, GameFramework.Resource.ResourceVerifyStartEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceVerifyStartEventArgs.Create(e));
  }

  private void OnResourceVerifySuccess(object sender, GameFramework.Resource.ResourceVerifySuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceVerifySuccessEventArgs.Create(e));
  }

  private void OnResourceVerifyFailure(object sender, GameFramework.Resource.ResourceVerifyFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceVerifyFailureEventArgs.Create(e));
  }

  private void OnResourceApplyStart(object sender, GameFramework.Resource.ResourceApplyStartEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceApplyStartEventArgs.Create(e));
  }

  private void OnResourceApplySuccess(object sender, GameFramework.Resource.ResourceApplySuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceApplySuccessEventArgs.Create(e));
  }

  private void OnResourceApplyFailure(object sender, GameFramework.Resource.ResourceApplyFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceApplyFailureEventArgs.Create(e));
  }

  private void OnResourceUpdateStart(object sender, GameFramework.Resource.ResourceUpdateStartEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceUpdateStartEventArgs.Create(e));
  }

  private void OnResourceUpdateChanged(object sender, GameFramework.Resource.ResourceUpdateChangedEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceUpdateChangedEventArgs.Create(e));
  }

  private void OnResourceUpdateSuccess(object sender, GameFramework.Resource.ResourceUpdateSuccessEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceUpdateSuccessEventArgs.Create(e));
  }

  private void OnResourceUpdateFailure(object sender, GameFramework.Resource.ResourceUpdateFailureEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceUpdateFailureEventArgs.Create(e));
  }

  private void OnResourceUpdateAllComplete(object sender, GameFramework.Resource.ResourceUpdateAllCompleteEventArgs e)
  {
    this.m_EventComponent.Fire((object) this, (GameEventArgs) ResourceUpdateAllCompleteEventArgs.Create(e));
  }
}
