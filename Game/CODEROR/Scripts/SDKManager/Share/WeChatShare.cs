// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Share.WeChatShare
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.SDKManager.Share;

public abstract class WeChatShare
{
  public abstract void InitializeWeChat();

  public abstract void ShareTextToWeChat(string text, WechatShareType type);

  public abstract void ShareImageToWeChat(string imagePath, WechatShareType type);

  public abstract void ShareLinkToWeChat(
    string title,
    string description,
    string url,
    WechatShareType type);
}
