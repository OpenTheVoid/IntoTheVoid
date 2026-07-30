// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Share.WeiboShareAndroid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Share;

public class WeiboShareAndroid : WeiboShare
{
  private AndroidJavaClass _androidJavaClass;
  private AndroidJavaObject _androidJavaObject;
  private AndroidJavaClass _androidManager;

  public override void InitializeWeibo()
  {
  }

  public override void ShareTextToWeibo(string text)
  {
  }

  public override void ShareImageToWeibo(string imagePath)
  {
  }

  public override void ShareLinkToWeibo(string title, string description, string url)
  {
    throw new NotImplementedException();
  }
}
