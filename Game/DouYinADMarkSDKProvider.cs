// Decompiled with JetBrains decompiler
// Type: DouYinADMarkSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using LitJson;
using System;
using UnityEngine;

#nullable disable
public class DouYinADMarkSDKProvider : MarkSdkInterface
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public void Init()
  {
    this.sdk = new AndroidJavaClass("com.jinzhangshu.douyin.DouYinAdSDKManager").CallStatic<AndroidJavaObject>("getInstance", Array.Empty<object>());
    Debug.Log((object) "sdkInit");
  }

  public void SetTrack(string name, string jsonData)
  {
    Debug.Log((object) $"SetTrack:{name}_{jsonData}");
    try
    {
      Debug.Log((object) $"SetTrack:{name}_{jsonData}");
      JsonData jsonData1 = JsonMapper.ToObject(jsonData);
      if (name == BuryingPointContent.REGISTER)
      {
        string id = "";
        if (jsonData1["uid"] != null)
          id = jsonData1["uid"].ToString();
        this.Register(id);
      }
      else
      {
        if (!(name == BuryingPointContent.PURCHASE))
          return;
        int currencyAmount = 0;
        string contentName = "";
        string contentId = "";
        if (jsonData1["money"] != null)
          currencyAmount = (int) jsonData1["money"];
        if (jsonData1["outOrderNo"] != null)
          contentName = jsonData1["outOrderNo"].ToString();
        if (jsonData1["shopItemID"] != null)
          contentId = jsonData1["shopItemID"].ToString();
        this.Purchase("game", contentName, contentId, "0", currencyAmount);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
    }
  }

  public void SetLog(bool sign)
  {
  }

  public void Register(string id)
  {
    this.sdk.Call("register", new object[1]{ (object) id });
  }

  public void Purchase(
    string contentType,
    string contentName,
    string contentId,
    string paymentChannel,
    int currencyAmount)
  {
    this.sdk.Call("purchase", new object[5]
    {
      (object) contentType,
      (object) contentName,
      (object) contentId,
      (object) paymentChannel,
      (object) currencyAmount
    });
  }

  public void CustomEvent(string name, string jsonStr)
  {
    this.sdk.Call("customEvent", new object[2]
    {
      (object) name,
      (object) jsonStr
    });
  }
}
