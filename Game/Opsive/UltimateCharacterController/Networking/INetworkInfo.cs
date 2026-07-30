// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Networking.INetworkInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace Opsive.UltimateCharacterController.Networking;

public interface INetworkInfo
{
  bool IsServerAuthoritative();

  bool IsServer();

  bool IsLocalPlayer();
}
