// Decompiled with JetBrains decompiler
// Type: PathUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class PathUtils
{
  public static string CreatePlatformPath(string path)
  {
    string[] strArray = path.Split('/');
    string path1 = "";
    if (strArray.Length != 0)
      path1 = strArray[0];
    for (int index = 1; index < strArray.Length; ++index)
    {
      if (strArray[index] != "")
        path1 = Path.Combine(path1, strArray[index]);
    }
    return path1;
  }

  public static string CutPath(
    string fullPath,
    string cutFolderName,
    bool returnLatterPart = true,
    bool includeCutFolderName = false)
  {
    fullPath = fullPath.Replace("\\", "/");
    if (!fullPath.Contains(cutFolderName))
      return fullPath;
    return fullPath.Contains(cutFolderName + "/") ? (returnLatterPart ? (includeCutFolderName ? cutFolderName + fullPath.Split(new string[1]
    {
      cutFolderName
    }, StringSplitOptions.None)[1] : fullPath.Split(new string[1]
    {
      cutFolderName + "/"
    }, StringSplitOptions.None)[1]) : (includeCutFolderName ? fullPath.Split(new string[1]
    {
      cutFolderName
    }, StringSplitOptions.None)[0] + cutFolderName : fullPath.Split(new string[1]
    {
      cutFolderName + "/"
    }, StringSplitOptions.None)[0])) : (returnLatterPart ? (includeCutFolderName ? cutFolderName + fullPath.Split(new string[1]
    {
      cutFolderName
    }, StringSplitOptions.None)[1] : fullPath.Split(new string[1]
    {
      cutFolderName
    }, StringSplitOptions.None)[1]) : (includeCutFolderName ? fullPath.Split(new string[1]
    {
      cutFolderName
    }, StringSplitOptions.None)[0] + cutFolderName : fullPath.Split(new string[1]
    {
      cutFolderName
    }, StringSplitOptions.None)[0]));
  }

  public static string GetSpecialPath(string assetPath, SpecialPathType type)
  {
    string specialPath = assetPath;
    switch (type)
    {
      case SpecialPathType.Resources:
        specialPath = $"{Application.dataPath}/Resources/{specialPath}";
        break;
      case SpecialPathType.Persistent:
        specialPath = $"{Application.persistentDataPath}/{specialPath}";
        break;
      case SpecialPathType.StreamingAssets:
        specialPath = $"{Application.streamingAssetsPath}/{specialPath}";
        break;
    }
    return specialPath;
  }

  public static string GetExtension(string path) => Path.GetExtension(path);

  public static string RemoveExtension(string path)
  {
    string str = path;
    if (Path.HasExtension(path))
      str = Path.ChangeExtension(path, (string) null);
    return str;
  }

  public static string[] RemovePathWithEnds(string[] paths, string[] endsWith)
  {
    if (endsWith == null && endsWith.Length == 0)
      return paths;
    List<string> stringList1 = new List<string>();
    List<string> stringList2 = new List<string>((IEnumerable<string>) endsWith);
    for (int index = 0; index < paths.Length; ++index)
    {
      string str = Path.GetExtension(paths[index]);
      if (!stringList2.Contains(str))
        stringList1.Add(paths[index]);
    }
    return stringList1.ToArray();
  }

  public static string[] GetDirectoryFilePath(
    string path,
    string[] endsWith = null,
    bool isIncludeChildFolder = true)
  {
    List<string> stringList = new List<string>();
    if (!Directory.Exists(path))
    {
      Debug.LogError((object) ("不存在目录：" + path));
      return new string[0];
    }
    if (isIncludeChildFolder)
    {
      foreach (string directory in Directory.GetDirectories(path))
      {
        string[] directoryFilePath = PathUtils.GetDirectoryFilePath(directory, endsWith);
        stringList.AddRange((IEnumerable<string>) directoryFilePath);
      }
    }
    foreach (string file in Directory.GetFiles(path))
    {
      string path1 = file.Replace("\\", "/");
      string str = Path.GetExtension(path1);
      if (endsWith != null && endsWith.Length != 0)
      {
        for (int index = 0; index < endsWith.Length; ++index)
        {
          if (str.Equals(endsWith[index]))
          {
            stringList.Add(path1);
            break;
          }
        }
      }
      else
        stringList.Add(path1);
    }
    return stringList.ToArray();
  }

  public static string[] GetDirectoryFileNames(
    string path,
    string[] endsWith,
    bool isNeedExtension = false,
    bool isIncludeChildFolder = true)
  {
    string[] directoryFilePath = PathUtils.GetDirectoryFilePath(path, endsWith, isIncludeChildFolder);
    List<string> stringList = new List<string>();
    for (int index = 0; index < directoryFilePath.Length; ++index)
    {
      if (isNeedExtension)
        stringList.Add(Path.GetFileName(directoryFilePath[index]));
      else
        stringList.Add(Path.GetFileNameWithoutExtension(directoryFilePath[index]));
    }
    return stringList.ToArray();
  }

  public static List<Component> GetAllComponent<T>(
    string path,
    string[] endsWith,
    bool isNeedExtension = false,
    bool isIncludeChildFolder = true)
    where T : MonoBehaviour
  {
    return (List<Component>) null;
  }

  public static string[] GetDirectorys(string path, bool isIncludeChildFolder = true)
  {
    List<string> stringList = new List<string>();
    if (Directory.Exists(path))
    {
      string[] directories = Directory.GetDirectories(path);
      stringList.AddRange((IEnumerable<string>) directories);
      if (isIncludeChildFolder)
      {
        for (int index = 0; index < directories.Length; ++index)
        {
          string[] directorys = PathUtils.GetDirectorys(directories[index]);
          stringList.AddRange((IEnumerable<string>) directorys);
        }
      }
    }
    return stringList.ToArray();
  }

  public static string GetFileName(string path)
  {
    string fileName = "";
    try
    {
      fileName = Path.GetFileName(path);
    }
    catch
    {
      path = path.Replace("\\", "/");
      if (!path.Contains("/"))
        return path;
      string[] strArray = path.Split(new string[1]{ "/" }, StringSplitOptions.None);
      if (strArray.Length != 0)
        return strArray[strArray.Length - 1];
    }
    return fileName;
  }
}
