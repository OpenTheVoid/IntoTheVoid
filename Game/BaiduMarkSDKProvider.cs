// Decompiled with JetBrains decompiler
// Type: BaiduMarkSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class BaiduMarkSDKProvider : MarkSdkInterface
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public void Init()
  {
    this.activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
    AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.jinzhangshu.baidu.BaiduAdSDKManager");
    Debug.Log((object) ("sdkClass : " + androidJavaClass?.ToString()));
    this.sdk = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
    this.sdk.Call("init", new object[1]
    {
      (object) this.activity
    });
    Debug.Log((object) "sdkInit");
  }

  public void SetTrack(string name, string jsonData)
  {
    Debug.Log((object) $"SetTrack:{name}_{jsonData}");
    this.sdk.Call("logAction", new object[2]
    {
      (object) name,
      (object) jsonData
    });
  }

  public void SetLog(bool sign)
  {
    this.sdk.Call("setPrintLog", new object[1]
    {
      (object) sign
    });
  }
}
