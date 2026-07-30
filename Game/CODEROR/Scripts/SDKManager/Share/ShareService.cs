// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Share.ShareService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Share;

public class ShareService
{
  private WeChatShare _wechatSDK;
  private WeiboShare _weiboSDK;
  private QQShare _qqShareSDK;
  private SaveToGalleryShare _saveToGalleryShare;

  public void InitShareSDKs()
  {
    this._wechatSDK?.InitializeWeChat();
    this._weiboSDK?.InitializeWeibo();
    this._qqShareSDK?.InitializeQQ();
  }

  public void SavePicture() => throw new NotImplementedException();

  public void ShareText(SharePlatform platform, string text)
  {
    switch (platform)
    {
      case SharePlatform.WeChatPeople:
        this._wechatSDK.ShareTextToWeChat(text, WechatShareType.friend);
        break;
      case SharePlatform.WeChatCircle:
        this._wechatSDK.ShareTextToWeChat(text, WechatShareType.circle);
        break;
      case SharePlatform.QPeople:
        this._qqShareSDK.ShareTextToQQ(text, QQShareType.friend);
        break;
      case SharePlatform.QZone:
        this._qqShareSDK.ShareTextToQQ(text, QQShareType.qzone);
        break;
      case SharePlatform.WeiBo:
        this._weiboSDK.ShareTextToWeibo(text);
        break;
      case SharePlatform.BiliBili:
        break;
      case SharePlatform.TapTap:
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (platform), (object) platform, (string) null);
    }
  }

  public void ShareImage(SharePlatform platform, string imagePath)
  {
    switch (platform)
    {
      case SharePlatform.WeChatPeople:
        this._wechatSDK.ShareImageToWeChat(imagePath, WechatShareType.friend);
        break;
      case SharePlatform.WeChatCircle:
        this._wechatSDK.ShareImageToWeChat(imagePath, WechatShareType.circle);
        break;
      case SharePlatform.QPeople:
        this._qqShareSDK.ShareImageToQQ(imagePath, QQShareType.friend);
        break;
      case SharePlatform.QZone:
        this._qqShareSDK.ShareImageToQQ(imagePath, QQShareType.qzone);
        break;
      case SharePlatform.WeiBo:
        this._weiboSDK.ShareImageToWeibo(imagePath);
        break;
      case SharePlatform.BiliBili:
        break;
      case SharePlatform.TapTap:
        break;
      case SharePlatform.SaveToGallery:
        this._saveToGalleryShare.Save(imagePath);
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (platform), (object) platform, (string) null);
    }
  }

  public void ShareVideo(SharePlatform platform, string videoPath)
  {
    switch (platform)
    {
      case SharePlatform.WeChatPeople:
        break;
      case SharePlatform.WeChatCircle:
        break;
      case SharePlatform.QPeople:
        break;
      case SharePlatform.QZone:
        break;
      case SharePlatform.WeiBo:
        break;
      case SharePlatform.BiliBili:
        break;
      case SharePlatform.TapTap:
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (platform), (object) platform, (string) null);
    }
  }
}
