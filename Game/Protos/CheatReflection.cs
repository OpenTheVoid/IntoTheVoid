// Decompiled with JetBrains decompiler
// Type: Protos.CheatReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class CheatReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgtDaGVhdC5wcm90bxIGcHJvdG9zGgpHYW1lLnByb3RvGgpTaG9wLnByb3RvGglNb2QucHJvdG8aC0V2ZW50LnByb3RvIicKFkNoZWF0UGxheWVyTHZVcFJlcXVlc3QSDQoFVmFsdWUYASABKAMiQQoXQ2hlYXRQbGF5ZXJMdlVwUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIiIKEUNoZWF0QWRkTVJSZXF1ZXN0Eg0KBVZhbHVlGAEgASgDIjwKEkNoZWF0QWRkTVJSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iYgobQ2hlYXRBZGRFcXVpcG1lbnRFeHBSZXF1ZXN0Eh8KBFR5cGUYASABKA4yES5wcm90b3MuQ2hlYXRUeXBlEhMKC0NoYXJhY3RlcklEGAIgASgDEg0KBVZhbHVlGAMgASgDIkYKHENoZWF0QWRkRXF1aXBtZW50RXhwUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIhgKFkNoZWF0VW5sb2NrUGFja1JlcXVlc3QiYgoXQ2hlYXRVbmxvY2tQYWNrUmVzcG9uc2USHwoFSXRlbXMYASABKAsyEC5wcm90b3MuSXRlbUxpc3QSJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIhYKFENoZWF0R3JhZHVhdGVSZXF1ZXN0Im8KFUNoZWF0R3JhZHVhdGVSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SLgoOVHJhY2tRdWVzdERhdGEYAiADKAsyFi5wcm90b3MuVHJhY2tRdWVzdERhdGEiKwoaQ2hlYXRBZGRSZXdhcmRDaGVzdFJlcXVlc3QSDQoFVmFsdWUYASABKAMiPgobQ2hlYXRBZGRSZXdhcmRDaGVzdFJlc3BvbnNlEh8KBUl0ZW1zGAEgASgLMhAucHJvdG9zLkl0ZW1MaXN0IlAKFENoZWF0U2V0UXVlc3RSZXF1ZXN0EiQKCVF1ZXN0RGF0YRgBIAMoCzIRLnByb3Rvcy5RdWVzdFBhY2sSEgoKQ2xlYXJPdGhlchgCIAEoCCJ+ChVDaGVhdFNldFF1ZXN0UmVzcG9uc2USLAoJUXVlc3REYXRhGAEgAygLMhkucHJvdG9zLlNob3dRdWVzdFN0ZXBEYXRhEhIKCkNsZWFyT3RoZXIYAiABKAgSIwoJTm9kZUluZm9zGAMgAygLMhAucHJvdG9zLk5vZGVJbmZvIigKFkNoZWF0VW5sb2NrQ2l0eVJlcXVlc3QSDgoGQ2l0eUlEGAEgAygFIj4KF0NoZWF0VW5sb2NrQ2l0eVJlc3BvbnNlEiMKCU5vZGVJbmZvcxgBIAMoCzIQLnByb3Rvcy5Ob2RlSW5mbyInChRDaGVhdFNldFNsaWNlUmVxdWVzdBIPCgdTbGljZUlEGAEgASgJIo4BChVDaGVhdFNldFNsaWNlUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEigKCVF1ZXN0RGF0YRgCIAMoCzIVLnByb3Rvcy5TaG93UXVlc3REYXRhEiMKCU5vZGVJbmZvcxgDIAMoCzIQLnByb3Rvcy5Ob2RlSW5mbyIUChJDaGVhdFNpZ25JblJlcXVlc3QiowEKE0NoZWF0U2lnbkluUmVzcG9uc2USEQoJTm9ybWFsU3VtGAEgASgFEg8KB1JhcmVTdW0YAiABKAUSJQoLUmV3YXJkSXRlbXMYAyABKAsyEC5wcm90b3MuSXRlbUxpc3QSJgoKVXBkYXRlSW5mbxgEIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEhkKEU9wdGlvbmFsQm94UG9vbElEGAUgASgFIi4KHENoZWF0QWRkV2VsbGluZ1BvaW50c1JlcXVlc3QSDgoGUG9pbnRzGAEgASgFIi8KHUNoZWF0QWRkV2VsbGluZ1BvaW50c1Jlc3BvbnNlEg4KBlBvaW50cxgBIAEoBSIcChpDaGVhdEZ1bGxSYW5rQWxsTW9kUmVxdWVzdCJFChtDaGVhdEZ1bGxSYW5rQWxsTW9kUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIhwKGkNoZWF0VW5sb2NrQWxsRW5lbXlSZXF1ZXN0Ih0KG0NoZWF0VW5sb2NrQWxsRW5lbXlSZXNwb25zZSIjCiFDaGVhdEFsbEVxdWlwbWVudEx2VXBUb01heFJlcXVlc3QiTAoiQ2hlYXRBbGxFcXVpcG1lbnRMdlVwVG9NYXhSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iFwoVQ2hlYXRXaWxkT2ZmZXJSZXF1ZXN0Io8BChZDaGVhdFdpbGRPZmZlclJlc3BvbnNlEicKBU9mZmVyGAEgAygLMhgucHJvdG9zLldpbGRPZmZlclByb2R1Y3QSEAoIRGlzY291bnQYAiABKAUSFwoPRmluaXNoVGltZXN0YW1wGAMgASgDEg4KBlB1c2hlZBgEIAEoCBIRCglQdXJjaGFzZWQYBSABKAgiFgoUQ2hlYXRDbGVhbkJhZ1JlcXVlc3QiFwoVQ2hlYXRDbGVhbkJhZ1Jlc3BvbnNlIhwKGkNoZWF0R2V0QWxsU2hvd25Nb2RSZXF1ZXN0IkUKG0NoZWF0R2V0QWxsU2hvd25Nb2RSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iegodQ2hlYXRDdXN0b21pemVSaXZlbk1vZFJlcXVlc3QSDgoGaXRlbUlEGAEgASgFEhEKCVJpdmVuVHlwZRgCIAEoBRIaChJQb3NpdGl2ZUF0dHJpYnV0ZXMYAyADKAUSGgoSTmVnYXRpdmVBdHRyaWJ1dGVzGAQgAygFIkgKHkNoZWF0Q3VzdG9taXplUml2ZW5Nb2RSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8itQEKGENoZWF0UG9sYXJpemF0aW9uUmVxdWVzdBIOCgZJdGVtSWQYASABKAUSUAoQU2xvdFBvbGFyaXR5VHlwZRgCIAMoCzI2LnByb3Rvcy5DaGVhdFBvbGFyaXphdGlvblJlcXVlc3QuU2xvdFBvbGFyaXR5VHlwZUVudHJ5GjcKFVNsb3RQb2xhcml0eVR5cGVFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBImsKGUNoZWF0UG9sYXJpemF0aW9uUmVzcG9uc2USHwoFSXRlbXMYASABKAsyEC5wcm90b3MuSXRlbUxpc3QSLQoOTW9kVW5Mb2FkSW5mb3MYAiADKAsyFS5wcm90b3MuTW9kQ2hhbmdlSW5mbyIlCiNDaGVhdEZyYW1lU2tpbGxBbmRXZWFwb25TbG90UmVxdWVzdCJOCiRDaGVhdEZyYW1lU2tpbGxBbmRXZWFwb25TbG90UmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIhkKF0NoZWF0U2VhcmNoUG9pbnRSZXF1ZXN0IkIKGENoZWF0U2VhcmNoUG9pbnRSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iGgoLTXNnU2hvd1B1c2gSCwoDTXNnGAEgASgJInAKG0NoZWF0VHJhbnNmb3JtTm9ybWFsUmVxdWVzdBIRCglSYW5kQ291bnQYASABKAUSEQoJSW5wdXRSYXJlGAIgAygFEhUKDUlucHV0UG9sYXJpdHkYAyADKAUSFAoMSW5wdXRNb2RUeXBlGAQgAygFIlMKHENoZWF0VHJhbnNmb3JtTm9ybWFsUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEgsKA01zZxgCIAEoCSJAChpDaGVhdFF1ZXN0U2hvd011bHRpUmVxdWVzdBITCgtRdWVzdFNob3dJRBgBIAEoBRINCgVDb3VudBgCIAEoBSJFChtDaGVhdFF1ZXN0U2hvd011bHRpUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIigKF0NoZWF0QWRkTG9zdE1haWxSZXF1ZXN0Eg0KBUNvdW50GAEgASgFIhoKGENoZWF0QWRkTG9zdE1haWxSZXNwb25zZSIUChJHTVBldFVwUmFua1JlcXVlc3QiOAoTR01QZXRVcFJhbmtSZXNwb25zZRIhCghQZXRJdGVtcxgBIAMoCzIPLnByb3Rvcy5QZXRJdGVtIioKGkNoZWF0Um9hZFNSYW5rQnJlYWtSZXF1ZXN0EgwKBEZ1bGwYASABKAgiRQobQ2hlYXRSb2FkU1JhbmtCcmVha1Jlc3BvbnNlEiYKClVwZGF0ZUluZm8YASABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyIrChlDaGVhdFBheW1lbnRGaW5pc2hSZXF1ZXN0Eg4KBlNob3BJRBgBIAEoBSJEChpDaGVhdFBheW1lbnRGaW5pc2hSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iHgocQ2hlYXRDbGVhclNob3BCdXlJbmZvUmVxdWVzdCIfCh1DaGVhdENsZWFyU2hvcEJ1eUluZm9SZXNwb25zZSIpChdDaGVhdFNldEJhY2tGbGFnUmVxdWVzdBIOCgZCYWNrSUQYASABKAUiGgoYQ2hlYXRTZXRCYWNrRmxhZ1Jlc3BvbnNlIhsKGUNoZWF0R3VpbGRSZXNlYXJjaFJlcXVlc3QiHAoaQ2hlYXRHdWlsZFJlc2VhcmNoUmVzcG9uc2UiOQoYQ2hlYXRTZXRNaWxlU2NvcmVSZXF1ZXN0Eg4KBkNhbXBJRBgBIAEoBRINCgVTY29yZRgCIAEoBSJKChlDaGVhdFNldE1pbGVTY29yZVJlc3BvbnNlEi0KCE1pbGVJbmZvGAEgASgLMhsucHJvdG9zLlNpbmdsZU1pbGVzdG9uZUluZm8iLAoaQ2hlYXRDaGFuZ2VVc2VyQ2FtcFJlcXVlc3QSDgoGQ2FtcElEGAEgASgFIkQKG0NoZWF0Q2hhbmdlVXNlckNhbXBSZXNwb25zZRIlCgRJbmZvGAEgASgLMhcucHJvdG9zLk1pbGVJbmZvQnlFdmVudCI/ChpDaGVhdENvbXBsZXRlQm91bnR5UmVxdWVzdBIPCgdFdmVudElEGAEgASgFEhAKCEJvdW50eUlEGAIgASgFIpEBChtDaGVhdENvbXBsZXRlQm91bnR5UmVzcG9uc2USKQoKQm91bnR5SW5mbxgBIAEoCzIVLnByb3Rvcy5Cb3VudHlJbkV2ZW50Eh8KBUl0ZW1zGAIgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbypYCglDaGVhdFR5cGUSCQoFRW1wdHkQABIGCgJNUhABEgoKBldlYXBvbhACEgkKBUZyYW1lEAMSCQoFTWVjaGEQBBILCgdTZXJ2YW50EAUSCQoFVG93ZXIQBmIGcHJvdG8z"), new FileDescriptor[4]
  {
    GameReflection.Descriptor,
    ShopReflection.Descriptor,
    ModReflection.Descriptor,
    EventReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[1]
  {
    typeof (CheatType)
  }, (Extension[]) null, new GeneratedClrTypeInfo[67]
  {
    new GeneratedClrTypeInfo(typeof (CheatPlayerLvUpRequest), (MessageParser) CheatPlayerLvUpRequest.Parser, new string[1]
    {
      "Value"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatPlayerLvUpResponse), (MessageParser) CheatPlayerLvUpResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddMRRequest), (MessageParser) CheatAddMRRequest.Parser, new string[1]
    {
      "Value"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddMRResponse), (MessageParser) CheatAddMRResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddEquipmentExpRequest), (MessageParser) CheatAddEquipmentExpRequest.Parser, new string[3]
    {
      "Type",
      "CharacterID",
      "Value"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddEquipmentExpResponse), (MessageParser) CheatAddEquipmentExpResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatUnlockPackRequest), (MessageParser) CheatUnlockPackRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatUnlockPackResponse), (MessageParser) CheatUnlockPackResponse.Parser, new string[2]
    {
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatGraduateRequest), (MessageParser) CheatGraduateRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatGraduateResponse), (MessageParser) CheatGraduateResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "TrackQuestData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddRewardChestRequest), (MessageParser) CheatAddRewardChestRequest.Parser, new string[1]
    {
      "Value"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddRewardChestResponse), (MessageParser) CheatAddRewardChestResponse.Parser, new string[1]
    {
      "Items"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSetQuestRequest), (MessageParser) CheatSetQuestRequest.Parser, new string[2]
    {
      "QuestData",
      "ClearOther"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSetQuestResponse), (MessageParser) CheatSetQuestResponse.Parser, new string[3]
    {
      "QuestData",
      "ClearOther",
      "NodeInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatUnlockCityRequest), (MessageParser) CheatUnlockCityRequest.Parser, new string[1]
    {
      "CityID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatUnlockCityResponse), (MessageParser) CheatUnlockCityResponse.Parser, new string[1]
    {
      "NodeInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSetSliceRequest), (MessageParser) CheatSetSliceRequest.Parser, new string[1]
    {
      "SliceID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSetSliceResponse), (MessageParser) CheatSetSliceResponse.Parser, new string[3]
    {
      "UpdateInfo",
      "QuestData",
      "NodeInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSignInRequest), (MessageParser) CheatSignInRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSignInResponse), (MessageParser) CheatSignInResponse.Parser, new string[5]
    {
      "NormalSum",
      "RareSum",
      "RewardItems",
      "UpdateInfo",
      "OptionalBoxPoolID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddWellingPointsRequest), (MessageParser) CheatAddWellingPointsRequest.Parser, new string[1]
    {
      "Points"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddWellingPointsResponse), (MessageParser) CheatAddWellingPointsResponse.Parser, new string[1]
    {
      "Points"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatFullRankAllModRequest), (MessageParser) CheatFullRankAllModRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatFullRankAllModResponse), (MessageParser) CheatFullRankAllModResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatUnlockAllEnemyRequest), (MessageParser) CheatUnlockAllEnemyRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatUnlockAllEnemyResponse), (MessageParser) CheatUnlockAllEnemyResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAllEquipmentLvUpToMaxRequest), (MessageParser) CheatAllEquipmentLvUpToMaxRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAllEquipmentLvUpToMaxResponse), (MessageParser) CheatAllEquipmentLvUpToMaxResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatWildOfferRequest), (MessageParser) CheatWildOfferRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatWildOfferResponse), (MessageParser) CheatWildOfferResponse.Parser, new string[5]
    {
      "Offer",
      "Discount",
      "FinishTimestamp",
      "Pushed",
      "Purchased"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatCleanBagRequest), (MessageParser) CheatCleanBagRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatCleanBagResponse), (MessageParser) CheatCleanBagResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatGetAllShownModRequest), (MessageParser) CheatGetAllShownModRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatGetAllShownModResponse), (MessageParser) CheatGetAllShownModResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatCustomizeRivenModRequest), (MessageParser) CheatCustomizeRivenModRequest.Parser, new string[4]
    {
      "ItemID",
      "RivenType",
      "PositiveAttributes",
      "NegativeAttributes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatCustomizeRivenModResponse), (MessageParser) CheatCustomizeRivenModResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatPolarizationRequest), (MessageParser) CheatPolarizationRequest.Parser, new string[2]
    {
      "ItemId",
      "SlotPolarityType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (CheatPolarizationResponse), (MessageParser) CheatPolarizationResponse.Parser, new string[2]
    {
      "Items",
      "ModUnLoadInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatFrameSkillAndWeaponSlotRequest), (MessageParser) CheatFrameSkillAndWeaponSlotRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatFrameSkillAndWeaponSlotResponse), (MessageParser) CheatFrameSkillAndWeaponSlotResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSearchPointRequest), (MessageParser) CheatSearchPointRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSearchPointResponse), (MessageParser) CheatSearchPointResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MsgShowPush), (MessageParser) MsgShowPush.Parser, new string[1]
    {
      "Msg"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatTransformNormalRequest), (MessageParser) CheatTransformNormalRequest.Parser, new string[4]
    {
      "RandCount",
      "InputRare",
      "InputPolarity",
      "InputModType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatTransformNormalResponse), (MessageParser) CheatTransformNormalResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "Msg"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatQuestShowMultiRequest), (MessageParser) CheatQuestShowMultiRequest.Parser, new string[2]
    {
      "QuestShowID",
      "Count"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatQuestShowMultiResponse), (MessageParser) CheatQuestShowMultiResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddLostMailRequest), (MessageParser) CheatAddLostMailRequest.Parser, new string[1]
    {
      "Count"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddLostMailResponse), (MessageParser) CheatAddLostMailResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GMPetUpRankRequest), (MessageParser) GMPetUpRankRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GMPetUpRankResponse), (MessageParser) GMPetUpRankResponse.Parser, new string[1]
    {
      "PetItems"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatRoadSRankBreakRequest), (MessageParser) CheatRoadSRankBreakRequest.Parser, new string[1]
    {
      "Full"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatRoadSRankBreakResponse), (MessageParser) CheatRoadSRankBreakResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatPaymentFinishRequest), (MessageParser) CheatPaymentFinishRequest.Parser, new string[1]
    {
      "ShopID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatPaymentFinishResponse), (MessageParser) CheatPaymentFinishResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatClearShopBuyInfoRequest), (MessageParser) CheatClearShopBuyInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatClearShopBuyInfoResponse), (MessageParser) CheatClearShopBuyInfoResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSetBackFlagRequest), (MessageParser) CheatSetBackFlagRequest.Parser, new string[1]
    {
      "BackID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSetBackFlagResponse), (MessageParser) CheatSetBackFlagResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatGuildResearchRequest), (MessageParser) CheatGuildResearchRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatGuildResearchResponse), (MessageParser) CheatGuildResearchResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSetMileScoreRequest), (MessageParser) CheatSetMileScoreRequest.Parser, new string[2]
    {
      "CampID",
      "Score"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatSetMileScoreResponse), (MessageParser) CheatSetMileScoreResponse.Parser, new string[1]
    {
      "MileInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatChangeUserCampRequest), (MessageParser) CheatChangeUserCampRequest.Parser, new string[1]
    {
      "CampID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatChangeUserCampResponse), (MessageParser) CheatChangeUserCampResponse.Parser, new string[1]
    {
      "Info"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatCompleteBountyRequest), (MessageParser) CheatCompleteBountyRequest.Parser, new string[2]
    {
      "EventID",
      "BountyID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatCompleteBountyResponse), (MessageParser) CheatCompleteBountyResponse.Parser, new string[3]
    {
      "BountyInfo",
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => CheatReflection.descriptor;
}
