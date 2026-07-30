// Decompiled with JetBrains decompiler
// Type: TPS.Net.ProfileMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ProfileMsgProcessor
{
  [ResMethod]
  private void ProfileResponseCB(ProfileResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ProfileResponse, (object) response);
  }

  [ResMethod]
  private void GetProfileResponseCB(GetProfileResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetProfileResponse, (object) response);
  }

  [ResMethod]
  private void SetProfileCharacterResponseCB(SetProfileCharacterResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetProfileCharacterResponse, (object) response);
  }

  [ResMethod]
  private void SetAvatarResponseCB(SetAvatarResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetAvatarResponse, (object) response);
  }

  [ResMethod]
  private void SetNicknameResponseCB(SetNicknameResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetNicknameResponse, (object) response);
  }

  [ResMethod]
  private void SetUserIconFrameResponseCB(SetUserIconFrameResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetUserIconFrameResponse, (object) response);
  }

  [ResMethod]
  private void SetUserThemeResponseCB(SetUserThemeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetUserThemeResponse, (object) response);
  }

  [ResMethod]
  private void SetIntroduceResponseCB(SetIntroduceResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetIntroduceResponse, (object) response);
  }

  [ResMethod]
  private void SetUserIconResponseCB(SetUserIconResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetUserIconResponse, (object) response);
  }

  [ResMethod]
  private void SetUserTitleResponseCB(SetUserTitleResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetUserTitleResponse, (object) response);
  }
}
