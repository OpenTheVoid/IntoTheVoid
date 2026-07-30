// Decompiled with JetBrains decompiler
// Type: Protos.ShopReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class ShopReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgpTaG9wLnByb3RvEgZwcm90b3MaCkdhbWUucHJvdG8iEQoPU2hvcEluZm9SZXF1ZXN0Ip8BChBTaG9wSW5mb1Jlc3BvbnNlEjAKD1Nob3BTcGVjaWFsSW5mbxgBIAEoCzIXLnByb3Rvcy5TaG9wU3BlY2lhbEluZm8SJgoIUHJvZHVjdHMYAiADKAsyFC5wcm90b3MuUHJvZHVjdHNJbmZvEjEKDlNoYXJlZFN0b3JhZ2VzGAMgAygLMhkucHJvdG9zLlNoYXJlZFN0b3JhZ2VJbmZvIjgKEVNoYXJlZFN0b3JhZ2VJbmZvEhEKCVN0b3JhZ2VJRBgBIAEoBRIQCghCdXlDb3VudBgCIAEoBSKpAQoPU2hvcFNwZWNpYWxJbmZvEjAKDFJlY2hhcmdlSW5mbxgBIAEoCzIaLnByb3Rvcy5QbGF5ZXJSZWNoYXJnZUluZm8SMAoPTW9udGhseVBhc3NJbmZvGAIgASgLMhcucHJvdG9zLk1vbnRobHlQYXNzSW5mbxIyChBHcm93dGhSZWJhdGVJbmZvGAMgASgLMhgucHJvdG9zLkdyb3d0aFJlYmF0ZUluZm8iTAoSUGxheWVyUmVjaGFyZ2VJbmZvEg0KBUxldmVsGAEgASgFEgsKA0V4cBgCIAEoBRIaChJDbGFpbWVkTGV2ZWxSZXdhcmQYAyADKAUiRwoPTW9udGhseVBhc3NJbmZvEh0KFU1vbnRobHlQYXNzUmVtYWluRGF5cxgBIAEoBRIVCg1MYXN0Q2hlY2tUaW1lGAIgASgDIkAKEEdyb3d0aFJlYmF0ZUluZm8SEAoISXNBY3RpdmUYASABKAgSGgoSQ2xhaW1lZExldmVsUmV3YXJkGAIgAygFIigKF1JlY2hhcmdlQXdhcmRHZXRSZXF1ZXN0Eg0KBUxldmVsGAEgASgFIn8KGFJlY2hhcmdlQXdhcmRHZXRSZXNwb25zZRIfCgVJdGVtcxgBIAEoCzIQLnByb3Rvcy5JdGVtTGlzdBImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SGgoSQ2xhaW1lZExldmVsUmV3YXJkGAMgAygFIhcKFUJhdHRsZVBhc3NJbmZvUmVxdWVzdCKNAwoWQmF0dGxlUGFzc0luZm9SZXNwb25zZRIuCg5CYXR0bGVQYXNzSW5mbxgBIAEoCzIWLnByb3Rvcy5CYXR0bGVQYXNzSW5mbxIUCgxSZXdhcmRlZFJhbmsYAiADKAUSGwoTUmV3YXJkZWRQcmVtaWVyUmFuaxgDIAMoBRI8CgdUYWdJbmZvGAQgAygLMisucHJvdG9zLkJhdHRsZVBhc3NJbmZvUmVzcG9uc2UuVGFnSW5mb0VudHJ5EkgKDVdlZWtseVRhZ0luZm8YBSADKAsyMS5wcm90b3MuQmF0dGxlUGFzc0luZm9SZXNwb25zZS5XZWVrbHlUYWdJbmZvRW50cnkSDwoHVGFza0lEcxgGIAMoBRIRCglJc09wZW5pbmcYByABKAgaLgoMVGFnSW5mb0VudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEaNAoSV2Vla2x5VGFnSW5mb0VudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEiHwodQmF0dGxlUGFzc1Jld2FyZGVkSW5mb1JlcXVlc3QiUwoeQmF0dGxlUGFzc1Jld2FyZGVkSW5mb1Jlc3BvbnNlEhQKDFJld2FyZGVkUmFuaxgBIAMoBRIbChNSZXdhcmRlZFByZW1pZXJSYW5rGAIgAygFIkoKF0JhdHRsZVBhc3NSZXdhcmRSZXF1ZXN0EhAKCENsYWltQWxsGAEgASgIEgwKBFJhbmsYAiABKAUSDwoHUHJlbWllchgDIAEoCCJ1ChhCYXR0bGVQYXNzUmV3YXJkUmVzcG9uc2USFAoMUmV3YXJkZWRSYW5rGAEgAygFEhsKE1Jld2FyZGVkUHJlbWllclJhbmsYAiADKAUSJgoKVXBkYXRlSW5mbxgDIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIhsKGUJhdHRsZVBhc3NUYXNrSW5mb1JlcXVlc3QiowIKGkJhdHRsZVBhc3NUYXNrSW5mb1Jlc3BvbnNlEkAKB1RhZ0luZm8YASADKAsyLy5wcm90b3MuQmF0dGxlUGFzc1Rhc2tJbmZvUmVzcG9uc2UuVGFnSW5mb0VudHJ5EkwKDVdlZWtseVRhZ0luZm8YAiADKAsyNS5wcm90b3MuQmF0dGxlUGFzc1Rhc2tJbmZvUmVzcG9uc2UuV2Vla2x5VGFnSW5mb0VudHJ5Eg8KB1Rhc2tJRHMYAyADKAUaLgoMVGFnSW5mb0VudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEaNAoSV2Vla2x5VGFnSW5mb0VudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEiLQobQmF0dGxlUGFzc1Rhc2tSZXdhcmRSZXF1ZXN0Eg4KBlRhc2tJRBgBIAEoBSJeChxCYXR0bGVQYXNzVGFza1Jld2FyZFJlc3BvbnNlEg4KBlRhc2tJRBgBIAEoBRIuCg5CYXR0bGVQYXNzSW5mbxgCIAEoCzIWLnByb3Rvcy5CYXR0bGVQYXNzSW5mbyKtAQoZQmF0dGxlUGFzc1RhZ1B1c2hSZXNwb25zZRIfCgRUeXBlGAEgASgOMhEucHJvdG9zLkJQVGFnVHlwZRI/CgdUYWdJbmZvGAIgAygLMi4ucHJvdG9zLkJhdHRsZVBhc3NUYWdQdXNoUmVzcG9uc2UuVGFnSW5mb0VudHJ5Gi4KDFRhZ0luZm9FbnRyeRILCgNrZXkYASABKAkSDQoFdmFsdWUYAiABKAU6AjgBIhkKF1YyQmF0dGxlUGFzc0luZm9SZXF1ZXN0IvMEChhWMkJhdHRsZVBhc3NJbmZvUmVzcG9uc2USLgoOQmF0dGxlUGFzc0luZm8YASABKAsyFi5wcm90b3MuQmF0dGxlUGFzc0luZm8SFAoMUmV3YXJkZWRSYW5rGAIgAygFEhsKE1Jld2FyZGVkUHJlbWllclJhbmsYAyADKAUSSAoMQlBOb3JtYWxUYWdzGAQgAygLMjIucHJvdG9zLlYyQmF0dGxlUGFzc0luZm9SZXNwb25zZS5CUE5vcm1hbFRhZ3NFbnRyeRJICgxCUFdlZWtseVRhZ3MYBSADKAsyMi5wcm90b3MuVjJCYXR0bGVQYXNzSW5mb1Jlc3BvbnNlLkJQV2Vla2x5VGFnc0VudHJ5Ek4KD0JQQ2hhbGxlbmdlVGFncxgGIAMoCzI1LnByb3Rvcy5WMkJhdHRsZVBhc3NJbmZvUmVzcG9uc2UuQlBDaGFsbGVuZ2VUYWdzRW50cnkSGgoSQ3VycmVudFdlZWtseVRhc2tzGAcgAygFEhUKDUZpbmlzaGVkVGFza3MYCCADKAUSEQoJSXNPcGVuaW5nGAkgASgIEhgKEEN1cnJlbnRXZWVrSW5kZXgYCiABKAUSDgoGU2Vhc29uGAsgASgFGjMKEUJQTm9ybWFsVGFnc0VudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEaMwoRQlBXZWVrbHlUYWdzRW50cnkSCwoDa2V5GAEgASgJEg0KBXZhbHVlGAIgASgFOgI4ARo2ChRCUENoYWxsZW5nZVRhZ3NFbnRyeRILCgNrZXkYASABKAkSDQoFdmFsdWUYAiABKAU6AjgBIkwKGVYyQmF0dGxlUGFzc1Jld2FyZFJlcXVlc3QSEAoIQ2xhaW1BbGwYASABKAgSDAoEUmFuaxgCIAEoBRIPCgdQcmVtaWVyGAMgASgIIncKGlYyQmF0dGxlUGFzc1Jld2FyZFJlc3BvbnNlEhQKDFJld2FyZGVkUmFuaxgBIAMoBRIbChNSZXdhcmRlZFByZW1pZXJSYW5rGAIgAygFEiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyIvCh1WMkJhdHRsZVBhc3NUYXNrUmV3YXJkUmVxdWVzdBIOCgZUYXNrSUQYASABKAUikwEKHlYyQmF0dGxlUGFzc1Rhc2tSZXdhcmRSZXNwb25zZRIOCgZUYXNrSUQYASABKAUSGgoSQ3VycmVudFdlZWtseVRhc2tzGAIgAygFEhUKDUZpbmlzaGVkVGFza3MYAyADKAUSLgoOQmF0dGxlUGFzc0luZm8YBCABKAsyFi5wcm90b3MuQmF0dGxlUGFzc0luZm8irAMKG1YyQmF0dGxlUGFzc1RhZ1B1c2hSZXNwb25zZRJLCgxCUE5vcm1hbFRhZ3MYASADKAsyNS5wcm90b3MuVjJCYXR0bGVQYXNzVGFnUHVzaFJlc3BvbnNlLkJQTm9ybWFsVGFnc0VudHJ5EksKDEJQV2Vla2x5VGFncxgCIAMoCzI1LnByb3Rvcy5WMkJhdHRsZVBhc3NUYWdQdXNoUmVzcG9uc2UuQlBXZWVrbHlUYWdzRW50cnkSUQoPQlBDaGFsbGVuZ2VUYWdzGAMgAygLMjgucHJvdG9zLlYyQmF0dGxlUGFzc1RhZ1B1c2hSZXNwb25zZS5CUENoYWxsZW5nZVRhZ3NFbnRyeRozChFCUE5vcm1hbFRhZ3NFbnRyeRILCgNrZXkYASABKAkSDQoFdmFsdWUYAiABKAU6AjgBGjMKEUJQV2Vla2x5VGFnc0VudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEaNgoUQlBDaGFsbGVuZ2VUYWdzRW50cnkSCwoDa2V5GAEgASgJEg0KBXZhbHVlGAIgASgFOgI4ASIXChVNb250aGx5UGFzc0dldFJlcXVlc3QilwEKFk1vbnRobHlQYXNzR2V0UmVzcG9uc2USHQoVTW9udGhseVBhc3NSZW1haW5EYXlzGAEgASgFEhUKDUxhc3RDaGVja1RpbWUYAiABKAMSHwoFSXRlbXMYAyABKAsyEC5wcm90b3MuSXRlbUxpc3QSJgoKVXBkYXRlSW5mbxgEIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIicKFkdyb3d0aFJlYmF0ZUdldFJlcXVlc3QSDQoFTGV2ZWwYASABKAUiXQoXR3Jvd3RoUmViYXRlR2V0UmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEhoKEkNsYWltZWRMZXZlbFJld2FyZBgCIAMoBSJFCg5TaG9wQnV5UmVxdWVzdBIRCglQcm9kdWN0SUQYASABKAUSDgoGQW1vdW50GAIgASgFEhAKCERpc2NvdW50GAMgASgFIpACCg9TaG9wQnV5UmVzcG9uc2USEQoJUHJvZHVjdElEGAEgASgFEh8KBUl0ZW1zGAIgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKCFByb2R1Y3RzGAMgASgLMhQucHJvdG9zLlByb2R1Y3RzSW5mbxIwCg9TaG9wU3BlY2lhbEluZm8YBCABKAsyFy5wcm90b3MuU2hvcFNwZWNpYWxJbmZvEiYKClVwZGF0ZUluZm8YBSABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxIUCgxVc2VkRGlzY291bnQYBiABKAUSMQoOU2hhcmVkU3RvcmFnZXMYByADKAsyGS5wcm90b3MuU2hhcmVkU3RvcmFnZUluZm8iGQoXU2hvcFJlZnJlc2hQdXNoUmVzcG9uc2UiEgoQV2lsZE9mZmVyUmVxdWVzdCJFChBXaWxkT2ZmZXJQcm9kdWN0EhEKCVByb2R1Y3RJRBgBIAEoBRIOCgZJdGVtSUQYAiABKAUSDgoGQW1vdW50GAMgASgFIooBChFXaWxkT2ZmZXJSZXNwb25zZRInCgVPZmZlchgBIAMoCzIYLnByb3Rvcy5XaWxkT2ZmZXJQcm9kdWN0EhAKCERpc2NvdW50GAIgASgFEhcKD0ZpbmlzaFRpbWVzdGFtcBgDIAEoAxIOCgZQdXNoZWQYBCABKAgSEQoJUHVyY2hhc2VkGAUgASgIIhoKGFdpbGRPZmZlclB1cmNoYXNlUmVxdWVzdCJkChlXaWxkT2ZmZXJQdXJjaGFzZVJlc3BvbnNlEh8KBUl0ZW1zGAEgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyKfAQoSU2luZ2xlU2hvcFNob3dJbmZvEhAKCFNob3BUeXBlGAEgASgFEhUKDUN1cnJlbnRTZWFzb24YAiABKAUSLwoRVGhpc1NlYXNvblByb2R1Y3QYAyADKAsyFC5wcm90b3MuUHJvZHVjdHNJbmZvEi8KEU5leHRTZWFzb25Qcm9kdWN0GAQgAygLMhQucHJvdG9zLlByb2R1Y3RzSW5mbyIYChZMaW1pdGVkU2hvcEluZm9SZXF1ZXN0IksKF0xpbWl0ZWRTaG9wSW5mb1Jlc3BvbnNlEjAKDExpbWl0ZWRTaG9wcxgBIAMoCzIaLnByb3Rvcy5TaW5nbGVTaG9wU2hvd0luZm8iOgoVTGltaXRlZFNob3BCdXlSZXF1ZXN0EhEKCVByb2R1Y3RJRBgBIAEoBRIOCgZBbW91bnQYAiABKAUiiQEKFkxpbWl0ZWRTaG9wQnV5UmVzcG9uc2USJgoIUHJvZHVjdHMYASABKAsyFC5wcm90b3MuUHJvZHVjdHNJbmZvEh8KBUl0ZW1zGAIgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyIzCg5Qcm9kdWN0QnV5SW5mbxIRCglQcm9kdWN0SUQYASABKAUSDgoGQW1vdW50GAIgASgFIkUKFlNob3BCdXlNdWx0aXBsZVJlcXVlc3QSKwoLQnV5UHJvZHVjdHMYASADKAsyFi5wcm90b3MuUHJvZHVjdEJ1eUluZm8ivQEKF1Nob3BCdXlNdWx0aXBsZVJlc3BvbnNlEiYKCFByb2R1Y3RzGAEgAygLMhQucHJvdG9zLlByb2R1Y3RzSW5mbxIfCgVJdGVtcxgCIAEoCzIQLnByb3Rvcy5JdGVtTGlzdBImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SMQoOU2hhcmVkU3RvcmFnZXMYBCADKAsyGS5wcm90b3MuU2hhcmVkU3RvcmFnZUluZm8iHQobUHVyY2hhc2VSaXZlbk1vZEluZm9SZXF1ZXN0IooBChxQdXJjaGFzZVJpdmVuTW9kSW5mb1Jlc3BvbnNlEg8KB09yZGVySUQYASABKAUSEAoITG93Q291bnQYAiABKAUSEAoITWlkQ291bnQYAyABKAUSEQoJSGlnaENvdW50GAQgASgFEhEKCVN0YXJ0VGltZRgFIAEoAxIPCgdFbmRUaW1lGAYgASgDIicKElB1cmNoYXNlTW9kUmVxdWVzdBIRCglNb2RTZXFJRHMYASADKAUiigEKE1B1cmNoYXNlTW9kUmVzcG9uc2USFAoMRGVsTW9kU2VxSURzGAEgAygFEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxIQCghMb3dDb3VudBgDIAEoBRIQCghNaWRDb3VudBgEIAEoBRIRCglIaWdoQ291bnQYBSABKAUiXQoXUHVyY2hhc2VJbmZvQ2hhbmdlZFB1c2gSDgoGSXNPcGVuGAEgASgIEjIKEEludGVyYWN0aW9uU3RhdGUYAiADKAsyGC5wcm90b3MuSW50ZXJhY3Rpb25TdGF0ZSonCglCUFRhZ1R5cGUSCQoFQlBUYWcQABIPCgtCUFdlZWtseVRhZxABYgZwcm90bzM="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[1]
  {
    typeof (BPTagType)
  }, (Extension[]) null, new GeneratedClrTypeInfo[52]
  {
    new GeneratedClrTypeInfo(typeof (ShopInfoRequest), (MessageParser) ShopInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ShopInfoResponse), (MessageParser) ShopInfoResponse.Parser, new string[3]
    {
      "ShopSpecialInfo",
      "Products",
      "SharedStorages"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SharedStorageInfo), (MessageParser) SharedStorageInfo.Parser, new string[2]
    {
      "StorageID",
      "BuyCount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ShopSpecialInfo), (MessageParser) ShopSpecialInfo.Parser, new string[3]
    {
      "RechargeInfo",
      "MonthlyPassInfo",
      "GrowthRebateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PlayerRechargeInfo), (MessageParser) PlayerRechargeInfo.Parser, new string[3]
    {
      "Level",
      "Exp",
      "ClaimedLevelReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MonthlyPassInfo), (MessageParser) MonthlyPassInfo.Parser, new string[2]
    {
      "MonthlyPassRemainDays",
      "LastCheckTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GrowthRebateInfo), (MessageParser) GrowthRebateInfo.Parser, new string[2]
    {
      "IsActive",
      "ClaimedLevelReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RechargeAwardGetRequest), (MessageParser) RechargeAwardGetRequest.Parser, new string[1]
    {
      "Level"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RechargeAwardGetResponse), (MessageParser) RechargeAwardGetResponse.Parser, new string[3]
    {
      "Items",
      "UpdateInfo",
      "ClaimedLevelReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassInfoRequest), (MessageParser) BattlePassInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassInfoResponse), (MessageParser) BattlePassInfoResponse.Parser, new string[7]
    {
      "BattlePassInfo",
      "RewardedRank",
      "RewardedPremierRank",
      "TagInfo",
      "WeeklyTagInfo",
      "TaskIDs",
      "IsOpening"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[2]),
    new GeneratedClrTypeInfo(typeof (BattlePassRewardedInfoRequest), (MessageParser) BattlePassRewardedInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassRewardedInfoResponse), (MessageParser) BattlePassRewardedInfoResponse.Parser, new string[2]
    {
      "RewardedRank",
      "RewardedPremierRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassRewardRequest), (MessageParser) BattlePassRewardRequest.Parser, new string[3]
    {
      "ClaimAll",
      "Rank",
      "Premier"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassRewardResponse), (MessageParser) BattlePassRewardResponse.Parser, new string[3]
    {
      "RewardedRank",
      "RewardedPremierRank",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassTaskInfoRequest), (MessageParser) BattlePassTaskInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassTaskInfoResponse), (MessageParser) BattlePassTaskInfoResponse.Parser, new string[3]
    {
      "TagInfo",
      "WeeklyTagInfo",
      "TaskIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[2]),
    new GeneratedClrTypeInfo(typeof (BattlePassTaskRewardRequest), (MessageParser) BattlePassTaskRewardRequest.Parser, new string[1]
    {
      "TaskID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassTaskRewardResponse), (MessageParser) BattlePassTaskRewardResponse.Parser, new string[2]
    {
      "TaskID",
      "BattlePassInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BattlePassTagPushResponse), (MessageParser) BattlePassTagPushResponse.Parser, new string[2]
    {
      "Type",
      "TagInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (V2BattlePassInfoRequest), (MessageParser) V2BattlePassInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (V2BattlePassInfoResponse), (MessageParser) V2BattlePassInfoResponse.Parser, new string[11]
    {
      "BattlePassInfo",
      "RewardedRank",
      "RewardedPremierRank",
      "BPNormalTags",
      "BPWeeklyTags",
      "BPChallengeTags",
      "CurrentWeeklyTasks",
      "FinishedTasks",
      "IsOpening",
      "CurrentWeekIndex",
      "Season"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[3]),
    new GeneratedClrTypeInfo(typeof (V2BattlePassRewardRequest), (MessageParser) V2BattlePassRewardRequest.Parser, new string[3]
    {
      "ClaimAll",
      "Rank",
      "Premier"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (V2BattlePassRewardResponse), (MessageParser) V2BattlePassRewardResponse.Parser, new string[3]
    {
      "RewardedRank",
      "RewardedPremierRank",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (V2BattlePassTaskRewardRequest), (MessageParser) V2BattlePassTaskRewardRequest.Parser, new string[1]
    {
      "TaskID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (V2BattlePassTaskRewardResponse), (MessageParser) V2BattlePassTaskRewardResponse.Parser, new string[4]
    {
      "TaskID",
      "CurrentWeeklyTasks",
      "FinishedTasks",
      "BattlePassInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (V2BattlePassTagPushResponse), (MessageParser) V2BattlePassTagPushResponse.Parser, new string[3]
    {
      "BPNormalTags",
      "BPWeeklyTags",
      "BPChallengeTags"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[3]),
    new GeneratedClrTypeInfo(typeof (MonthlyPassGetRequest), (MessageParser) MonthlyPassGetRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MonthlyPassGetResponse), (MessageParser) MonthlyPassGetResponse.Parser, new string[4]
    {
      "MonthlyPassRemainDays",
      "LastCheckTime",
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GrowthRebateGetRequest), (MessageParser) GrowthRebateGetRequest.Parser, new string[1]
    {
      "Level"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GrowthRebateGetResponse), (MessageParser) GrowthRebateGetResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "ClaimedLevelReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ShopBuyRequest), (MessageParser) ShopBuyRequest.Parser, new string[3]
    {
      "ProductID",
      "Amount",
      "Discount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ShopBuyResponse), (MessageParser) ShopBuyResponse.Parser, new string[7]
    {
      "ProductID",
      "Items",
      "Products",
      "ShopSpecialInfo",
      "UpdateInfo",
      "UsedDiscount",
      "SharedStorages"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ShopRefreshPushResponse), (MessageParser) ShopRefreshPushResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WildOfferRequest), (MessageParser) WildOfferRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WildOfferProduct), (MessageParser) WildOfferProduct.Parser, new string[3]
    {
      "ProductID",
      "ItemID",
      "Amount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WildOfferResponse), (MessageParser) WildOfferResponse.Parser, new string[5]
    {
      "Offer",
      "Discount",
      "FinishTimestamp",
      "Pushed",
      "Purchased"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WildOfferPurchaseRequest), (MessageParser) WildOfferPurchaseRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WildOfferPurchaseResponse), (MessageParser) WildOfferPurchaseResponse.Parser, new string[2]
    {
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SingleShopShowInfo), (MessageParser) SingleShopShowInfo.Parser, new string[4]
    {
      "ShopType",
      "CurrentSeason",
      "ThisSeasonProduct",
      "NextSeasonProduct"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LimitedShopInfoRequest), (MessageParser) LimitedShopInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LimitedShopInfoResponse), (MessageParser) LimitedShopInfoResponse.Parser, new string[1]
    {
      "LimitedShops"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LimitedShopBuyRequest), (MessageParser) LimitedShopBuyRequest.Parser, new string[2]
    {
      "ProductID",
      "Amount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LimitedShopBuyResponse), (MessageParser) LimitedShopBuyResponse.Parser, new string[3]
    {
      "Products",
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ProductBuyInfo), (MessageParser) ProductBuyInfo.Parser, new string[2]
    {
      "ProductID",
      "Amount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ShopBuyMultipleRequest), (MessageParser) ShopBuyMultipleRequest.Parser, new string[1]
    {
      "BuyProducts"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ShopBuyMultipleResponse), (MessageParser) ShopBuyMultipleResponse.Parser, new string[4]
    {
      "Products",
      "Items",
      "UpdateInfo",
      "SharedStorages"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PurchaseRivenModInfoRequest), (MessageParser) PurchaseRivenModInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PurchaseRivenModInfoResponse), (MessageParser) PurchaseRivenModInfoResponse.Parser, new string[6]
    {
      "OrderID",
      "LowCount",
      "MidCount",
      "HighCount",
      "StartTime",
      "EndTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PurchaseModRequest), (MessageParser) PurchaseModRequest.Parser, new string[1]
    {
      "ModSeqIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PurchaseModResponse), (MessageParser) PurchaseModResponse.Parser, new string[5]
    {
      "DelModSeqIDs",
      "UpdateInfo",
      "LowCount",
      "MidCount",
      "HighCount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PurchaseInfoChangedPush), (MessageParser) PurchaseInfoChangedPush.Parser, new string[2]
    {
      "IsOpen",
      "InteractionState"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => ShopReflection.descriptor;
}
