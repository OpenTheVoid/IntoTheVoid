// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Share.WeChatShareAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Share;

public class WeChatShareAndroid : WeChatShare
{
  private AndroidJavaClass _androidJavaClass;
  private AndroidJavaObject _androidJavaObject;
  private AndroidJavaClass _androidPayManager;

  public override void InitializeWeChat()
  {
  }

  public override void ShareTextToWeChat(string text, WechatShareType type)
  {
  }

  public override void ShareImageToWeChat(string imagePath, WechatShareType type)
  {
  }

  public override void ShareLinkToWeChat(
    string title,
    string description,
    string url,
    WechatShareType type)
  {
  }
}
