// Decompiled with JetBrains decompiler
// Type: TPS.Net.ScienceMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class ScienceMsgProcessor
{
  [ResMethod]
  private void FrameSkillLevelUpResponseCB(FrameSkillLevelUpResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FrameSkillLevelUpResponse, (object) response);
  }

  [ResMethod]
  private void FrameSetSlotSkillResponseCB(FrameSetSlotSkillResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FrameSetSlotSkillResponse, (object) response);
  }

  [ResMethod]
  private void FrameSkillRefreshResponseCB(FrameSkillRefreshResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FrameSkillRefreshResponse, (object) response);
  }

  [ResMethod]
  private void SmeltObjectResponseCB(SmeltObjectResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SmeltObjectResponse, (object) response);
  }

  [ResMethod]
  private void ScienceTreeInfoResponseCB(ScienceTreeInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ScienceTreeInfoResponse, (object) response);
  }

  [ResMethod]
  private void ScienceTreeActiveNodeResponseCB(ScienceTreeActiveNodeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ScienceTreeActiveNodeResponse, (object) response);
  }

  [ResMethod]
  private void ScienceTreeUsefulPushCB(ScienceTreeUsefulPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ScienceTreeUsefulPush, (object) response);
  }

  [ResMethod]
  private void WeaponSlotActiveResponseCB(WeaponSlotActiveResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WeaponSlotActiveResponse, (object) response);
  }

  [ResMethod]
  private void WeaponSwitchAttachmentResponseCB(WeaponSwitchAttachmentResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WeaponSwitchAttachmentResponse, (object) response);
  }

  [ResMethod]
  private void FrameSkillActiveResponseCB(FrameSkillActiveResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FrameSkillActiveResponse, (object) response);
  }
}
