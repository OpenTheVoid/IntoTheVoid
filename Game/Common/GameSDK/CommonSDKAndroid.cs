// Decompiled with JetBrains decompiler
// Type: Common.GameSDK.CommonSDKAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Common.GameSDK;

public class CommonSDKAndroid
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;
  private AndroidJavaClass sdkClass;

  public void Init()
  {
    this.activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
    AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.jinzhangshu.common.GetDeviceInfo");
    Debug.Log((object) ("sdkClass : " + androidJavaClass?.ToString()));
    this.sdk = androidJavaClass.CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
  }

  public void GetOAID(IOAIDListener callback)
  {
    this.sdk.Call("getOAID", new object[2]
    {
      (object) this.activity,
      (object) new OAIDListener(callback)
    });
  }
}
