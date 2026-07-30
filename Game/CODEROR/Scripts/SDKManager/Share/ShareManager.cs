// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.SDKManager.Share.ShareManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.SDKManager.Share;

public static class ShareManager
{
  public static ShareService ShareService { get; set; }

  public static void ShareServiceInit()
  {
    ShareManager.ShareService = new ShareService();
    Debug.Log((object) "ShareServiceInit called ShareServiceIOS");
    ShareManager.ShareService.InitShareSDKs();
  }
}
