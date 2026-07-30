// Decompiled with JetBrains decompiler
// Type: TPS.Framework.XLua.Loaders.DecodableLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TPS.Framework.Security.Cryptography;
using UnityEngine;
using YooAsset;

#nullable disable
namespace TPS.Framework.XLua.Loaders;

public class DecodableLoader : PathLoaderBase
{
  private IDecryptor decryptor;
  private Dictionary<string, TextAsset> luaDic = new Dictionary<string, TextAsset>();

  public DecodableLoader(IDecryptor decryptor = null)
    : base("")
  {
    this.decryptor = decryptor;
    this.PreLoadLua();
  }

  public void PreLoadLua()
  {
    this.luaDic.Clear();
    ResourcePackage package = YooAssets.GetPackage("intothevoid");
    foreach (AssetInfo assetInfo in package.GetAssetInfos("luaByte"))
    {
      string assetPath = assetInfo.AssetPath;
      AssetHandle assetHandle = package.LoadAssetSync<TextAsset>(assetPath);
      if (assetHandle.IsDone)
        this.luaDic.Add(assetPath, assetHandle.AssetObject as TextAsset);
    }
  }

  protected override byte[] Load(ref string path)
  {
    if (!path.StartsWith("Lua"))
      return (byte[]) null;
    byte[] numArray = (byte[]) null;
    try
    {
      path = new Regex("Lua").Replace(path, "LuaBytes", 1);
      TextAsset textAsset = this.LoadText(this.GetFullname(path));
      if ((UnityEngine.Object) textAsset != (UnityEngine.Object) null)
        numArray = this.decryptor.Decrypt(textAsset.bytes);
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
    string str = $"Assets/ABResources/Base/{loadPath}.bytes";
    return this.luaDic.ContainsKey(str) && (UnityEngine.Object) this.luaDic[str] != (UnityEngine.Object) null ? this.luaDic[str] : ResourceManager.LoadAssetSync<TextAsset>(str);
  }
}
