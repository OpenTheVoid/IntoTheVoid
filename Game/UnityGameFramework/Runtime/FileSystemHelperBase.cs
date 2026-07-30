// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.FileSystemHelperBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.FileSystem;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public abstract class FileSystemHelperBase : MonoBehaviour, IFileSystemHelper
{
  public abstract FileSystemStream CreateFileSystemStream(
    string fullPath,
    FileSystemAccess access,
    bool createNew);
}
