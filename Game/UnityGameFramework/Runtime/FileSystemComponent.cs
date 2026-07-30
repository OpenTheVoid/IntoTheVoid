// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.FileSystemComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.FileSystem;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/File System")]
public sealed class FileSystemComponent : GameFrameworkComponent
{
  private IFileSystemManager m_FileSystemManager;
  [SerializeField]
  private string m_FileSystemHelperTypeName = "UnityGameFramework.Runtime.DefaultFileSystemHelper";
  [SerializeField]
  private FileSystemHelperBase m_CustomFileSystemHelper;

  public int Count => this.m_FileSystemManager.Count;

  protected override void Awake()
  {
    base.Awake();
    this.m_FileSystemManager = GameFrameworkEntry.GetModule<IFileSystemManager>();
    if (this.m_FileSystemManager == null)
    {
      Log.Fatal("File system manager is invalid.");
    }
    else
    {
      FileSystemHelperBase helper = Helper.CreateHelper<FileSystemHelperBase>(this.m_FileSystemHelperTypeName, this.m_CustomFileSystemHelper);
      if ((Object) helper == (Object) null)
      {
        Log.Error("Can not create fileSystem helper.");
      }
      else
      {
        helper.name = "FileSystem Helper";
        Transform transform = helper.transform;
        transform.SetParent(this.transform);
        transform.localScale = Vector3.one;
        this.m_FileSystemManager.SetFileSystemHelper((IFileSystemHelper) helper);
      }
    }
  }

  private void Start()
  {
  }

  public bool HasFileSystem(string fullPath) => this.m_FileSystemManager.HasFileSystem(fullPath);

  public IFileSystem GetFileSystem(string fullPath)
  {
    return this.m_FileSystemManager.GetFileSystem(fullPath);
  }

  public IFileSystem CreateFileSystem(
    string fullPath,
    FileSystemAccess access,
    int maxFileCount,
    int maxBlockCount)
  {
    return this.m_FileSystemManager.CreateFileSystem(fullPath, access, maxFileCount, maxBlockCount);
  }

  public IFileSystem LoadFileSystem(string fullPath, FileSystemAccess access)
  {
    return this.m_FileSystemManager.LoadFileSystem(fullPath, access);
  }

  public void DestroyFileSystem(IFileSystem fileSystem, bool deletePhysicalFile)
  {
    this.m_FileSystemManager.DestroyFileSystem(fileSystem, deletePhysicalFile);
  }

  public IFileSystem[] GetAllFileSystems() => this.m_FileSystemManager.GetAllFileSystems();

  public void GetAllFileSystems(List<IFileSystem> results)
  {
    this.m_FileSystemManager.GetAllFileSystems(results);
  }
}
