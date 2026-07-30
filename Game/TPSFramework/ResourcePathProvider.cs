// Decompiled with JetBrains decompiler
// Type: TPSFramework.ResourcePathProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class ResourcePathProvider
{
  public static string resourcesListTextPath = "Assets/ABResources/Data/Json/Config/PCResourcesList.txt";
  private Dictionary<string, string> pcResourcePathMap = new Dictionary<string, string>();
  private bool isInitialized;

  private void InitializeResourcePathMap()
  {
    if (!LuaCSharpBridgeUtil.UsePcAsset() || this.isInitialized)
      return;
    if (this.pcResourcePathMap == null)
      this.pcResourcePathMap = new Dictionary<string, string>();
    this.pcResourcePathMap.Clear();
    TextAsset textAsset = ResourceManager.LoadAssetSync<TextAsset>(ResourcePathProvider.resourcesListTextPath);
    if ((UnityEngine.Object) textAsset != (UnityEngine.Object) null)
    {
      foreach (string str1 in textAsset.text.Split('\n', StringSplitOptions.None))
      {
        string str2 = str1.Trim();
        if (!string.IsNullOrEmpty(str2) && !str2.StartsWith("//"))
        {
          string[] strArray = str2.Split('|', StringSplitOptions.None);
          if (strArray.Length == 2)
            this.pcResourcePathMap[strArray[0].Trim()] = strArray[1].Trim();
        }
      }
    }
    else
      LogManager.LogError("未找到PC资源清单文件 (PCResourcesList)");
    this.isInitialized = true;
  }

  public string GetRelResourcePath(string originalPath)
  {
    if (!LuaCSharpBridgeUtil.UsePcAsset())
      return originalPath;
    if (!this.isInitialized)
      this.InitializeResourcePathMap();
    return CollectionExtensions.GetValueOrDefault<string, string>((IReadOnlyDictionary<string, string>) this.pcResourcePathMap, originalPath, originalPath);
  }

  public bool HasVersion(string originalPath)
  {
    if (!LuaCSharpBridgeUtil.UsePcAsset())
      return false;
    if (!this.isInitialized)
      this.InitializeResourcePathMap();
    return this.pcResourcePathMap.ContainsKey(originalPath);
  }
}
