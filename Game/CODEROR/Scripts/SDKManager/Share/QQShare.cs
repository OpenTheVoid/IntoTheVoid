// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Share.QQShare
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.SDKManager.Share;

public abstract class QQShare
{
  public abstract void InitializeQQ();

  public abstract void ShareTextToQQ(string text, QQShareType type);

  public abstract void ShareImageToQQ(string imagePath, QQShareType type);

  public abstract void ShareLinkToQQ(
    string title,
    string description,
    string url,
    QQShareType type);
}
