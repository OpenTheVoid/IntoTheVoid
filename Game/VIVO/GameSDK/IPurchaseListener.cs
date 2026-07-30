// Decompiled with JetBrains decompiler
// Type: VIVO.GameSDK.IPurchaseListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace VIVO.GameSDK;

public interface IPurchaseListener
{
  void onSuccess(string jsonstr);

  void onFailure();

  void onCancel();

  void onOther();

  void onMissOrder(string jsonstr);
}
