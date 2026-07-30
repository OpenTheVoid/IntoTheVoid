// Decompiled with JetBrains decompiler
// Type: Mobile4399.GameSDK.ISDKInitListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace Mobile4399.GameSDK;

public interface ISDKInitListener
{
  void onSuccess(bool isLogin, Mobile4399AccountInfo info);

  void onExit();
}
