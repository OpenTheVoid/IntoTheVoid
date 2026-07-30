// Decompiled with JetBrains decompiler
// Type: Honor.GameSDK.HonorAccountInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Honor.GameSDK;

[Serializable]
public class HonorAccountInfo
{
  [Header("用户身份信息")]
  public string token;
  public string openId;
  public string unionId;
  [Header("用户基本信息")]
  public string displayName;
  public string headPictureURL;
  [Header("用户状态信息")]
  public bool isAdult;
  public bool hasRealName;

  public HonorAccountInfo()
  {
    this.token = string.Empty;
    this.openId = string.Empty;
    this.unionId = string.Empty;
    this.displayName = string.Empty;
    this.headPictureURL = string.Empty;
    this.isAdult = false;
    this.hasRealName = false;
  }

  public static HonorAccountInfo FromJson(string jsonString)
  {
    try
    {
      return JsonUtility.FromJson<HonorAccountInfo>(jsonString);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("解析用户信息JSON失败: " + ex.Message));
      return new HonorAccountInfo();
    }
  }

  public string ToJson() => JsonUtility.ToJson((object) this, true);

  public bool IsValid()
  {
    return !string.IsNullOrEmpty(this.token) && !string.IsNullOrEmpty(this.openId) && !string.IsNullOrEmpty(this.unionId);
  }

  public void Clear()
  {
    this.token = string.Empty;
    this.openId = string.Empty;
    this.unionId = string.Empty;
    this.displayName = string.Empty;
    this.headPictureURL = string.Empty;
    this.isAdult = false;
    this.hasRealName = false;
  }

  public override string ToString()
  {
    return $"HonorAccountInfo [OpenId: {this.openId}, UnionId: {this.unionId}, DisplayName: {this.displayName}, IsAdult: {this.isAdult}, HasRealName: {this.hasRealName}]";
  }
}
