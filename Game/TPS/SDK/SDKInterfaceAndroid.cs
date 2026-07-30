// Decompiled with JetBrains decompiler
// Type: TPS.SDK.SDKInterfaceAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.SDK;

public class SDKInterfaceAndroid : RoRSDKInterfaceBase
{
  private AndroidJavaObject jo;

  public SDKInterfaceAndroid()
  {
    using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
      this.jo = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
    if (!((UnityEngine.Object) UnityEngine.Object.FindObjectOfType<RoRAndroidSDKCallback>() == (UnityEngine.Object) null))
      return;
    new GameObject("(AndroidSDKCallback)").AddComponent<RoRAndroidSDKCallback>();
  }

  private T SDKCall<T>(string method, params object[] param)
  {
    try
    {
      return this.jo.Call<T>(method, param);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    return default (T);
  }

  private void SDKCall(string method, params object[] param)
  {
    try
    {
      this.jo.Call("runOnUiThread", new object[1]
      {
        (object) (AndroidJavaRunnable) (() => this.jo.Call(method, param))
      });
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("=============================" + ex?.ToString()));
    }
  }

  public override int GetScreenDisplayCutout()
  {
    try
    {
      Debug.Log((object) " 调用Android getScreenDisplayCutout");
      return this.SDKCall<int>("getScreenDisplayCutout");
    }
    catch
    {
      return 0;
    }
  }
}
