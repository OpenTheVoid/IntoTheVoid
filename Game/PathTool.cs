// Decompiled with JetBrains decompiler
// Type: PathTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Text;
using UnityEngine;

#nullable disable
public class PathTool
{
  public static string GetPath(ResLoadLocation loadType)
  {
    StringBuilder stringBuilder = new StringBuilder();
    switch (loadType)
    {
      case ResLoadLocation.Resource:
      case ResLoadLocation.Streaming:
        stringBuilder.Append(Application.streamingAssetsPath);
        stringBuilder.Append("/");
        break;
      case ResLoadLocation.Persistent:
        stringBuilder.Append(Application.persistentDataPath);
        stringBuilder.Append("/");
        break;
      case ResLoadLocation.Catch:
        stringBuilder.Append(Application.temporaryCachePath);
        stringBuilder.Append("/");
        break;
      default:
        Debug.LogError((object) ("Type Error !" + loadType.ToString()));
        break;
    }
    return stringBuilder.ToString();
  }

  public static string GetAssetsBundlePersistentPath()
  {
    return Application.persistentDataPath + "/Resources/";
  }

  public static string GetAbsolutePath(ResLoadLocation loadType, string relativelyPath)
  {
    return PathTool.GetPath(loadType) + relativelyPath;
  }

  public static string GetRelativelyPath(string path, string fileName, string expandName)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append(path);
    stringBuilder.Append("/");
    stringBuilder.Append(fileName);
    stringBuilder.Append(".");
    stringBuilder.Append(expandName);
    return stringBuilder.ToString();
  }

  public static string GetDirectoryRelativePath(string DirectoryPath, string FullPath)
  {
    DirectoryPath = DirectoryPath.Replace("\\", "/");
    FullPath = FullPath.Replace("\\", "/");
    FullPath = FullPath.Replace(DirectoryPath, "");
    return FullPath;
  }
}
