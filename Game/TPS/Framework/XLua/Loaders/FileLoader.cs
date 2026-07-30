// Decompiled with JetBrains decompiler
// Type: TPS.Framework.XLua.Loaders.FileLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;

#nullable disable
namespace TPS.Framework.XLua.Loaders;

public class FileLoader : PathLoaderBase
{
  private Dictionary<string, TextAsset> luaDic = new Dictionary<string, TextAsset>();

  public FileLoader()
    : base(".lua.txt")
  {
    this.PreLoadLua();
  }

  public FileLoader(string suffix)
    : base(suffix)
  {
  }

  public void PreLoadLua()
  {
    this.luaDic.Clear();
    ResourcePackage package = YooAssets.GetPackage("intothevoid");
    foreach (AssetInfo assetInfo in package.GetAssetInfos("lua"))
    {
      string assetPath = assetInfo.AssetPath;
      AssetHandle assetHandle = package.LoadAssetSync<TextAsset>(assetPath);
      if (assetHandle.IsDone)
        this.luaDic.Add(assetPath, assetHandle.AssetObject as TextAsset);
    }
  }

  protected override byte[] Load(ref string path)
  {
    if (path.EndsWith("emmy_core"))
      return (byte[]) null;
    if (!path.StartsWith("Lua"))
      return (byte[]) null;
    byte[] numArray = (byte[]) null;
    try
    {
      path = this.GetFullname(path);
      TextAsset textAsset = this.LoadText(path.Substring(0, path.LastIndexOf('.')));
      if ((UnityEngine.Object) textAsset != (UnityEngine.Object) null)
        numArray = textAsset.bytes;
      else
        LogManager.LogError("[LuaLoad]=>dont find lua file:" + path);
    }
    catch (Exception ex)
    {
      LogManager.LuaLogError($"LuaLoader error :{ex}");
    }
    return numArray;
  }

  public TextAsset LoadText(string loadPath)
  {
    string str = $"Assets/ABResources/{loadPath}.txt";
    return this.luaDic.ContainsKey(str) && (UnityEngine.Object) this.luaDic[str] != (UnityEngine.Object) null ? this.luaDic[str] : ResourceManager.LoadAssetSync<TextAsset>(str);
  }
}
