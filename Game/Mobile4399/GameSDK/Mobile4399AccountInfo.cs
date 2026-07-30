// Decompiled with JetBrains decompiler
// Type: Mobile4399.GameSDK.Mobile4399AccountInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Mobile4399.GameSDK;

[Serializable]
public class Mobile4399AccountInfo
{
  [Header("用户基本信息")]
  public string uid;
  public string name;
  public string nick;
  public string state;
  public string phone;
  [Header("实名认证信息")]
  public bool idCheckedReal;
  public int idCardState;
  public bool idCardEditable;

  public Mobile4399AccountInfo()
  {
    this.uid = string.Empty;
    this.name = string.Empty;
    this.nick = string.Empty;
    this.state = string.Empty;
    this.phone = string.Empty;
    this.idCheckedReal = false;
    this.idCardState = 0;
    this.idCardEditable = false;
  }

  public static Mobile4399AccountInfo FromAndroidJavaObject(AndroidJavaObject userObject)
  {
    Mobile4399AccountInfo mobile4399AccountInfo = new Mobile4399AccountInfo();
    if (userObject != null)
    {
      try
      {
        mobile4399AccountInfo.uid = userObject.Get<string>("uid");
        mobile4399AccountInfo.name = userObject.Get<string>("name");
        mobile4399AccountInfo.nick = userObject.Get<string>("nick");
        mobile4399AccountInfo.state = userObject.Get<string>("state");
        mobile4399AccountInfo.phone = userObject.Get<string>("phone");
        mobile4399AccountInfo.idCheckedReal = userObject.Get<bool>("idCheckedReal");
        mobile4399AccountInfo.idCardState = userObject.Get<int>("idCardState");
        mobile4399AccountInfo.idCardEditable = userObject.Get<bool>("idCardEditable");
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ("从AndroidJavaObject创建账户信息时发生错误: " + ex.Message));
      }
    }
    return mobile4399AccountInfo;
  }

  public static Mobile4399AccountInfo FromJson(string jsonString)
  {
    try
    {
      return JsonUtility.FromJson<Mobile4399AccountInfo>(jsonString) ?? new Mobile4399AccountInfo();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("解析4399账户信息JSON失败: " + ex.Message));
      return new Mobile4399AccountInfo();
    }
  }

  public string ToJson() => JsonUtility.ToJson((object) this, true);

  public bool IsValid() => !string.IsNullOrEmpty(this.uid) && !string.IsNullOrEmpty(this.name);

  public void Clear()
  {
    this.uid = string.Empty;
    this.name = string.Empty;
    this.nick = string.Empty;
    this.state = string.Empty;
    this.phone = string.Empty;
    this.idCheckedReal = false;
    this.idCardState = 0;
    this.idCardEditable = false;
  }

  public string GetDisplayName() => string.IsNullOrEmpty(this.nick) ? this.name : this.nick;

  public string GetIdCardStateDescription()
  {
    switch (this.idCardState)
    {
      case 0:
        return "未认证";
      case 1:
        return "已认证";
      case 2:
        return "认证中";
      case 3:
        return "认证失败";
      default:
        return "未知状态";
    }
  }

  public override string ToString()
  {
    return $"Mobile4399AccountInfo [UID: {this.uid}, Name: {this.name}, Nick: {this.nick}, State: {this.state}, {$"Phone: {this.phone}, IdCheckedReal: {this.idCheckedReal}, IdCardState: {this.idCardState}, "}{$"IdCardEditable: {this.idCardEditable}]"}";
  }
}
