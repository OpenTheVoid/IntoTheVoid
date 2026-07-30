// Decompiled with JetBrains decompiler
// Type: ResourceIOTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
public class ResourceIOTool : MonoBehaviour
{
  private static ResourceIOTool instance;
  private LoadState m_loadState = new LoadState();

  public static ResourceIOTool GetInstance()
  {
    if ((UnityEngine.Object) ResourceIOTool.instance == (UnityEngine.Object) null)
    {
      GameObject target = new GameObject();
      target.name = "ResourceIO";
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) target);
      ResourceIOTool.instance = target.AddComponent<ResourceIOTool>();
    }
    return ResourceIOTool.instance;
  }

  public static string ReadStringByFile(string path)
  {
    StringBuilder stringBuilder = new StringBuilder();
    try
    {
      if (!File.Exists(path))
      {
        Debug.Log((object) ("path dont exists ! : " + path));
        return "";
      }
      StreamReader streamReader = File.OpenText(path);
      stringBuilder.Append(streamReader.ReadToEnd());
      streamReader.Close();
      streamReader.Dispose();
    }
    catch (Exception ex)
    {
      Debug.Log((object) ("Load text fail ! message:" + ex.Message));
    }
    return stringBuilder.ToString();
  }

  public static string ReadStringByResource(string path)
  {
    path = FileTool.RemoveExpandName(path);
    TextAsset textAsset = (TextAsset) Resources.Load(path);
    return (UnityEngine.Object) textAsset == (UnityEngine.Object) null ? "" : textAsset.text;
  }

  public void MonoLoadMethod(string path, System.Type resType, LoadCallBack callback)
  {
    this.StartCoroutine(this.MonoLoadByResourcesAsync(path, resType, callback));
  }

  public IEnumerator MonoLoadByResourcesAsync(string path, System.Type resType, LoadCallBack callback)
  {
    ResourceRequest status = (ResourceRequest) null;
    try
    {
      status = !(resType == (System.Type) null) ? Resources.LoadAsync(path, resType) : Resources.LoadAsync(path);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
      this.m_loadState.isDone = true;
      this.m_loadState.progress = 1f;
      callback(this.m_loadState, (object) null);
      yield break;
    }
    while (!status.isDone)
    {
      this.m_loadState.UpdateProgress(status);
      callback(this.m_loadState, (object) null);
      yield return (object) 0;
    }
    this.m_loadState.UpdateProgress(status);
    callback(this.m_loadState, (object) status.asset);
  }

  public static void AssetsBundleLoadAsync(string path, AssetBundleLoadCallBack callback)
  {
    ResourceIOTool.GetInstance().MonoLoadAssetsBundleMethod(path, callback);
  }

  public void MonoLoadAssetsBundleMethod(string path, AssetBundleLoadCallBack callback)
  {
    this.StartCoroutine(this.MonoLoadByAssetsBundleAsync(path, callback));
  }

  public IEnumerator MonoLoadByAssetsBundleAsync(string path, AssetBundleLoadCallBack callback)
  {
    AssetBundleCreateRequest status = AssetBundle.LoadFromFileAsync(path);
    LoadState loadState = new LoadState();
    while (!status.isDone)
    {
      loadState.UpdateProgress(status);
      callback(loadState, (AssetBundle) null);
      yield return (object) 0;
    }
    if ((UnityEngine.Object) status.assetBundle != (UnityEngine.Object) null)
      status.assetBundle.name = path;
    loadState.UpdateProgress(status);
    callback(loadState, status.assetBundle);
  }

  public static void WriteStringByFile(string path, string content)
  {
    byte[] bytes = Encoding.GetEncoding("UTF-8").GetBytes(content);
    ResourceIOTool.CreateFile(path, bytes);
  }

  public static void WriteTexture2DByFile(string path, Texture2D texture)
  {
    byte[] png = ImageConversion.EncodeToPNG(texture);
    ResourceIOTool.CreateFile(path, png);
  }

  public static void DeleteFile(string path)
  {
    if (File.Exists(path))
      File.Delete(path);
    else
      Debug.Log((object) $"File:[{path}] dont exists");
  }

  public static void CreateFile(string path, byte[] byt)
  {
    try
    {
      FileTool.CreatFilePath(path);
      File.WriteAllBytes(path, byt);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("File Create Fail! \n" + ex.Message));
    }
  }
}
