// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Share.QQShareAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Share;

public class QQShareAndroid : QQShare
{
  private AndroidJavaClass _androidJavaClass;
  private AndroidJavaObject _androidJavaObject;
  private AndroidJavaClass _androidQQHelper;

  public override void InitializeQQ()
  {
  }

  public override void ShareTextToQQ(string text, QQShareType type)
  {
  }

  public override void ShareImageToQQ(string imagePath, QQShareType type)
  {
  }

  public override void ShareLinkToQQ(
    string title,
    string description,
    string url,
    QQShareType type)
  {
  }
}
