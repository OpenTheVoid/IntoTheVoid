// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Share.WeiboShare
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.SDKManager.Share;

public abstract class WeiboShare
{
  public abstract void InitializeWeibo();

  public abstract void ShareTextToWeibo(string text);

  public abstract void ShareImageToWeibo(string imagePath);

  public abstract void ShareLinkToWeibo(string title, string description, string url);
}
