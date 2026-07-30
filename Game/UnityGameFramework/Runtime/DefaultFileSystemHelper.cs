// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultFileSystemHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.FileSystem;
using System;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultFileSystemHelper : FileSystemHelperBase
{
  private const string AndroidFileSystemPrefixString = "jar:";

  public override FileSystemStream CreateFileSystemStream(
    string fullPath,
    FileSystemAccess access,
    bool createNew)
  {
    return fullPath.StartsWith("jar:", StringComparison.Ordinal) ? (FileSystemStream) new AndroidFileSystemStream(fullPath, access, createNew) : (FileSystemStream) new CommonFileSystemStream(fullPath, access, createNew);
  }
}
