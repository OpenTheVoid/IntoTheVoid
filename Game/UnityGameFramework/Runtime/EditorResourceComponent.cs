// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.EditorResourceComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Download;
using GameFramework.FileSystem;
using GameFramework.ObjectPool;
using GameFramework.Resource;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

using FileInfo = System.IO.FileInfo;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
public sealed class EditorResourceComponent : MonoBehaviour, IResourceManager
{
  private const int DefaultPriority = 0;
  private static readonly int AssetsStringLength = "Assets".Length;
  [SerializeField]
  private bool m_EnableCachedAssets = true;
  [SerializeField]
  private int m_LoadAssetCountPerFrame = 1;
  [SerializeField]
  private float m_MinLoadAssetRandomDelaySeconds;
  [SerializeField]
  private float m_MaxLoadAssetRandomDelaySeconds;
  private string m_ReadOnlyPath;
  private string m_ReadWritePath;
  private Dictionary<string, UnityEngine.Object> m_CachedAssets;
  private GameFrameworkLinkedList<EditorResourceComponent.LoadAssetInfo> m_LoadAssetInfos;
  private GameFrameworkLinkedList<EditorResourceComponent.LoadSceneInfo> m_LoadSceneInfos;
  private GameFrameworkLinkedList<EditorResourceComponent.UnloadSceneInfo> m_UnloadSceneInfos;

  public string ReadOnlyPath => this.m_ReadOnlyPath;

  public string ReadWritePath => this.m_ReadWritePath;

  public ResourceMode ResourceMode => (ResourceMode) 0;

  public string CurrentVariant => (string) null;

  public PackageVersionListSerializer PackageVersionListSerializer
  {
    get => throw new NotSupportedException("ReadWriteVersionListSerializer");
  }

  public UpdatableVersionListSerializer UpdatableVersionListSerializer
  {
    get => throw new NotSupportedException("ReadWriteVersionListSerializer");
  }

  public ReadOnlyVersionListSerializer ReadOnlyVersionListSerializer
  {
    get => throw new NotSupportedException("ReadWriteVersionListSerializer");
  }

  public ReadWriteVersionListSerializer ReadWriteVersionListSerializer
  {
    get => throw new NotSupportedException(nameof (ReadWriteVersionListSerializer));
  }

  public ResourcePackVersionListSerializer ResourcePackVersionListSerializer
  {
    get => throw new NotSupportedException(nameof (ResourcePackVersionListSerializer));
  }

  public string ApplicableGameVersion
  {
    get => throw new NotSupportedException(nameof (ApplicableGameVersion));
  }

  public int InternalResourceVersion
  {
    get => throw new NotSupportedException(nameof (InternalResourceVersion));
  }

  public int AssetCount => throw new NotSupportedException(nameof (AssetCount));

  public int ResourceCount => throw new NotSupportedException(nameof (ResourceCount));

  public int ResourceGroupCount => throw new NotSupportedException(nameof (ResourceGroupCount));

  public string UpdatePrefixUri
  {
    get => throw new NotSupportedException(nameof (UpdatePrefixUri));
    set => throw new NotSupportedException(nameof (UpdatePrefixUri));
  }

  public int GenerateReadWriteVersionListLength
  {
    get => throw new NotSupportedException(nameof (GenerateReadWriteVersionListLength));
    set => throw new NotSupportedException(nameof (GenerateReadWriteVersionListLength));
  }

  public string ApplyingResourcePackPath
  {
    get => throw new NotSupportedException(nameof (ApplyingResourcePackPath));
  }

  public int ApplyWaitingCount => throw new NotSupportedException(nameof (ApplyWaitingCount));

  public int UpdateRetryCount
  {
    get => throw new NotSupportedException(nameof (UpdateRetryCount));
    set => throw new NotSupportedException(nameof (UpdateRetryCount));
  }

  public IResourceGroup UpdatingResourceGroup
  {
    get => throw new NotSupportedException(nameof (UpdatingResourceGroup));
  }

  public int UpdateWaitingCount => throw new NotSupportedException(nameof (UpdateWaitingCount));

  public int UpdateWaitingWhilePlayingCount
  {
    get => throw new NotSupportedException(nameof (UpdateWaitingWhilePlayingCount));
  }

  public int UpdateCandidateCount => throw new NotSupportedException(nameof (UpdateCandidateCount));

  public int LoadTotalAgentCount => throw new NotSupportedException(nameof (LoadTotalAgentCount));

  public int LoadFreeAgentCount => throw new NotSupportedException(nameof (LoadFreeAgentCount));

  public int LoadWorkingAgentCount
  {
    get => throw new NotSupportedException(nameof (LoadWorkingAgentCount));
  }

  public int LoadWaitingTaskCount => throw new NotSupportedException(nameof (LoadWaitingTaskCount));

  public float AssetAutoReleaseInterval
  {
    get => throw new NotSupportedException(nameof (AssetAutoReleaseInterval));
    set => throw new NotSupportedException(nameof (AssetAutoReleaseInterval));
  }

  public int AssetCapacity
  {
    get => throw new NotSupportedException(nameof (AssetCapacity));
    set => throw new NotSupportedException(nameof (AssetCapacity));
  }

  public float AssetExpireTime
  {
    get => throw new NotSupportedException(nameof (AssetExpireTime));
    set => throw new NotSupportedException(nameof (AssetExpireTime));
  }

  public int AssetPriority
  {
    get => throw new NotSupportedException(nameof (AssetPriority));
    set => throw new NotSupportedException(nameof (AssetPriority));
  }

  public float ResourceAutoReleaseInterval
  {
    get => throw new NotSupportedException(nameof (ResourceAutoReleaseInterval));
    set => throw new NotSupportedException(nameof (ResourceAutoReleaseInterval));
  }

  public int ResourceCapacity
  {
    get => throw new NotSupportedException(nameof (ResourceCapacity));
    set => throw new NotSupportedException(nameof (ResourceCapacity));
  }

  public float ResourceExpireTime
  {
    get => throw new NotSupportedException(nameof (ResourceExpireTime));
    set => throw new NotSupportedException(nameof (ResourceExpireTime));
  }

  public int ResourcePriority
  {
    get => throw new NotSupportedException(nameof (ResourcePriority));
    set => throw new NotSupportedException(nameof (ResourcePriority));
  }

  public int LoadWaitingAssetCount => this.m_LoadAssetInfos.Count;

  public event EventHandler<GameFramework.Resource.ResourceVerifyStartEventArgs> ResourceVerifyStart;

  public event EventHandler<GameFramework.Resource.ResourceVerifySuccessEventArgs> ResourceVerifySuccess;

  public event EventHandler<GameFramework.Resource.ResourceVerifyFailureEventArgs> ResourceVerifyFailure;

  public event EventHandler<GameFramework.Resource.ResourceApplyStartEventArgs> ResourceApplyStart;

  public event EventHandler<GameFramework.Resource.ResourceApplySuccessEventArgs> ResourceApplySuccess;

  public event EventHandler<GameFramework.Resource.ResourceApplyFailureEventArgs> ResourceApplyFailure;

  public event EventHandler<GameFramework.Resource.ResourceUpdateStartEventArgs> ResourceUpdateStart;

  public event EventHandler<GameFramework.Resource.ResourceUpdateChangedEventArgs> ResourceUpdateChanged;

  public event EventHandler<GameFramework.Resource.ResourceUpdateSuccessEventArgs> ResourceUpdateSuccess;

  public event EventHandler<GameFramework.Resource.ResourceUpdateFailureEventArgs> ResourceUpdateFailure;

  public event EventHandler<GameFramework.Resource.ResourceUpdateAllCompleteEventArgs> ResourceUpdateAllComplete;

  private void Awake()
  {
    this.m_ReadOnlyPath = (string) null;
    this.m_ReadWritePath = (string) null;
    this.m_CachedAssets = new Dictionary<string, UnityEngine.Object>((IEqualityComparer<string>) StringComparer.Ordinal);
    this.m_LoadAssetInfos = new GameFrameworkLinkedList<EditorResourceComponent.LoadAssetInfo>();
    this.m_LoadSceneInfos = new GameFrameworkLinkedList<EditorResourceComponent.LoadSceneInfo>();
    this.m_UnloadSceneInfos = new GameFrameworkLinkedList<EditorResourceComponent.UnloadSceneInfo>();
    BaseComponent component = this.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Log.Error("Can not find base component.");
    else if (component.EditorResourceMode)
    {
      component.EditorResourceHelper = (IResourceManager) this;
      this.enabled = true;
    }
    else
      this.enabled = false;
  }

  private void Update()
  {
    if (this.m_LoadAssetInfos.Count > 0)
    {
      int num1 = 0;
      LinkedListNode<EditorResourceComponent.LoadAssetInfo> linkedListNode = this.m_LoadAssetInfos.First;
      while (linkedListNode != null && num1 < this.m_LoadAssetCountPerFrame)
      {
        EditorResourceComponent.LoadAssetInfo loadAssetInfo = linkedListNode.Value;
        float totalSeconds = (float) (DateTime.UtcNow - loadAssetInfo.StartTime).TotalSeconds;
        if ((double) totalSeconds >= (double) loadAssetInfo.DelaySeconds)
        {
          UnityEngine.Object cachedAsset = this.GetCachedAsset(loadAssetInfo.AssetName);
          int num2 = cachedAsset == (UnityEngine.Object) null ? 1 : 0;
          try
          {
            if (cachedAsset != (UnityEngine.Object) null)
            {
              if (loadAssetInfo.LoadAssetCallbacks.LoadAssetSuccessCallback != null)
                loadAssetInfo.LoadAssetCallbacks.LoadAssetSuccessCallback(loadAssetInfo.AssetName, (object) cachedAsset, totalSeconds, loadAssetInfo.UserData);
            }
            else if (loadAssetInfo.LoadAssetCallbacks.LoadAssetFailureCallback != null)
              loadAssetInfo.LoadAssetCallbacks.LoadAssetFailureCallback(loadAssetInfo.AssetName, (LoadResourceStatus) 5, $"【加载资源失败】Can not load this asset from asset database.  AssetName:{loadAssetInfo.AssetName}  loadAssetInfo.AssetType{loadAssetInfo.AssetType}", loadAssetInfo.UserData);
          }
          finally
          {
            LinkedListNode<EditorResourceComponent.LoadAssetInfo> next = linkedListNode.Next;
            this.m_LoadAssetInfos.Remove(loadAssetInfo);
            linkedListNode = next;
            ++num1;
          }
        }
        else
        {
          if (loadAssetInfo.LoadAssetCallbacks.LoadAssetUpdateCallback != null)
            loadAssetInfo.LoadAssetCallbacks.LoadAssetUpdateCallback(loadAssetInfo.AssetName, totalSeconds / loadAssetInfo.DelaySeconds, loadAssetInfo.UserData);
          linkedListNode = linkedListNode.Next;
        }
      }
    }
    if (this.m_LoadSceneInfos.Count > 0)
    {
      LinkedListNode<EditorResourceComponent.LoadSceneInfo> linkedListNode = this.m_LoadSceneInfos.First;
      while (linkedListNode != null)
      {
        EditorResourceComponent.LoadSceneInfo loadSceneInfo = linkedListNode.Value;
        if (loadSceneInfo.AsyncOperation.isDone)
        {
          if (loadSceneInfo.AsyncOperation.allowSceneActivation)
          {
            if (loadSceneInfo.LoadSceneCallbacks.LoadSceneSuccessCallback != null)
              loadSceneInfo.LoadSceneCallbacks.LoadSceneSuccessCallback(loadSceneInfo.SceneAssetName, (float) (DateTime.UtcNow - loadSceneInfo.StartTime).TotalSeconds, loadSceneInfo.UserData);
          }
          else if (loadSceneInfo.LoadSceneCallbacks.LoadSceneFailureCallback != null)
            loadSceneInfo.LoadSceneCallbacks.LoadSceneFailureCallback(loadSceneInfo.SceneAssetName, (LoadResourceStatus) 5, "Can not load this scene from asset database.", loadSceneInfo.UserData);
          LinkedListNode<EditorResourceComponent.LoadSceneInfo> next = linkedListNode.Next;
          this.m_LoadSceneInfos.Remove(loadSceneInfo);
          linkedListNode = next;
        }
        else
        {
          if (loadSceneInfo.LoadSceneCallbacks.LoadSceneUpdateCallback != null)
            loadSceneInfo.LoadSceneCallbacks.LoadSceneUpdateCallback(loadSceneInfo.SceneAssetName, loadSceneInfo.AsyncOperation.progress, loadSceneInfo.UserData);
          linkedListNode = linkedListNode.Next;
        }
      }
    }
    if (this.m_UnloadSceneInfos.Count <= 0)
      return;
    LinkedListNode<EditorResourceComponent.UnloadSceneInfo> linkedListNode1 = this.m_UnloadSceneInfos.First;
    while (linkedListNode1 != null)
    {
      EditorResourceComponent.UnloadSceneInfo unloadSceneInfo = linkedListNode1.Value;
      if (unloadSceneInfo.AsyncOperation.isDone)
      {
        if (unloadSceneInfo.AsyncOperation.allowSceneActivation)
        {
          if (unloadSceneInfo.UnloadSceneCallbacks.UnloadSceneSuccessCallback != null)
            unloadSceneInfo.UnloadSceneCallbacks.UnloadSceneSuccessCallback(unloadSceneInfo.SceneAssetName, unloadSceneInfo.UserData);
        }
        else if (unloadSceneInfo.UnloadSceneCallbacks.UnloadSceneFailureCallback != null)
          unloadSceneInfo.UnloadSceneCallbacks.UnloadSceneFailureCallback(unloadSceneInfo.SceneAssetName, unloadSceneInfo.UserData);
        LinkedListNode<EditorResourceComponent.UnloadSceneInfo> next = linkedListNode1.Next;
        this.m_UnloadSceneInfos.Remove(unloadSceneInfo);
        linkedListNode1 = next;
      }
      else
        linkedListNode1 = linkedListNode1.Next;
    }
  }

  public void SetReadOnlyPath(string readOnlyPath)
  {
    if (string.IsNullOrEmpty(readOnlyPath))
      Log.Error("Read-only path is invalid.");
    else
      this.m_ReadOnlyPath = readOnlyPath;
  }

  public void SetReadWritePath(string readWritePath)
  {
    if (string.IsNullOrEmpty(readWritePath))
      Log.Error("Read-write path is invalid.");
    else
      this.m_ReadWritePath = readWritePath;
  }

  public void SetResourceMode(ResourceMode resourceMode)
  {
    throw new NotSupportedException(nameof (SetResourceMode));
  }

  public void SetCurrentVariant(string currentVariant)
  {
    throw new NotSupportedException(nameof (SetCurrentVariant));
  }

  public void SetObjectPoolManager(IObjectPoolManager objectPoolManager)
  {
    throw new NotSupportedException(nameof (SetObjectPoolManager));
  }

  public void SetFileSystemManager(IFileSystemManager fileSystemManager)
  {
    throw new NotSupportedException(nameof (SetFileSystemManager));
  }

  public void SetDownloadManager(IDownloadManager downloadManager)
  {
    throw new NotSupportedException(nameof (SetDownloadManager));
  }

  public void SetDecryptResourceCallback(DecryptResourceCallback decryptResourceCallback)
  {
    throw new NotSupportedException(nameof (SetDecryptResourceCallback));
  }

  public void SetResourceHelper(IResourceHelper resourceHelper)
  {
    throw new NotSupportedException(nameof (SetResourceHelper));
  }

  public void AddLoadResourceAgentHelper(ILoadResourceAgentHelper loadResourceAgentHelper)
  {
    throw new NotSupportedException(nameof (AddLoadResourceAgentHelper));
  }

  public void SetLoadResourceAgentCount(int count)
  {
  }

  public void InitResources(
    InitResourcesCompleteCallback initResourcesCompleteCallback)
  {
    throw new NotSupportedException(nameof (InitResources));
  }

  public CheckVersionListResult CheckVersionList(int latestInternalResourceVersion)
  {
    throw new NotSupportedException(nameof (CheckVersionList));
  }

  public void UpdateVersionList(
    int versionListLength,
    int versionListHashCode,
    int versionListCompressedLength,
    int versionListCompressedHashCode,
    UpdateVersionListCallbacks updateVersionListCallbacks)
  {
    throw new NotSupportedException(nameof (UpdateVersionList));
  }

  public void VerifyResources(
    int verifyResourceLengthPerFrame,
    VerifyResourcesCompleteCallback verifyResourcesCompleteCallback)
  {
    throw new NotSupportedException(nameof (VerifyResources));
  }

  public void CheckResources(
    bool ignoreOtherVariant,
    CheckResourcesCompleteCallback checkResourcesCompleteCallback)
  {
    throw new NotSupportedException(nameof (CheckResources));
  }

  public void ApplyResources(
    string resourcePackPath,
    ApplyResourcesCompleteCallback applyResourcesCompleteCallback)
  {
    throw new NotSupportedException(nameof (ApplyResources));
  }

  public void UpdateResources(
    UpdateResourcesCompleteCallback updateResourcesCompleteCallback)
  {
    throw new NotSupportedException(nameof (UpdateResources));
  }

  public void UpdateResources(
    string resourceGroupName,
    UpdateResourcesCompleteCallback updateResourcesCompleteCallback)
  {
    throw new NotSupportedException(nameof (UpdateResources));
  }

  public void StopUpdateResources()
  {
    throw new NotSupportedException(nameof (StopUpdateResources));
  }

  public bool VerifyResourcePack(string resourcePackPath)
  {
    throw new NotSupportedException(nameof (VerifyResourcePack));
  }

  public TaskInfo[] GetAllLoadAssetInfos()
  {
    throw new NotSupportedException(nameof (GetAllLoadAssetInfos));
  }

  public void GetAllLoadAssetInfos(List<TaskInfo> results)
  {
    throw new NotSupportedException(nameof (GetAllLoadAssetInfos));
  }

  public HasAssetResult HasAsset(string assetName) => (HasAssetResult) 0;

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
    if (loadAssetCallbacks == null)
      Log.Error("Load asset callbacks is invalid.");
    else if (string.IsNullOrEmpty(assetName))
    {
      if (loadAssetCallbacks.LoadAssetFailureCallback == null)
        return;
      loadAssetCallbacks.LoadAssetFailureCallback(assetName, (LoadResourceStatus) 1, "【资源名非法】 Asset name is invalid.", userData);
    }
    else if (!assetName.StartsWith("Assets/", StringComparison.Ordinal))
    {
      if (loadAssetCallbacks.LoadAssetFailureCallback == null)
        return;
      loadAssetCallbacks.LoadAssetFailureCallback(assetName, (LoadResourceStatus) 1, GameFramework.Utility.Text.Format<string>("【资源路径非法】路径非法！！！ Asset name '{0}' is invalid.", assetName), userData);
    }
    else if (!this.HasFile(assetName))
    {
      if (loadAssetCallbacks.LoadAssetFailureCallback == null)
        return;
      loadAssetCallbacks.LoadAssetFailureCallback(assetName, (LoadResourceStatus) 1, GameFramework.Utility.Text.Format<string>("【资源不存在】 请查看路径！！！ Asset '{0}' is not exist.", assetName), userData);
    }
    else
      this.m_LoadAssetInfos.AddLast(new EditorResourceComponent.LoadAssetInfo(assetName, assetType, priority, DateTime.UtcNow, this.m_MinLoadAssetRandomDelaySeconds + (float) GameFramework.Utility.Random.GetRandomDouble() * (this.m_MaxLoadAssetRandomDelaySeconds - this.m_MinLoadAssetRandomDelaySeconds), loadAssetCallbacks, userData));
  }

  public UnityEngine.Object LoadAssetSync(string assetName, System.Type assetType) => (UnityEngine.Object) null;

  public void UnloadAsset(object asset)
  {
  }

  public void LoadScene(string sceneAssetName, LoadSceneCallbacks loadSceneCallbacks)
  {
    this.LoadScene(sceneAssetName, 0, loadSceneCallbacks, (object) null);
  }

  public void LoadScene(string sceneAssetName, int priority, LoadSceneCallbacks loadSceneCallbacks)
  {
    this.LoadScene(sceneAssetName, priority, loadSceneCallbacks, (object) null);
  }

  public void LoadScene(
    string sceneAssetName,
    LoadSceneCallbacks loadSceneCallbacks,
    object userData)
  {
    this.LoadScene(sceneAssetName, 0, loadSceneCallbacks, userData);
  }

  public void LoadScene(
    string sceneAssetName,
    int priority,
    LoadSceneCallbacks loadSceneCallbacks,
    object userData)
  {
    if (loadSceneCallbacks == null)
      Log.Error("Load scene callbacks is invalid.");
    else if (string.IsNullOrEmpty(sceneAssetName))
    {
      if (loadSceneCallbacks.LoadSceneFailureCallback == null)
        return;
      loadSceneCallbacks.LoadSceneFailureCallback(sceneAssetName, (LoadResourceStatus) 1, "Scene asset name is invalid.", userData);
    }
    else if (!sceneAssetName.StartsWith("Assets/", StringComparison.Ordinal) || !sceneAssetName.EndsWith(".unity", StringComparison.Ordinal))
    {
      if (loadSceneCallbacks.LoadSceneFailureCallback == null)
        return;
      loadSceneCallbacks.LoadSceneFailureCallback(sceneAssetName, (LoadResourceStatus) 1, GameFramework.Utility.Text.Format<string>("Scene asset name '{0}' is invalid.", sceneAssetName), userData);
    }
    else if (!this.HasFile(sceneAssetName))
    {
      if (loadSceneCallbacks.LoadSceneFailureCallback == null)
        return;
      loadSceneCallbacks.LoadSceneFailureCallback(sceneAssetName, (LoadResourceStatus) 1, GameFramework.Utility.Text.Format<string>("Scene '{0}' is not exist.", sceneAssetName), userData);
    }
    else
    {
      AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneAssetName, LoadSceneMode.Additive);
      if (asyncOperation == null)
        return;
      this.m_LoadSceneInfos.AddLast(new EditorResourceComponent.LoadSceneInfo(asyncOperation, sceneAssetName, priority, DateTime.UtcNow, loadSceneCallbacks, userData));
    }
  }

  public void UnloadScene(string sceneAssetName, UnloadSceneCallbacks unloadSceneCallbacks)
  {
    this.UnloadScene(sceneAssetName, unloadSceneCallbacks, (object) null);
  }

  public void UnloadScene(
    string sceneAssetName,
    UnloadSceneCallbacks unloadSceneCallbacks,
    object userData)
  {
    if (string.IsNullOrEmpty(sceneAssetName))
      Log.Error("Scene asset name is invalid.");
    else if (!sceneAssetName.StartsWith("Assets/", StringComparison.Ordinal) || !sceneAssetName.EndsWith(".unity", StringComparison.Ordinal))
      Log.Error<string>("Scene asset name '{0}' is invalid.", sceneAssetName);
    else if (unloadSceneCallbacks == null)
      Log.Error("Unload scene callbacks is invalid.");
    else if (!this.HasFile(sceneAssetName))
    {
      Log.Error<string>("Scene '{0}' is not exist.", sceneAssetName);
    }
    else
    {
      AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(sceneAssetName);
      if (asyncOperation == null)
        return;
      this.m_UnloadSceneInfos.AddLast(new EditorResourceComponent.UnloadSceneInfo(asyncOperation, sceneAssetName, unloadSceneCallbacks, userData));
    }
  }

  public string GetBinaryPath(string binaryAssetName)
  {
    return !this.HasFile(binaryAssetName) ? (string) null : Application.dataPath.Substring(0, Application.dataPath.Length - EditorResourceComponent.AssetsStringLength) + binaryAssetName;
  }

  public bool GetBinaryPath(
    string binaryAssetName,
    out bool storageInReadOnly,
    out bool storageInFileSystem,
    out string relativePath,
    out string fileName)
  {
    throw new NotSupportedException(nameof (GetBinaryPath));
  }

  public int GetBinaryLength(string binaryAssetName)
  {
    string binaryPath = this.GetBinaryPath(binaryAssetName);
    return string.IsNullOrEmpty(binaryPath) ? -1 : (int) new FileInfo(binaryPath).Length;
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
    if (loadBinaryCallbacks == null)
      Log.Error("Load binary callbacks is invalid.");
    else if (string.IsNullOrEmpty(binaryAssetName))
    {
      if (loadBinaryCallbacks.LoadBinaryFailureCallback == null)
        return;
      loadBinaryCallbacks.LoadBinaryFailureCallback(binaryAssetName, (LoadResourceStatus) 1, "Binary asset name is invalid.", userData);
    }
    else if (!binaryAssetName.StartsWith("Assets/", StringComparison.Ordinal))
    {
      if (loadBinaryCallbacks.LoadBinaryFailureCallback == null)
        return;
      loadBinaryCallbacks.LoadBinaryFailureCallback(binaryAssetName, (LoadResourceStatus) 1, GameFramework.Utility.Text.Format<string>("Binary asset name '{0}' is invalid.", binaryAssetName), userData);
    }
    else
    {
      string binaryPath = this.GetBinaryPath(binaryAssetName);
      if (binaryPath == null)
      {
        if (loadBinaryCallbacks.LoadBinaryFailureCallback == null)
          return;
        loadBinaryCallbacks.LoadBinaryFailureCallback(binaryAssetName, (LoadResourceStatus) 1, GameFramework.Utility.Text.Format<string>("Binary asset '{0}' is not exist.", binaryAssetName), userData);
      }
      else
      {
        try
        {
          byte[] numArray = File.ReadAllBytes(binaryPath);
          loadBinaryCallbacks.LoadBinarySuccessCallback(binaryAssetName, numArray, 0.0f, userData);
        }
        catch (Exception ex)
        {
          if (loadBinaryCallbacks.LoadBinaryFailureCallback == null)
            return;
          loadBinaryCallbacks.LoadBinaryFailureCallback(binaryAssetName, (LoadResourceStatus) 5, ex.ToString(), userData);
        }
      }
    }
  }

  public byte[] LoadBinaryFromFileSystem(string binaryAssetName)
  {
    throw new NotSupportedException(nameof (LoadBinaryFromFileSystem));
  }

  public int LoadBinaryFromFileSystem(string binaryAssetName, byte[] buffer)
  {
    throw new NotSupportedException(nameof (LoadBinaryFromFileSystem));
  }

  public int LoadBinaryFromFileSystem(string binaryAssetName, byte[] buffer, int startIndex)
  {
    throw new NotSupportedException(nameof (LoadBinaryFromFileSystem));
  }

  public int LoadBinaryFromFileSystem(
    string binaryAssetName,
    byte[] buffer,
    int startIndex,
    int length)
  {
    throw new NotSupportedException(nameof (LoadBinaryFromFileSystem));
  }

  public byte[] LoadBinarySegmentFromFileSystem(string binaryAssetName, int length)
  {
    throw new NotSupportedException(nameof (LoadBinarySegmentFromFileSystem));
  }

  public byte[] LoadBinarySegmentFromFileSystem(string binaryAssetName, int offset, int length)
  {
    throw new NotSupportedException(nameof (LoadBinarySegmentFromFileSystem));
  }

  public int LoadBinarySegmentFromFileSystem(string binaryAssetName, byte[] buffer)
  {
    throw new NotSupportedException(nameof (LoadBinarySegmentFromFileSystem));
  }

  public int LoadBinarySegmentFromFileSystem(string binaryAssetName, byte[] buffer, int length)
  {
    throw new NotSupportedException(nameof (LoadBinarySegmentFromFileSystem));
  }

  public int LoadBinarySegmentFromFileSystem(
    string binaryAssetName,
    byte[] buffer,
    int startIndex,
    int length)
  {
    throw new NotSupportedException(nameof (LoadBinarySegmentFromFileSystem));
  }

  public int LoadBinarySegmentFromFileSystem(string binaryAssetName, int offset, byte[] buffer)
  {
    throw new NotSupportedException(nameof (LoadBinarySegmentFromFileSystem));
  }

  public int LoadBinarySegmentFromFileSystem(
    string binaryAssetName,
    int offset,
    byte[] buffer,
    int length)
  {
    throw new NotSupportedException(nameof (LoadBinarySegmentFromFileSystem));
  }

  public int LoadBinarySegmentFromFileSystem(
    string binaryAssetName,
    int offset,
    byte[] buffer,
    int startIndex,
    int length)
  {
    throw new NotSupportedException(nameof (LoadBinarySegmentFromFileSystem));
  }

  public bool HasResourceGroup(string resourceGroupName)
  {
    throw new NotSupportedException(nameof (HasResourceGroup));
  }

  public IResourceGroup GetResourceGroup()
  {
    throw new NotSupportedException(nameof (GetResourceGroup));
  }

  public IResourceGroup GetResourceGroup(string resourceGroupName)
  {
    throw new NotSupportedException(nameof (GetResourceGroup));
  }

  public IResourceGroup[] GetAllResourceGroups()
  {
    throw new NotSupportedException(nameof (GetAllResourceGroups));
  }

  public void GetAllResourceGroups(List<IResourceGroup> results)
  {
    throw new NotSupportedException(nameof (GetAllResourceGroups));
  }

  public IResourceGroupCollection GetResourceGroupCollection(params string[] resourceGroupNames)
  {
    throw new NotSupportedException(nameof (GetResourceGroupCollection));
  }

  public IResourceGroupCollection GetResourceGroupCollection(List<string> resourceGroupNames)
  {
    throw new NotSupportedException(nameof (GetResourceGroupCollection));
  }

  public void UnloadUnusedAssets()
  {
  }

  private bool HasFile(string assetName) => true;

  private bool HasCachedAsset(string assetName)
  {
    return this.m_EnableCachedAssets && !string.IsNullOrEmpty(assetName) && this.m_CachedAssets.ContainsKey(assetName);
  }

  private UnityEngine.Object GetCachedAsset(string assetName)
  {
    if (!this.m_EnableCachedAssets)
      return (UnityEngine.Object) null;
    if (string.IsNullOrEmpty(assetName))
      return (UnityEngine.Object) null;
    UnityEngine.Object @object = (UnityEngine.Object) null;
    return this.m_CachedAssets.TryGetValue(assetName, out @object) ? @object : (UnityEngine.Object) null;
  }

  [StructLayout(LayoutKind.Auto)]
  private struct LoadAssetInfo(
    string assetName,
    System.Type assetType,
    int priority,
    DateTime startTime,
    float delaySeconds,
    LoadAssetCallbacks loadAssetCallbacks,
    object userData)
  {
    private readonly string m_AssetName = assetName;
    private readonly System.Type m_AssetType = assetType;
    private readonly int m_Priority = priority;
    private readonly DateTime m_StartTime = startTime;
    private readonly float m_DelaySeconds = delaySeconds;
    private readonly LoadAssetCallbacks m_LoadAssetCallbacks = loadAssetCallbacks;
    private readonly object m_UserData = userData;

    public string AssetName => this.m_AssetName;

    public System.Type AssetType => this.m_AssetType;

    public int Priority => this.m_Priority;

    public DateTime StartTime => this.m_StartTime;

    public float DelaySeconds => this.m_DelaySeconds;

    public LoadAssetCallbacks LoadAssetCallbacks => this.m_LoadAssetCallbacks;

    public object UserData => this.m_UserData;
  }

  [StructLayout(LayoutKind.Auto)]
  private struct LoadSceneInfo(
    AsyncOperation asyncOperation,
    string sceneAssetName,
    int priority,
    DateTime startTime,
    LoadSceneCallbacks loadSceneCallbacks,
    object userData)
  {
    private readonly AsyncOperation m_AsyncOperation = asyncOperation;
    private readonly string m_SceneAssetName = sceneAssetName;
    private readonly int m_Priority = priority;
    private readonly DateTime m_StartTime = startTime;
    private readonly LoadSceneCallbacks m_LoadSceneCallbacks = loadSceneCallbacks;
    private readonly object m_UserData = userData;

    public AsyncOperation AsyncOperation => this.m_AsyncOperation;

    public string SceneAssetName => this.m_SceneAssetName;

    public int Priority => this.m_Priority;

    public DateTime StartTime => this.m_StartTime;

    public LoadSceneCallbacks LoadSceneCallbacks => this.m_LoadSceneCallbacks;

    public object UserData => this.m_UserData;
  }

  [StructLayout(LayoutKind.Auto)]
  private struct UnloadSceneInfo(
    AsyncOperation asyncOperation,
    string sceneAssetName,
    UnloadSceneCallbacks unloadSceneCallbacks,
    object userData)
  {
    private readonly AsyncOperation m_AsyncOperation = asyncOperation;
    private readonly string m_SceneAssetName = sceneAssetName;
    private readonly UnloadSceneCallbacks m_UnloadSceneCallbacks = unloadSceneCallbacks;
    private readonly object m_UserData = userData;

    public AsyncOperation AsyncOperation => this.m_AsyncOperation;

    public string SceneAssetName => this.m_SceneAssetName;

    public UnloadSceneCallbacks UnloadSceneCallbacks => this.m_UnloadSceneCallbacks;

    public object UserData => this.m_UserData;
  }
}
