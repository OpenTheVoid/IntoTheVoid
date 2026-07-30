// Decompiled with JetBrains decompiler
// Type: DouYinDataLinkSDKProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using LitJson;
using System;
using TPS.Lua;
using UnityEngine;

#nullable disable
public class DouYinDataLinkSDKProvider : MarkSdkInterface
{
  private AndroidJavaObject activity;
  private AndroidJavaObject sdk;

  public void Init() => Debug.Log((object) "sdkInit");

  public void SetTrack(string name, string jsonData)
  {
    try
    {
      Debug.Log((object) $"SetTrack:{name}_{jsonData}");
      JsonData jsonData1 = JsonMapper.ToObject(jsonData);
      if (name == BuryingPointContent.REGISTER)
      {
        string gameUserId = "";
        if (jsonData1["uid"] != null)
          gameUserId = jsonData1["uid"].ToString();
        this.AccountRegister(gameUserId);
      }
      else if (name == BuryingPointContent.PURCHASE)
      {
        int totalAmount = 0;
        string gameOrderId = "";
        string productId = "";
        if (jsonData1["money"] != null)
          totalAmount = (int) jsonData1["money"];
        if (jsonData1["outOrderNo"] != null)
          gameOrderId = jsonData1["outOrderNo"].ToString();
        if (jsonData1["shopItemID"] != null)
          productId = jsonData1["shopItemID"].ToString();
        this.Purchase(LuaCSharpBridgeUtil.GetUserUid(), "", gameOrderId, totalAmount, productId, "", "");
      }
      else
      {
        if (!(name == BuryingPointContent.LOGIN))
          return;
        string gameUserId = "";
        if (jsonData1["uid"] != null)
          gameUserId = jsonData1["uid"].ToString();
        this.AccountLogin(gameUserId, 0L);
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
    }
  }

  public void SetLog(bool jsonData)
  {
  }

  public void AccountRegister(string gameUserId)
  {
  }

  public void AccountLogin(string gameUserId, long gameUserLastLoginTime)
  {
  }

  public void RoleRegister(string gameUserId, string gameRoleId)
  {
  }

  public void RoleLogin(string gameUserId, string gameRoleId, long gameUserLastLoginTime)
  {
  }

  public void Purchase(
    string gameUserId,
    string gameRoleId,
    string gameOrderId,
    int totalAmount,
    string productId,
    string productName,
    string productDesc)
  {
  }
}
