// Decompiled with JetBrains decompiler
// Type: Mobile4399.GameSDK.ILoginListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace Mobile4399.GameSDK;

public interface ILoginListener
{
  void onSuccess(Mobile4399AccountInfo userInfo);

  void onFailure(int code, string message);

  void onLogout(bool fromUserCenter);

  void onSwitchUserAccount(bool fromUserCenter, Mobile4399AccountInfo userInfo);

  void onSwitchUserAccountInGame(bool success, int code, Mobile4399AccountInfo userInfo);
}
