// Decompiled with JetBrains decompiler
// Type: StreamingAssetsHelper
// Assembly: GameStart, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 203043D4-A907-4C6D-BD0E-8587AF193B2B
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\Solution\_AotAssemblies\GameStart.dll

using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using YooAsset;

#nullable disable
public sealed class StreamingAssetsHelper
{
  private static bool _isInit = false;
  private static bool _verifyStarted = false;
  private static bool _verifyCompleted = false;
  private static readonly Dictionary<string, StreamingAssetsHelper.PackageQuery> _packages = new Dictionary<string, StreamingAssetsHelper.PackageQuery>(10);
  private static readonly Dictionary<string, HashSet<string>> _missingByPackage = new Dictionary<string, HashSet<string>>(10);
  private static readonly object _lockObj = new object();

  public static void Init()
  {
    if (StreamingAssetsHelper._isInit)
      return;
    StreamingAssetsHelper._isInit = true;
    BuildinFileManifest buildinFileManifest = Resources.Load<BuildinFileManifest>("BuildinFileManifest");
    if ((Object) buildinFileManifest != (Object) null)
    {
      foreach (BuildinFileManifest.Element buildinFile in buildinFileManifest.BuildinFiles)
      {
        StreamingAssetsHelper.PackageQuery packageQuery;
        if (!StreamingAssetsHelper._packages.TryGetValue(buildinFile.PackageName, out packageQuery))
        {
          packageQuery = new StreamingAssetsHelper.PackageQuery();
          StreamingAssetsHelper._packages.Add(buildinFile.PackageName, packageQuery);
        }
        packageQuery.Elements.Add(buildinFile.FileName, buildinFile);
      }
    }
    bool flag1 = Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor;
    if (!(!StreamingAssetsHelper._verifyStarted & flag1))
      return;
    StreamingAssetsHelper._verifyStarted = true;
    ThreadPool.QueueUserWorkItem((WaitCallback) (_ =>
    {
      string path1 = Path.Combine(Application.streamingAssetsPath, "intothevoid");
      foreach (KeyValuePair<string, StreamingAssetsHelper.PackageQuery> package in StreamingAssetsHelper._packages)
      {
        string key1 = package.Key;
        StreamingAssetsHelper.PackageQuery packageQuery = package.Value;
        List<string> stringList = new List<string>();
        foreach (KeyValuePair<string, BuildinFileManifest.Element> element in packageQuery.Elements)
        {
          string str1 = $"{key1}/{element.Key}";
          string str2 = Path.Combine(path1, key1, element.Key);
          bool flag2 = File.Exists(str2);
          bool flag3 = true;
          if (flag2)
          {
            if (GameQueryServices.CompareFileCRC)
            {
              try
              {
                flag3 = HashUtility.FileCRC32(str2) == element.Value.FileCRC32;
              }
              catch
              {
                flag3 = false;
              }
            }
          }
          if (!flag2 || !flag3)
          {
            stringList.Add(element.Key);
            lock (StreamingAssetsHelper._lockObj)
            {
              HashSet<string> stringSet;
              if (!StreamingAssetsHelper._missingByPackage.TryGetValue(key1, out stringSet))
              {
                stringSet = new HashSet<string>();
                StreamingAssetsHelper._missingByPackage.Add(key1, stringSet);
              }
              stringSet.Add(element.Key);
            }
          }
        }
        if (stringList.Count > 0)
        {
          foreach (string key2 in stringList)
            packageQuery.Elements.Remove(key2);
        }
      }
      StreamingAssetsHelper._verifyCompleted = true;
    }));
  }

  public static bool FileExists(string packageName, string fileName, string fileCRC32)
  {
    if (!StreamingAssetsHelper._isInit)
      StreamingAssetsHelper.Init();
    lock (StreamingAssetsHelper._lockObj)
    {
      HashSet<string> stringSet;
      if (StreamingAssetsHelper._missingByPackage.TryGetValue(packageName, out stringSet))
      {
        if (stringSet.Contains(fileName))
          return false;
      }
    }
    StreamingAssetsHelper.PackageQuery packageQuery;
    BuildinFileManifest.Element element;
    if (!StreamingAssetsHelper._packages.TryGetValue(packageName, out packageQuery) || !packageQuery.Elements.TryGetValue(fileName, out element))
      return false;
    return !GameQueryServices.CompareFileCRC || element.FileCRC32 == fileCRC32;
  }

  private class PackageQuery
  {
    public readonly Dictionary<string, BuildinFileManifest.Element> Elements = new Dictionary<string, BuildinFileManifest.Element>(1000);
  }
}
