// Decompiled with JetBrains decompiler
// Type: Protos.GameMultiPlayerReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class GameMultiPlayerReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"ChVHYW1lTXVsdGlQbGF5ZXIucHJvdG8SBnByb3RvcxoKR2FtZS5wcm90byJXCg1TdGF0dXNSZXF1ZXN0EhAKCHBsYXllcklkGAEgASgJEg4KBnJvb21JZBgCIAEoCRIkCgZzdGF0dXMYAyABKAsyFC5wcm90b3MuUGxheWVyU3RhdHVzIkoKDlN0YXR1c1Jlc3BvbnNlEg4KBnJvb21JZBgBIAEoCRIoCgpzdGF0dXNMaXN0GAIgAygLMhQucHJvdG9zLlBsYXllclN0YXR1cyJECgxQbGF5ZXJTdGF0dXMSEAoIcGxheWVySWQYASABKAkSIgoIcG9zaXRpb24YAiABKAsyEC5wcm90b3MuUG9zaXRpb24iKwoIUG9zaXRpb24SCQoBeBgBIAEoAhIJCgF5GAIgASgCEgkKAXoYAyABKAIiigEKDFBsYXllckFjdGlvbhIRCglwbGF5ZXJfaWQYASABKAkSDwoHcm9vbV9pZBgCIAEoCRIYChBhY3Rpb25fdGltZXN0YW1wGAMgASgDEhMKC2FjdGlvbl90eXBlGAQgASgJEicKBmZvb2JhchgFIAMoCzIXLnByb3Rvcy5TdWJQbGF5ZXJBY3Rpb24iWwoLRnJhbWVVcGRhdGUSDwoHcm9vbV9pZBgBIAEoCRISCgpnYW1lX3N0YXRlGAIgASgJEicKBmZvb2JhchgDIAMoCzIXLnByb3Rvcy5TdWJQbGF5ZXJBY3Rpb24iMwoPU3ViUGxheWVyQWN0aW9uEg8KB21zZ0hlYWQYASABKAwSDwoHbXNnQm9keRgCIAEoDCIrChNTdWJQbGF5ZXJBY3Rpb25GdWNrEgkKAWsYASABKAUSCQoBYhgCIAEoCSIlCgJ2MxIJCgF4GAEgASgCEgkKAXkYAiABKAISCQoBehgDIAEoAiKfAQoLQnRTaGFyZWRWYXISEwoLbmV0d29ya2VkSWQYASABKAUSDAoEbmFtZRgCIAEoCRIMCgR0eXBlGAMgASgFEhAKCGludFZhbHVlGAQgASgFEhMKC3N0cmluZ1ZhbHVlGAUgASgJEgsKA3YzeBgGIAEoAhILCgN2M3kYByABKAISCwoDdjN6GAggASgCEhEKCWJvb2xWYWx1ZRgJIAEoCCLnAwoMQ1NfSW5wdXREYXRhEhMKC25ldHdvcmtlZElkGAEgASgFEgwKBGhvcnMYAiABKAISDAoEdmVycxgDIAEoAhIOCgZtb3VzZVgYBCABKAISDgoGbW91c2VZGAUgASgCEh4KCmxvb2tWZWN0b3IYBiABKAsyCi5wcm90b3MudjMSIAoMZmlyZVBvc2l0aW9uGAcgASgLMgoucHJvdG9zLnYzEiAKDGZpcmVSb3RhdGlvbhgIIAEoCzIKLnByb3Rvcy52MxI6CgtidXR0b25TdGF0ZRgJIAMoCzIlLnByb3Rvcy5DU19JbnB1dERhdGEuQnV0dG9uU3RhdGVFbnRyeRIfCgtjYW1Mb2NhbFBvcxgKIAEoCzIKLnByb3Rvcy52MxIaCgZjYW1Sb3QYCyABKAsyCi5wcm90b3MudjMSIAoMY3Jvc3NIYWlyRGlyGAwgASgLMgoucHJvdG9zLnYzEh0KCXBsYXllclBvcxgNIAEoCzIKLnByb3Rvcy52MxIdCglwbGF5ZXJSb3QYDiABKAsyCi5wcm90b3MudjMSFQoNYXV0b0ZpcmVTdGF0ZRgPIAEoCBoyChBCdXR0b25TdGF0ZUVudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEi4QEKDlNfRW50aXR5Q3JlYXRlEhMKC25ldHdvcmtlZElkGAEgASgFEgoKAmhwGAIgASgFEhcKA3BvcxgDIAEoCzIKLnByb3Rvcy52MxIXCgNyb3QYBCABKAsyCi5wcm90b3MudjMSDwoHZW5lbXlJZBgFIAEoBRItCgplbnRpdHlUeXBlGAYgASgOMhkucHJvdG9zLlNDcmVhdGVFbnRpdHlUeXBlEg4KBmFpSG9zdBgHIAEoCRINCgVsZXZlbBgIIAEoBRIKCgJ0ZBgJIAEoBRIRCglleHRyYUluZm8YCiADKAUixAEKDlNfRW50aXR5U3RhdHVzEhMKC25ldHdvcmtlZElkGAEgASgFEgoKAmhwGAIgASgFEg0KBW1heEhwGAMgASgFEgoKAm1wGAQgASgFEkAKDWF0dGFjaFBvaW50SHAYBSADKAsyKS5wcm90b3MuU19FbnRpdHlTdGF0dXMuQXR0YWNoUG9pbnRIcEVudHJ5GjQKEkF0dGFjaFBvaW50SHBFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIiEKDkNTX1JhbmRvbVNraWxsEg8KB3NraWxsSWQYASABKAUiRwoRQ1NfQnRBY3Rpb25DaGFuZ2USEwoLbmV0d29ya2VkSWQYASABKAUSDgoGbm9kZUlkGAIgASgFEg0KBWlzRW5kGAMgASgIIr4BCg5DU19Nb25zdGVyTW92ZRITCgtuZXR3b3JrZWRJZBgBIAEoBRIJCgF4GAIgASgCEgkKAXkYAyABKAISCQoBehgEIAEoAhIKCgJyeBgFIAEoAhIKCgJyeRgGIAEoAhIKCgJyehgHIAEoAhITCgtyaWNoQWlTcGVlZBgIIAEoAhITCgtyaWNoQWlEZXN0WBgJIAEoAhITCgtyaWNoQWlEZXN0WRgKIAEoAhITCgtyaWNoQWlEZXN0WhgLIAEoAiKTAQoUQ1NfUXVlc3RNb25pdG9yRXZlbnQSFwoPbW9uaXRvck5hbWVFbnVtGAEgASgFEgwKBHZhbDEYAiABKAUSDAoEdmFsMhgDIAEoBRIMCgR2YWwzGAQgASgFEgwKBHZhbDQYBSABKAUSDAoEdmFsNRgGIAEoBRIMCgR2YWw2GAcgASgFEg4KBnBsYXllchgIIAEoCSLOAQoVU19JbnRlcmFjdGl2ZVVuaXRCaW5kEhMKC25ldHdvcmtlZElkGAEgASgFEgoKAmhwGAIgASgFEhcKA3BvcxgDIAEoCzIKLnByb3Rvcy52MxIXCgNyb3QYBCABKAsyCi5wcm90b3MudjMSFQoNaW50ZXJhY3RpdmVJZBgFIAEoBRIcChRpZDRCaW5kTmV0d29ya2VkVW5pdBgGIAEoBRItCgplbnRpdHlUeXBlGAcgASgOMhkucHJvdG9zLlNDcmVhdGVFbnRpdHlUeXBlIqgBCgxTX0NyZWF0ZURyb3ASEwoLbmV0d29ya2VkSWQYASABKAUSFwoPZnJvbU5ldHdvcmtlZElkGAIgASgFEhQKDGRyb3BFbnRpdHlJZBgDIAEoBRISCgpkcm9wSXRlbUlkGAQgASgFEhMKC2Ryb3BJdGVtTnVtGAUgASgFEhcKA3BvcxgGIAEoCzIKLnByb3Rvcy52MxISCgp0b1BsYXllcklkGAcgASgJIpUBChFTX0dhbWVTdGF0ZUNoYW5nZRIyCgVzdGF0ZRgBIAEoDjIjLnByb3Rvcy5TX0dhbWVTdGF0ZUNoYW5nZS5HYW1lU3RhdGUiTAoJR2FtZVN0YXRlEggKBG5vbmUQABILCgd3YWl0aW5nEAESCQoFc3RhcnQQAhIKCgZzZXR0bGUQAxIICgRmYWlsEAQSBwoDZW5kEAUiUgoPU19FbnRpdHlEZXN0cm95EhMKC25ldHdvcmtlZElkGAEgASgFEhAKCHBsYXllcklkGAIgASgJEhgKEGZhbGxiYWNrRW50aXR5SWQYAyABKAUiawoRU19BZGRPclJlbW92ZUJ1ZmYSEwoLbmV0d29ya2VkSWQYASABKAUSDgoGYnVmZklkGAIgASgFEgwKBHR5cGUYAyABKAUSDQoFbGF5ZXIYBCABKAUSFAoMY3JlYXRvck5ldElkGAUgASgFIs8BCg5TX1NldHRsZVN0YXR1cxIuCgR2b3RlGAEgAygLMiAucHJvdG9zLlNfU2V0dGxlU3RhdHVzLlZvdGVFbnRyeRIQCghkZWFkbGluZRgCIAEoBRpMCglWb3RlRW50cnkSCwoDa2V5GAEgASgJEi4KBXZhbHVlGAIgASgOMh8ucHJvdG9zLlNfU2V0dGxlU3RhdHVzLlZvdGVUeXBlOgI4ASItCghWb3RlVHlwZRIICgRub25lEAASDAoIY29udGludWUQARIJCgVsZWF2ZRACIjIKDkNTX0J0U2hhcmVkVmFyEiAKA3ZhchgBIAEoCzITLnByb3Rvcy5CdFNoYXJlZFZhciI1Cg5TX0FpSG9zdENoYW5nZRITCgtuZXR3b3JrZWRJZBgBIAEoBRIOCgZhaUhvc3QYAiABKAkiJQoSU19FbmRsZXNzTmV4dFF1ZXN0Eg8KB1F1ZXN0SWQYASABKAUiRQoeU19JbnRlcmFjdGlvblRhc2tTdGF5VGltZUV2ZW50EhAKCGVudGl0eUlkGAEgASgFEhEKCWV2ZW50VHlwZRgCIAEoBSJmChVDX0NyZWF0ZVdvb2Rlbk1vbnN0ZXISCgoCaHAYASABKAUSFwoDcG9zGAIgASgLMgoucHJvdG9zLnYzEhcKA3JvdBgDIAEoCzIKLnByb3Rvcy52MxIPCgdlbmVteUlkGAQgASgFIkkKCUNTX0RhbWFnZRITCgtuZXR3b3JrZWRJZBgBIAEoBRIOCgZkYW1hZ2UYAiABKAUSFwoDcG9zGAMgASgLMgoucHJvdG9zLnYzIiIKBENfR00SCwoDY21kGAEgASgJEg0KBXBhcmFtGAIgASgJIiEKCkNfUGlja0Ryb3ASEwoLbmV0d29ya2VkSWQYASABKAUiawoPQ19QbGF5ZXJDb21tYW5kEiwKA2NtZBgBIAEoDjIfLnByb3Rvcy5DX1BsYXllckNvbW1hbmQuQ29tbWFuZCIqCgdDb21tYW5kEggKBG5vbmUQABIJCgVyZWFkeRABEgoKBnNldHRsZRACIjIKDENfUmVwb3J0QXR0chITCgtuZXR3b3JrZWRJZBgBIAEoBRINCgVhdHRycxgCIAMoBSIhCgpDX0ludGVyYWN0EhMKC25ldHdvcmtlZElkGAEgASgFIiIKEENTX0VuZGxlc3NDaG9vc2USDgoGY2hvb3NlGAEgASgFImUKClNfQ2hhckNhbXASKgoEY2FtcBgBIAMoCzIcLnByb3Rvcy5TX0NoYXJDYW1wLkNhbXBFbnRyeRorCglDYW1wRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASIxCg1TX1BsYXllckxlYXZlEhAKCHBsYXllcklkGAEgASgJEg4KBnJlYXNvbhgCIAEoBSI2ChJTX0VuZGxlc3NXaWxsTGVhdmUSEAoIcGxheWVySWQYASABKAkSDgoGcmVhc29uGAIgASgFIqQCChpDU19SZXBvcnRNb2RCdWZmQW5kU2tpbGxMdhITCgtuZXR3b3JrZWRJZBgBIAEoBRJCCghtb2RCdWZmcxgCIAMoCzIwLnByb3Rvcy5DU19SZXBvcnRNb2RCdWZmQW5kU2tpbGxMdi5Nb2RCdWZmc0VudHJ5EkgKC3NraWxsTGV2ZWxzGAMgAygLMjMucHJvdG9zLkNTX1JlcG9ydE1vZEJ1ZmZBbmRTa2lsbEx2LlNraWxsTGV2ZWxzRW50cnkaLwoNTW9kQnVmZnNFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBGjIKEFNraWxsTGV2ZWxzRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASJQChZDU19CZUF0dGFjaFBvaW50RGFtYWdlEhMKC25ldHdvcmtlZElkGAEgASgFEg8KB3BvaW50SWQYAiABKAUSEAoIY2hhbmdlSHAYAyABKAUiVwoPQ1NfUmVzdXJyZWN0aW9uEhMKC25ldHdvcmtlZElkGAEgASgFEhMKC3JlbWFpbkNvdW50GAIgASgFEgoKAm9rGAMgASgIEg4KBmdpdmVVcBgEIAEoCCJSCgxTX1BsYXllckRlYWQSEwoLbmV0d29ya2VkSWQYASABKAkSEwoLcmVtYWluQ291bnQYAiABKAUSGAoQd2lsbERpZVRpbWVzdGFtcBgDIAEoAyI4Cg5DU19GYWx0ZXJFdmVudBITCgtuZXR3b3JrZWRJZBgBIAEoBRIRCglldmVudFR5cGUYAiABKAUiRQoVQ1NfQ3JlYXRlQWxsaWVkRW50aXR5EhQKDGNyZWF0b3JOZXRJZBgBIAEoBRIWCg5hbGxpZWRFbnRpdHlJZBgCIAEoBSIwCgtTX09wZW5RdWVzdBIPCgdRdWVzdElkGAEgASgFEhAKCHBsYXllcklkGAIgASgJIjUKE1NfVGFnVGhyZXNob2xkRXZlbnQSCwoDdmFsGAEgASgFEhEKCW1vbml0b3JJZBgCIAEoBSKEAgoOQ1NfQ3JlYXRlVG93ZXISFAoMY3JlYXRvck5ldElkGAEgASgFEhYKDmFsbGllZEVudGl0eUlkGAIgASgFEj4KDG1vZEJ1ZmZMYXllchgDIAMoCzIoLnByb3Rvcy5DU19DcmVhdGVUb3dlci5Nb2RCdWZmTGF5ZXJFbnRyeRIXCgNwb3MYBCABKAsyCi5wcm90b3MudjMSFwoDcm90GAUgASgLMgoucHJvdG9zLnYzEg4KBnJlbW92ZRgGIAEoCBINCgVzZXFJZBgHIAEoBRozChFNb2RCdWZmTGF5ZXJFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIlsKHVNfSW50ZXJhY3Rpb25UYXNrRGlnZ2luZ0V2ZW50EhAKCGVudGl0eUlkGAEgASgFEhEKCWV2ZW50VHlwZRgCIAEoBRIVCg1jdXJEaWdnaW5UaW1lGAMgASgFIjgKEVNfQ2hhckVudGVyTm90aWZ5EhEKCWNoYXJOZXRJZBgBIAEoBRIQCghvYmpOZXRJZBgCIAEoBSJ0CgpTX0Ryb3BTaG93EjQKCWRyb3BJdGVtcxgBIAMoCzIhLnByb3Rvcy5TX0Ryb3BTaG93LkRyb3BJdGVtc0VudHJ5GjAKDkRyb3BJdGVtc0VudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToCOAEiiQEKCkhpdEZseURhdGESHAoIVmVsb2NpdHkYASABKAsyCi5wcm90b3MudjMSEAoIRHVyYXRpb24YAiABKAUSEQoJU3RvcExheWVyGAMgASgFEhIKClN0dWNrTGF5ZXIYBCABKAUSDwoHR3Jhdml0eRgFIAEoAhITCgtEYW1hZ2VWYWx1ZRgGIAEoAiJCCg9DU19IaXRGbHlOb3RpZnkSDQoFTmV0SWQYASABKAUSIAoEZGF0YRgCIAEoCzISLnByb3Rvcy5IaXRGbHlEYXRhIpMCChFDU19TaGllbGREYXRhU3luYxI4CgpzaGllbGRUeXBlGAEgASgOMiQucHJvdG9zLkNTX1NoaWVsZERhdGFTeW5jLlNoaWVsZFR5cGUSEAoIb3duZXJOaWQYAiABKAUSFAoMbWF0ZXJpYWxUeXBlGAMgASgFEhEKCWN1clNoaWVsZBgEIAEoAhIRCgltYXhTaGllbGQYBSABKAISCwoDcmVnGAYgASgCEhEKCWRlbGF5VGltZRgHIAEoAhIQCghjYW5TdGFjaxgIIAEoCBITCgtub3RTdGFja01heBgJIAEoCCIvCgpTaGllbGRUeXBlEgoKBk5vcm1hbBAAEgkKBUxpbWl0EAESCgoGU2FmZXR5EAIigQEKFUNTX0NyZWF0ZUVuZW15QnlFbmVteRIUCgxjcmVhdG9yTmV0SWQYASABKAUSFAoMZW5lbXlMZXZlbElkGAIgASgFEhcKA3BvcxgDIAEoCzIKLnByb3Rvcy52MxIXCgNyb3QYBCABKAsyCi5wcm90b3MudjMSCgoCbHYYBSABKAUiPwoOQ1NfRGFtYWdlQmF0Y2gSCwoDbmlkGAEgAygFEg4KBmRhbWFnZRgCIAMoBRIQCghhdHRhY2tlchgDIAMoBSIkCg1TX0VuZW15UmVtb3ZlEhMKC25ldHdvcmtlZElkGAEgAygFIh4KDlNfUXVlc3RUYWdTeW5jEgwKBHRhZ3MYASADKAUiTQoTU19Ob3RpZnlFbnRpdHlFdmVudBITCgtuZXR3b3JrZWRJZBgBIAEoBRIQCghlbnRpdHlJZBgCIAEoBRIPCgdldmVudElkGAMgASgFIl0KGENfV2hlZWxDcmVhdGVJbnRlcmFjdGl2ZRIPCgdsZXZlbElkGAEgASgFEhcKA3BvcxgCIAEoCzIKLnByb3Rvcy52MxIXCgNyb3QYAyABKAsyCi5wcm90b3MudjMiCwoJQ1NfU2V0dGxlImsKEUNfQWRkT3JSZW1vdmVCdWZmEhMKC25ldHdvcmtlZElkGAEgASgFEg4KBmJ1ZmZJZBgCIAEoBRIMCgR0eXBlGAMgASgFEg0KBWxheWVyGAQgASgFEhQKDGNyZWF0b3JOZXRJZBgFIAEoBSJhChNTX0FzeW5jU2V0dGxlTm90aWZ5EhUKDXBsYXllcnNJbkFyZWEYASADKAkSFgoOcGxheWVyc091dEFyZWEYAiADKAkSGwoTd2lsbFNldHRsZVRpbWVTdGFtcBgDIAEoAyI3Cg5DU19Td2l0Y2hDaGFyYRIQCghwbGF5ZXJJZBgBIAEoCRITCgtjaGFyYWN0ZXJJZBgCIAEoBSI0CgtTX0NoYXJhRGVhZBITCgtuZXR3b3JrZWRJZBgBIAEoBRIQCghyZWFsRGVhZBgCIAEoCCKVAgoSSGl0Rmx5QWRzb3JiZWREYXRhEhwKCFZlbG9jaXR5GAEgASgLMgoucHJvdG9zLnYzEhAKCER1cmF0aW9uGAIgASgFEhEKCVN0b3BMYXllchgDIAEoBRISCgpTdHVja0xheWVyGAQgASgFEg0KBUZvcmNlGAUgASgCEhcKD0ZvbGxvd1RhcmdldE5pZBgGIAEoBRIVCg1TdGlja09uR3JvdW5kGAcgASgIEhYKDkhpdEZseUR1cmF0aW9uGAggASgFEhoKEkFkc29ycHRpb25JbnRlcnZhbBgJIAEoBRIaChJBZHNvcmJNb3ZlRHVyYXRpb24YCiABKAUSGQoRVXNlUmVhbHRpbWVUYXJnZXQYCyABKAgiUgoXQ1NfSGl0Rmx5QWRzb3JiZWROb3RpZnkSDQoFTmV0SWQYASABKAUSKAoEZGF0YRgCIAEoCzIaLnByb3Rvcy5IaXRGbHlBZHNvcmJlZERhdGEiHwoPU19FeHBSYXRlTm90aWZ5EgwKBHJhdGUYASABKAIiPgoMU19QaWNrVXBEcm9wEg0KBW5ldElkGAEgASgFEg4KBml0ZW1JZBgCIAEoBRIPCgdpdGVtTnVtGAMgASgFIjIKFVNfRW5lbXlHcm91cFRocmVhdEJveBIZCgVib3hlcxgBIAMoCzIKLnByb3Rvcy52MyINCgtTX0dhbWVTdGFydCIlChFDX0xvYWRpbmdQcm9ncmVzcxIQCghwcm9ncmVzcxgBIAEoBSKSAQoPQ19TZXR0bGVEYXRhUmVxEjgKCFN0YXREYXRhGAEgAygLMiYucHJvdG9zLkNfU2V0dGxlRGF0YVJlcS5TdGF0QWN0aW9uRGF0YRpFCg5TdGF0QWN0aW9uRGF0YRIQCghTdGF0VHlwZRgBIAEoCRINCgVWYWx1ZRgCIAEoBRISCgpBY3Rpb25UeXBlGAMgASgFIisKClNfVW5pdERlYWQSDQoFbmV0SWQYASABKAUSDgoGa2lsbGVyGAIgASgFIjIKA01vZBINCgVTZXFJRBgBIAEoBRIOCgZJdGVtSUQYAiABKAUSDAoEUmFuaxgDIAEoBSKgAgoGRnJhbWVTEg0KBVNlcUlEGAEgASgFEg4KBkl0ZW1JRBgCIAEoBRIMCgRSYW5rGAMgASgFEiYKBE1vZHMYBCADKAsyGC5wcm90b3MuRnJhbWVTLk1vZHNFbnRyeRImCghTa2luSW5mbxgFIAEoCzIULnByb3Rvcy5Ta2luSXRlbUluZm8SLgoIU2tpbGxNYXAYBiADKAsyHC5wcm90b3MuRnJhbWVTLlNraWxsTWFwRW50cnkaOAoJTW9kc0VudHJ5EgsKA2tleRgBIAEoBRIaCgV2YWx1ZRgCIAEoCzILLnByb3Rvcy5Nb2Q6AjgBGi8KDVNraWxsTWFwRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASKNAgoHV2VhcG9uUxINCgVTZXFJRBgBIAEoBRIOCgZJdGVtSUQYAiABKAUSDAoEUmFuaxgDIAEoBRInCgRNb2RzGAQgAygLMhkucHJvdG9zLldlYXBvblMuTW9kc0VudHJ5EjsKDlNsb3RBdHRhY2htZW50GAUgAygLMiMucHJvdG9zLldlYXBvblMuU2xvdEF0dGFjaG1lbnRFbnRyeRo4CglNb2RzRW50cnkSCwoDa2V5GAEgASgFEhoKBXZhbHVlGAIgASgLMgsucHJvdG9zLk1vZDoCOAEaNQoTU2xvdEF0dGFjaG1lbnRFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIt4BCgRQZXRTEg0KBVNlcUlEGAEgASgFEg0KBVBldElEGAMgASgFEg4KBkl0ZW1JRBgEIAEoBRIMCgROYW1lGAUgASgJEg0KBUxpZ2h0GAYgASgIEgwKBEdlbmUYByADKAUSDgoGRmlndXJlGAggASgCEg0KBVNjYWxlGAkgASgCEiQKBE1vZHMYCiADKAsyFi5wcm90b3MuUGV0Uy5Nb2RzRW50cnkaOAoJTW9kc0VudHJ5EgsKA2tleRgBIAEoBRIaCgV2YWx1ZRgCIAEoCzILLnByb3Rvcy5Nb2Q6AjgBIqUBCgZNZWNoYVMSDQoFU2VxSUQYASABKAUSDAoEU2xvdBgCIAEoBRIOCgZJdGVtSUQYAyABKAUSDAoEUmFuaxgEIAEoBRImCgRNb2RzGAUgAygLMhgucHJvdG9zLk1lY2hhUy5Nb2RzRW50cnkaOAoJTW9kc0VudHJ5EgsKA2tleRgBIAEoBRIaCgV2YWx1ZRgCIAEoCzILLnByb3Rvcy5Nb2Q6AjgBIjEKDlBsYXllclBvc2l0aW9uEgkKAVgYASABKAISCQoBWRgCIAEoAhIJCgFaGAMgASgCIrADChVTY2VuZVJvb21QbGF5ZXJTdGF0dXMSCwoDVUlEGAEgASgJEhMKC0NoYXJhY3RlcklEGAIgASgFEh0KBUZyYW1lGAMgASgLMg4ucHJvdG9zLkZyYW1lUxIfCgZXZWFwb24YBCABKAsyDy5wcm90b3MuV2VhcG9uUxIpCglQbGF5ZXJQb3MYBSABKAsyFi5wcm90b3MuUGxheWVyUG9zaXRpb24SEAoITmlja25hbWUYBiABKAkSEQoJR3VpbGROYW1lGAcgASgJEgwKBEljb24YCCABKAkSEQoJSWNvbkZyYW1lGAkgASgJEg8KB1JSTGV2ZWwYCiABKAUSDwoHTVJMZXZlbBgLIAEoBRIUCgxDaGFyYWN0ZXJJRDIYDCABKAUSHgoGRnJhbWUyGA0gASgLMg4ucHJvdG9zLkZyYW1lUxIgCgdXZWFwb24yGA4gASgLMg8ucHJvdG9zLldlYXBvblMSDQoFVGl0bGUYDyABKAkSGQoDUGV0GBAgASgLMgwucHJvdG9zLlBldFMSIAoITWVjaGFBcnIYESADKAsyDi5wcm90b3MuTWVjaGFTIloKE1NjZW5lUm9vbVN0YXR1c1B1c2gSEwoLU2NlbmVSb29tSUQYASABKAkSLgoHUGxheWVycxgCIAMoCzIdLnByb3Rvcy5TY2VuZVJvb21QbGF5ZXJTdGF0dXMiUwocU2NlbmVSb29tU3RhdHVzUmVwb3J0UmVxdWVzdBIzCgxQbGF5ZXJTdGF0dXMYASABKAsyHS5wcm90b3MuU2NlbmVSb29tUGxheWVyU3RhdHVzIhgKFkNyZWF0ZVNjZW5lUm9vbVJlcXVlc3QiLgoXQ3JlYXRlU2NlbmVSb29tUmVzcG9uc2USEwoLU2NlbmVSb29tSUQYASABKAkiQAocUmVtb3RlQ3JlYXRlU2NlbmVSb29tUmVxdWVzdBILCgNVSUQYASABKAkSEwoLU2NlbmVSb29tSUQYAiABKAkiKwoUSm9pblNjZW5lUm9vbVJlcXVlc3QSEwoLU2NlbmVSb29tSUQYASABKAkiLAoVSm9pblNjZW5lUm9vbVJlc3BvbnNlEhMKC1NjZW5lUm9vbUlEGAEgASgJIj4KGlJlbW90ZUpvaW5TY2VuZVJvb21SZXF1ZXN0EgsKA1VJRBgBIAEoCRITCgtTY2VuZVJvb21JRBgCIAEoCSIXChVMZWF2ZVNjZW5lUm9vbVJlcXVlc3QiLQoWTGVhdmVTY2VuZVJvb21SZXNwb25zZRITCgtTY2VuZVJvb21JRBgBIAEoCSIUChJMZWF2ZVNjZW5lUm9vbVB1c2giPwobUmVtb3RlTGVhdmVTY2VuZVJvb21SZXF1ZXN0EgsKA1VJRBgBIAEoCRITCgtTY2VuZVJvb21JRBgCIAEoCSJIChBTY2VuZU1vdmVSZXF1ZXN0EhMKC1NjZW5lUm9vbUlEGAEgASgJEgkKAVgYAiABKAISCQoBWRgDIAEoAhIJCgFaGAQgASgCIhMKEVNjZW5lTW92ZVJlc3BvbnNlIkgKFUVudGVyU2NlbmVSb29tUmVxdWVzdBIjCgRUeXBlGAEgASgOMhUucHJvdG9zLlNjZW5lUm9vbVR5cGUSCgoCSUQYAiABKAkiUgoWRW50ZXJTY2VuZVJvb21SZXNwb25zZRIjCgRUeXBlGAEgASgOMhUucHJvdG9zLlNjZW5lUm9vbVR5cGUSEwoLU2NlbmVSb29tSUQYAiABKAkikgEKGVNjZW5lUm9vbVBsYXllclN0YXR1c1B1c2gSMwoEVHlwZRgBIAEoDjIlLnByb3Rvcy5TY2VuZVJvb21QbGF5ZXJTdGF0dXNQdXNoVHlwZRILCgNVSUQYAiABKAkSMwoMUGxheWVyU3RhdHVzGAMgASgLMh0ucHJvdG9zLlNjZW5lUm9vbVBsYXllclN0YXR1cyIsChpJbnZpdGVKb2luU2NlbmVSb29tUmVxdWVzdBIOCgZUYXJnZXQYASABKAkiMgobSW52aXRlSm9pblNjZW5lUm9vbVJlc3BvbnNlEhMKC1NjZW5lUm9vbUlEGAEgASgJIk0KF0ludml0ZUpvaW5TY2VuZVJvb21QdXNoEgsKA1VJRBgBIAEoCRIQCghOaWNrbmFtZRgCIAEoCRITCgtTY2VuZVJvb21JRBgDIAEoCSJSCh5JbnZpdGVKb2luQmFja1NjZW5lUm9vbVJlcXVlc3QSDgoGQWNjZXB0GAEgASgIEgsKA1VJRBgCIAEoCRITCgtTY2VuZVJvb21JRBgDIAEoCSIhCh9JbnZpdGVKb2luQmFja1NjZW5lUm9vbVJlc3BvbnNlIlQKG0ludml0ZUpvaW5CYWNrU2NlbmVSb29tUHVzaBIOCgZBY2NlcHQYASABKAgSEAoITmlja25hbWUYAiABKAkSEwoLU2NlbmVSb29tSUQYAyABKAkiRQoVUm9vbUludGVyYWN0aXZlU3RhdHVzEg8KB0V4Y2VsSUQYASABKAUSDQoFUGFyYW0YAiADKAUSDAoEVGltZRgDIAEoAyJjCh1TY2VuZUludGVyYWN0aXZlQ2hhbmdlUmVxdWVzdBItCgZTdGF0dXMYASABKAsyHS5wcm90b3MuUm9vbUludGVyYWN0aXZlU3RhdHVzEhMKC1NjZW5lUm9vbUlEGAIgASgJIlcKHVNjZW5lSW50ZXJhY3RpdmVTdGF0dXNBbGxQdXNoEjYKD0ludGVyYWN0aXZlTGlzdBgBIAMoCzIdLnByb3Rvcy5Sb29tSW50ZXJhY3RpdmVTdGF0dXMiUQogU2NlbmVJbnRlcmFjdGl2ZVN0YXR1c0NoYW5nZVB1c2gSLQoGU3RhdHVzGAEgASgLMh0ucHJvdG9zLlJvb21JbnRlcmFjdGl2ZVN0YXR1cyLXAQoXU2NlbmVDcmVhdGVHYW1lUm9vbVB1c2gSEwoLU2NlbmVSb29tSWQYASABKAkSCwoDRXJyGAIgASgJEg8KB0xldmVsSWQYAyABKAUSPwoLUGxheWVyRGF0YXMYBCADKAsyKi5wcm90b3MuU2NlbmVDcmVhdGVHYW1lUm9vbVB1c2guUGxheWVyRGF0YRIZChFBbGVydExldmVsQnVmZklkcxgFIAMoBRotCgpQbGF5ZXJEYXRhEgsKA1VJRBgBIAEoCRISCgpmcmFtZVNlcUlkGAIgASgFIkQKDVNjZW5lUm9vbUluZm8SEwoLU2NlbmVSb29tSUQYASABKAkSCwoDTnVtGAIgASgFEhEKCVBsYXllck51bRgDIAEoBSJKChdHZXRTY2VuZVJvb21MaXN0UmVxdWVzdBIjCgRUeXBlGAEgASgOMhUucHJvdG9zLlNjZW5lUm9vbVR5cGUSCgoCaWQYAiABKAkibQoYR2V0U2NlbmVSb29tTGlzdFJlc3BvbnNlEiMKBFR5cGUYASABKA4yFS5wcm90b3MuU2NlbmVSb29tVHlwZRIsCg1TY2VuZVJvb21MaXN0GAIgAygLMhUucHJvdG9zLlNjZW5lUm9vbUluZm8iLgoXSm9pblNjZW5lUm9vbVBvc1JlcXVlc3QSEwoLU2NlbmVSb29tSUQYASABKAkiLwoYSm9pblNjZW5lUm9vbVBvc1Jlc3BvbnNlEhMKC1NjZW5lUm9vbUlEGAEgASgJIq4BChNUb3duSW50ZXJhY3RpdmVJbmZvEgsKA1VJRBgBIAEoCRIWCg5JbnRlcmFjdGl2ZVVJRBgCIAEoBRIaChJJbnRlcmFjdGl2ZUxldmVsSUQYAyABKAUSIwoDUG9zGAQgASgLMhYucHJvdG9zLlBsYXllclBvc2l0aW9uEiMKA1JvdBgFIAEoCzIWLnByb3Rvcy5QbGF5ZXJQb3NpdGlvbhIMCgRUeXBlGAYgASgJIpkBChxDcmVhdGVUb3duSW50ZXJhY3RpdmVSZXF1ZXN0EhMKC1NjZW5lUm9vbUlEGAEgASgJEhoKEkludGVyYWN0aXZlTGV2ZWxJRBgCIAEoBRIjCgNQb3MYAyABKAsyFi5wcm90b3MuUGxheWVyUG9zaXRpb24SIwoDUm90GAQgASgLMhYucHJvdG9zLlBsYXllclBvc2l0aW9uIlkKHUNyZWF0ZVRvd25JbnRlcmFjdGl2ZVJlc3BvbnNlEjgKE1Rvd25JbnRlcmFjdGl2ZUluZm8YASABKAsyGy5wcm90b3MuVG93bkludGVyYWN0aXZlSW5mbyJZChxDaGFuZ2VUb3duSW50ZXJhY3RpdmVSZXF1ZXN0EhYKDkludGVyYWN0aXZlVUlEGAEgASgFEgwKBFR5cGUYAiABKAkSEwoLU2NlbmVSb29tSUQYAyABKAkiSwocRGVsZXRlVG93bkludGVyYWN0aXZlUmVxdWVzdBIWCg5JbnRlcmFjdGl2ZVVJRBgBIAEoBRITCgtTY2VuZVJvb21JRBgCIAEoCSJSChZUb3duQWxsSW50ZXJhY3RpdmVQdXNoEjgKE1Rvd25JbnRlcmFjdGl2ZUxpc3QYASADKAsyGy5wcm90b3MuVG93bkludGVyYWN0aXZlSW5mbyJjChlUb3duU2luZ2xlSW50ZXJhY3RpdmVQdXNoEjgKE1Rvd25JbnRlcmFjdGl2ZUluZm8YASABKAsyGy5wcm90b3MuVG93bkludGVyYWN0aXZlSW5mbxIMCgRUeXBlGAIgASgFIlUKEFdlYXBvblBsYWNlbWVudFMSDgoGSXRlbUlEGAEgASgFEg4KBlN0YXJ0WBgCIAEoBRIOCgZTdGFydFkYAyABKAUSEQoJRGlyZWN0aW9uGAQgASgFIu4BCiJTY2VuZVJvb21QbGF5ZXJXZWFwb25QbGFjZW1lbnRQdXNoEgsKA1VJRBgBIAEoCRJYCg9XZWFwb25QbGFjZW1lbnQYAiADKAsyPy5wcm90b3MuU2NlbmVSb29tUGxheWVyV2VhcG9uUGxhY2VtZW50UHVzaC5XZWFwb25QbGFjZW1lbnRFbnRyeRIPCgdNUkxldmVsGAMgASgFGlAKFFdlYXBvblBsYWNlbWVudEVudHJ5EgsKA2tleRgBIAEoBRInCgV2YWx1ZRgCIAEoCzIYLnByb3Rvcy5XZWFwb25QbGFjZW1lbnRTOgI4ASJoChhTY2VuZVBsYXllckFjdGlvblJlcXVlc3QSEwoLU2NlbmVSb29tSUQYASABKAkSJQoEVHlwZRgCIAEoDjIXLnByb3Rvcy5TY2VuZUFjdGlvblR5cGUSEAoIQWN0aW9uSUQYAyABKAkiGwoZU2NlbmVQbGF5ZXJBY3Rpb25SZXNwb25zZSJdChVTY2VuZVBsYXllckFjdGlvblB1c2gSCwoDVUlEGAEgASgJEiUKBFR5cGUYAiABKA4yFy5wcm90b3MuU2NlbmVBY3Rpb25UeXBlEhAKCEFjdGlvbklEGAMgASgJKlIKEVNDcmVhdGVFbnRpdHlUeXBlEgkKBWVuZW15EAASDwoLaW50ZXJhY3Rpb24QARIKCgZlbnRpdHkQAhIKCgZhbGxpZWQQAxIJCgV0b3dlchAEKmEKHVNjZW5lUm9vbVBsYXllclN0YXR1c1B1c2hUeXBlEhMKD1NDRU5FX1JPT01fSk9JThAAEhQKEFNDRU5FX1JPT01fTEVBVkUQARIVChFTQ0VORV9ST09NX1VQREFURRACKl4KDVNjZW5lUm9vbVR5cGUSEgoOU2NlbmVSb29tR3VpbGQQABIRCg1TY2VuZVJvb21DaXR5EAESEQoNU2NlbmVSb29tQmFzZRACEhMKD1NjZW5lUm9vbUJhdHRsZRADKlEKD1NjZW5lQWN0aW9uVHlwZRIjCh9TY2VuZUFjdGlvblR5cGVfV2hlZWxFeHByZXNzaW9uEAASGQoVU2NlbmVBY3Rpb25UeXBlX1doZWVsEAFiBnByb3RvMw=="), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[4]
  {
    typeof (SCreateEntityType),
    typeof (SceneRoomPlayerStatusPushType),
    typeof (SceneRoomType),
    typeof (SceneActionType)
  }, (Extension[]) null, new GeneratedClrTypeInfo[125]
  {
    new GeneratedClrTypeInfo(typeof (StatusRequest), (MessageParser) StatusRequest.Parser, new string[3]
    {
      "PlayerId",
      "RoomId",
      "Status"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StatusResponse), (MessageParser) StatusResponse.Parser, new string[2]
    {
      "RoomId",
      "StatusList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PlayerStatus), (MessageParser) PlayerStatus.Parser, new string[2]
    {
      "PlayerId",
      "Position"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (Position), (MessageParser) Position.Parser, new string[3]
    {
      "X",
      "Y",
      "Z"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PlayerAction), (MessageParser) PlayerAction.Parser, new string[5]
    {
      "PlayerId",
      "RoomId",
      "ActionTimestamp",
      "ActionType",
      "Foobar"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameUpdate), (MessageParser) FrameUpdate.Parser, new string[3]
    {
      "RoomId",
      "GameState",
      "Foobar"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SubPlayerAction), (MessageParser) SubPlayerAction.Parser, new string[2]
    {
      "MsgHead",
      "MsgBody"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SubPlayerActionFuck), (MessageParser) SubPlayerActionFuck.Parser, new string[2]
    {
      "K",
      "B"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (v3), (MessageParser) v3.Parser, new string[3]
    {
      "X",
      "Y",
      "Z"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BtSharedVar), (MessageParser) BtSharedVar.Parser, new string[9]
    {
      "NetworkedId",
      "Name",
      "Type",
      "IntValue",
      "StringValue",
      "V3X",
      "V3Y",
      "V3Z",
      "BoolValue"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_InputData), (MessageParser) CS_InputData.Parser, new string[15]
    {
      "NetworkedId",
      "Hors",
      "Vers",
      "MouseX",
      "MouseY",
      "LookVector",
      "FirePosition",
      "FireRotation",
      "ButtonState",
      "CamLocalPos",
      "CamRot",
      "CrossHairDir",
      "PlayerPos",
      "PlayerRot",
      "AutoFireState"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (S_EntityCreate), (MessageParser) S_EntityCreate.Parser, new string[10]
    {
      "NetworkedId",
      "Hp",
      "Pos",
      "Rot",
      "EnemyId",
      "EntityType",
      "AiHost",
      "Level",
      "Td",
      "ExtraInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_EntityStatus), (MessageParser) S_EntityStatus.Parser, new string[5]
    {
      "NetworkedId",
      "Hp",
      "MaxHp",
      "Mp",
      "AttachPointHp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (CS_RandomSkill), (MessageParser) CS_RandomSkill.Parser, new string[1]
    {
      "SkillId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_BtActionChange), (MessageParser) CS_BtActionChange.Parser, new string[3]
    {
      "NetworkedId",
      "NodeId",
      "IsEnd"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_MonsterMove), (MessageParser) CS_MonsterMove.Parser, new string[11]
    {
      "NetworkedId",
      "X",
      "Y",
      "Z",
      "Rx",
      "Ry",
      "Rz",
      "RichAiSpeed",
      "RichAiDestX",
      "RichAiDestY",
      "RichAiDestZ"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_QuestMonitorEvent), (MessageParser) CS_QuestMonitorEvent.Parser, new string[8]
    {
      "MonitorNameEnum",
      "Val1",
      "Val2",
      "Val3",
      "Val4",
      "Val5",
      "Val6",
      "Player"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_InteractiveUnitBind), (MessageParser) S_InteractiveUnitBind.Parser, new string[7]
    {
      "NetworkedId",
      "Hp",
      "Pos",
      "Rot",
      "InteractiveId",
      "Id4BindNetworkedUnit",
      "EntityType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_CreateDrop), (MessageParser) S_CreateDrop.Parser, new string[7]
    {
      "NetworkedId",
      "FromNetworkedId",
      "DropEntityId",
      "DropItemId",
      "DropItemNum",
      "Pos",
      "ToPlayerId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_GameStateChange), (MessageParser) S_GameStateChange.Parser, new string[1]
    {
      "State"
    }, (string[]) null, new Type[1]
    {
      typeof (S_GameStateChange.Types.GameState)
    }, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_EntityDestroy), (MessageParser) S_EntityDestroy.Parser, new string[3]
    {
      "NetworkedId",
      "PlayerId",
      "FallbackEntityId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_AddOrRemoveBuff), (MessageParser) S_AddOrRemoveBuff.Parser, new string[5]
    {
      "NetworkedId",
      "BuffId",
      "Type",
      "Layer",
      "CreatorNetId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_SettleStatus), (MessageParser) S_SettleStatus.Parser, new string[2]
    {
      "Vote",
      "Deadline"
    }, (string[]) null, new Type[1]
    {
      typeof (S_SettleStatus.Types.VoteType)
    }, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (CS_BtSharedVar), (MessageParser) CS_BtSharedVar.Parser, new string[1]
    {
      "Var"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_AiHostChange), (MessageParser) S_AiHostChange.Parser, new string[2]
    {
      "NetworkedId",
      "AiHost"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_EndlessNextQuest), (MessageParser) S_EndlessNextQuest.Parser, new string[1]
    {
      "QuestId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_InteractionTaskStayTimeEvent), (MessageParser) S_InteractionTaskStayTimeEvent.Parser, new string[2]
    {
      "EntityId",
      "EventType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_CreateWoodenMonster), (MessageParser) C_CreateWoodenMonster.Parser, new string[4]
    {
      "Hp",
      "Pos",
      "Rot",
      "EnemyId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_Damage), (MessageParser) CS_Damage.Parser, new string[3]
    {
      "NetworkedId",
      "Damage",
      "Pos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_GM), (MessageParser) C_GM.Parser, new string[2]
    {
      "Cmd",
      "Param"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_PickDrop), (MessageParser) C_PickDrop.Parser, new string[1]
    {
      "NetworkedId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_PlayerCommand), (MessageParser) C_PlayerCommand.Parser, new string[1]
    {
      "Cmd"
    }, (string[]) null, new Type[1]
    {
      typeof (C_PlayerCommand.Types.Command)
    }, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_ReportAttr), (MessageParser) C_ReportAttr.Parser, new string[2]
    {
      "NetworkedId",
      "Attrs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_Interact), (MessageParser) C_Interact.Parser, new string[1]
    {
      "NetworkedId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_EndlessChoose), (MessageParser) CS_EndlessChoose.Parser, new string[1]
    {
      "Choose"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_CharCamp), (MessageParser) S_CharCamp.Parser, new string[1]
    {
      "Camp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (S_PlayerLeave), (MessageParser) S_PlayerLeave.Parser, new string[2]
    {
      "PlayerId",
      "Reason"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_EndlessWillLeave), (MessageParser) S_EndlessWillLeave.Parser, new string[2]
    {
      "PlayerId",
      "Reason"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_ReportModBuffAndSkillLv), (MessageParser) CS_ReportModBuffAndSkillLv.Parser, new string[3]
    {
      "NetworkedId",
      "ModBuffs",
      "SkillLevels"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[2]),
    new GeneratedClrTypeInfo(typeof (CS_BeAttachPointDamage), (MessageParser) CS_BeAttachPointDamage.Parser, new string[3]
    {
      "NetworkedId",
      "PointId",
      "ChangeHp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_Resurrection), (MessageParser) CS_Resurrection.Parser, new string[4]
    {
      "NetworkedId",
      "RemainCount",
      "Ok",
      "GiveUp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_PlayerDead), (MessageParser) S_PlayerDead.Parser, new string[3]
    {
      "NetworkedId",
      "RemainCount",
      "WillDieTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_FalterEvent), (MessageParser) CS_FalterEvent.Parser, new string[2]
    {
      "NetworkedId",
      "EventType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_CreateAlliedEntity), (MessageParser) CS_CreateAlliedEntity.Parser, new string[2]
    {
      "CreatorNetId",
      "AlliedEntityId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_OpenQuest), (MessageParser) S_OpenQuest.Parser, new string[2]
    {
      "QuestId",
      "PlayerId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_TagThresholdEvent), (MessageParser) S_TagThresholdEvent.Parser, new string[2]
    {
      "Val",
      "MonitorId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_CreateTower), (MessageParser) CS_CreateTower.Parser, new string[7]
    {
      "CreatorNetId",
      "AlliedEntityId",
      "ModBuffLayer",
      "Pos",
      "Rot",
      "Remove",
      "SeqId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (S_InteractionTaskDiggingEvent), (MessageParser) S_InteractionTaskDiggingEvent.Parser, new string[3]
    {
      "EntityId",
      "EventType",
      "CurDigginTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_CharEnterNotify), (MessageParser) S_CharEnterNotify.Parser, new string[2]
    {
      "CharNetId",
      "ObjNetId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_DropShow), (MessageParser) S_DropShow.Parser, new string[1]
    {
      "DropItems"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (HitFlyData), (MessageParser) HitFlyData.Parser, new string[6]
    {
      "Velocity",
      "Duration",
      "StopLayer",
      "StuckLayer",
      "Gravity",
      "DamageValue"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_HitFlyNotify), (MessageParser) CS_HitFlyNotify.Parser, new string[2]
    {
      "NetId",
      "Data"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_ShieldDataSync), (MessageParser) CS_ShieldDataSync.Parser, new string[9]
    {
      "ShieldType",
      "OwnerNid",
      "MaterialType",
      "CurShield",
      "MaxShield",
      "Reg",
      "DelayTime",
      "CanStack",
      "NotStackMax"
    }, (string[]) null, new Type[1]
    {
      typeof (CS_ShieldDataSync.Types.ShieldType)
    }, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_CreateEnemyByEnemy), (MessageParser) CS_CreateEnemyByEnemy.Parser, new string[5]
    {
      "CreatorNetId",
      "EnemyLevelId",
      "Pos",
      "Rot",
      "Lv"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_DamageBatch), (MessageParser) CS_DamageBatch.Parser, new string[3]
    {
      "Nid",
      "Damage",
      "Attacker"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_EnemyRemove), (MessageParser) S_EnemyRemove.Parser, new string[1]
    {
      "NetworkedId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_QuestTagSync), (MessageParser) S_QuestTagSync.Parser, new string[1]
    {
      "Tags"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_NotifyEntityEvent), (MessageParser) S_NotifyEntityEvent.Parser, new string[3]
    {
      "NetworkedId",
      "EntityId",
      "EventId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_WheelCreateInteractive), (MessageParser) C_WheelCreateInteractive.Parser, new string[3]
    {
      "LevelId",
      "Pos",
      "Rot"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_Settle), (MessageParser) CS_Settle.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_AddOrRemoveBuff), (MessageParser) C_AddOrRemoveBuff.Parser, new string[5]
    {
      "NetworkedId",
      "BuffId",
      "Type",
      "Layer",
      "CreatorNetId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_AsyncSettleNotify), (MessageParser) S_AsyncSettleNotify.Parser, new string[3]
    {
      "PlayersInArea",
      "PlayersOutArea",
      "WillSettleTimeStamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_SwitchChara), (MessageParser) CS_SwitchChara.Parser, new string[2]
    {
      "PlayerId",
      "CharacterId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_CharaDead), (MessageParser) S_CharaDead.Parser, new string[2]
    {
      "NetworkedId",
      "RealDead"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (HitFlyAdsorbedData), (MessageParser) HitFlyAdsorbedData.Parser, new string[11]
    {
      "Velocity",
      "Duration",
      "StopLayer",
      "StuckLayer",
      "Force",
      "FollowTargetNid",
      "StickOnGround",
      "HitFlyDuration",
      "AdsorptionInterval",
      "AdsorbMoveDuration",
      "UseRealtimeTarget"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CS_HitFlyAdsorbedNotify), (MessageParser) CS_HitFlyAdsorbedNotify.Parser, new string[2]
    {
      "NetId",
      "Data"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_ExpRateNotify), (MessageParser) S_ExpRateNotify.Parser, new string[1]
    {
      "Rate"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_PickUpDrop), (MessageParser) S_PickUpDrop.Parser, new string[3]
    {
      "NetId",
      "ItemId",
      "ItemNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_EnemyGroupThreatBox), (MessageParser) S_EnemyGroupThreatBox.Parser, new string[1]
    {
      "Boxes"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (S_GameStart), (MessageParser) S_GameStart.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_LoadingProgress), (MessageParser) C_LoadingProgress.Parser, new string[1]
    {
      "Progress"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (C_SettleDataReq), (MessageParser) C_SettleDataReq.Parser, new string[1]
    {
      "StatData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]
    {
      new GeneratedClrTypeInfo(typeof (C_SettleDataReq.Types.StatActionData), (MessageParser) C_SettleDataReq.Types.StatActionData.Parser, new string[3]
      {
        "StatType",
        "Value",
        "ActionType"
      }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
    }),
    new GeneratedClrTypeInfo(typeof (S_UnitDead), (MessageParser) S_UnitDead.Parser, new string[2]
    {
      "NetId",
      "Killer"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (Mod), (MessageParser) Mod.Parser, new string[3]
    {
      "SeqID",
      "ItemID",
      "Rank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (FrameS), (MessageParser) FrameS.Parser, new string[6]
    {
      "SeqID",
      "ItemID",
      "Rank",
      "Mods",
      "SkinInfo",
      "SkillMap"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[2]),
    new GeneratedClrTypeInfo(typeof (WeaponS), (MessageParser) WeaponS.Parser, new string[5]
    {
      "SeqID",
      "ItemID",
      "Rank",
      "Mods",
      "SlotAttachment"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[2]),
    new GeneratedClrTypeInfo(typeof (PetS), (MessageParser) PetS.Parser, new string[9]
    {
      "SeqID",
      "PetID",
      "ItemID",
      "Name",
      "Light",
      "Gene",
      "Figure",
      "Scale",
      "Mods"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (MechaS), (MessageParser) MechaS.Parser, new string[5]
    {
      "SeqID",
      "Slot",
      "ItemID",
      "Rank",
      "Mods"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (PlayerPosition), (MessageParser) PlayerPosition.Parser, new string[3]
    {
      "X",
      "Y",
      "Z"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneRoomPlayerStatus), (MessageParser) SceneRoomPlayerStatus.Parser, new string[17]
    {
      "UID",
      "CharacterID",
      "Frame",
      "Weapon",
      "PlayerPos",
      "Nickname",
      "GuildName",
      "Icon",
      "IconFrame",
      "RRLevel",
      "MRLevel",
      "CharacterID2",
      "Frame2",
      "Weapon2",
      "Title",
      "Pet",
      "MechaArr"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneRoomStatusPush), (MessageParser) SceneRoomStatusPush.Parser, new string[2]
    {
      "SceneRoomID",
      "Players"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneRoomStatusReportRequest), (MessageParser) SceneRoomStatusReportRequest.Parser, new string[1]
    {
      "PlayerStatus"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreateSceneRoomRequest), (MessageParser) CreateSceneRoomRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreateSceneRoomResponse), (MessageParser) CreateSceneRoomResponse.Parser, new string[1]
    {
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteCreateSceneRoomRequest), (MessageParser) RemoteCreateSceneRoomRequest.Parser, new string[2]
    {
      "UID",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (JoinSceneRoomRequest), (MessageParser) JoinSceneRoomRequest.Parser, new string[1]
    {
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (JoinSceneRoomResponse), (MessageParser) JoinSceneRoomResponse.Parser, new string[1]
    {
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteJoinSceneRoomRequest), (MessageParser) RemoteJoinSceneRoomRequest.Parser, new string[2]
    {
      "UID",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LeaveSceneRoomRequest), (MessageParser) LeaveSceneRoomRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LeaveSceneRoomResponse), (MessageParser) LeaveSceneRoomResponse.Parser, new string[1]
    {
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LeaveSceneRoomPush), (MessageParser) LeaveSceneRoomPush.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RemoteLeaveSceneRoomRequest), (MessageParser) RemoteLeaveSceneRoomRequest.Parser, new string[2]
    {
      "UID",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneMoveRequest), (MessageParser) SceneMoveRequest.Parser, new string[4]
    {
      "SceneRoomID",
      "X",
      "Y",
      "Z"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneMoveResponse), (MessageParser) SceneMoveResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EnterSceneRoomRequest), (MessageParser) EnterSceneRoomRequest.Parser, new string[2]
    {
      "Type",
      "ID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EnterSceneRoomResponse), (MessageParser) EnterSceneRoomResponse.Parser, new string[2]
    {
      "Type",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneRoomPlayerStatusPush), (MessageParser) SceneRoomPlayerStatusPush.Parser, new string[3]
    {
      "Type",
      "UID",
      "PlayerStatus"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteJoinSceneRoomRequest), (MessageParser) InviteJoinSceneRoomRequest.Parser, new string[1]
    {
      "Target"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteJoinSceneRoomResponse), (MessageParser) InviteJoinSceneRoomResponse.Parser, new string[1]
    {
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteJoinSceneRoomPush), (MessageParser) InviteJoinSceneRoomPush.Parser, new string[3]
    {
      "UID",
      "Nickname",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteJoinBackSceneRoomRequest), (MessageParser) InviteJoinBackSceneRoomRequest.Parser, new string[3]
    {
      "Accept",
      "UID",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteJoinBackSceneRoomResponse), (MessageParser) InviteJoinBackSceneRoomResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (InviteJoinBackSceneRoomPush), (MessageParser) InviteJoinBackSceneRoomPush.Parser, new string[3]
    {
      "Accept",
      "Nickname",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoomInteractiveStatus), (MessageParser) RoomInteractiveStatus.Parser, new string[3]
    {
      "ExcelID",
      "Param",
      "Time"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneInteractiveChangeRequest), (MessageParser) SceneInteractiveChangeRequest.Parser, new string[2]
    {
      "Status",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneInteractiveStatusAllPush), (MessageParser) SceneInteractiveStatusAllPush.Parser, new string[1]
    {
      "InteractiveList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneInteractiveStatusChangePush), (MessageParser) SceneInteractiveStatusChangePush.Parser, new string[1]
    {
      "Status"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneCreateGameRoomPush), (MessageParser) SceneCreateGameRoomPush.Parser, new string[5]
    {
      "SceneRoomId",
      "Err",
      "LevelId",
      "PlayerDatas",
      "AlertLevelBuffIds"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]
    {
      new GeneratedClrTypeInfo(typeof (SceneCreateGameRoomPush.Types.PlayerData), (MessageParser) SceneCreateGameRoomPush.Types.PlayerData.Parser, new string[2]
      {
        "UID",
        "FrameSeqId"
      }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
    }),
    new GeneratedClrTypeInfo(typeof (SceneRoomInfo), (MessageParser) SceneRoomInfo.Parser, new string[3]
    {
      "SceneRoomID",
      "Num",
      "PlayerNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetSceneRoomListRequest), (MessageParser) GetSceneRoomListRequest.Parser, new string[2]
    {
      "Type",
      "Id"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetSceneRoomListResponse), (MessageParser) GetSceneRoomListResponse.Parser, new string[2]
    {
      "Type",
      "SceneRoomList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (JoinSceneRoomPosRequest), (MessageParser) JoinSceneRoomPosRequest.Parser, new string[1]
    {
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (JoinSceneRoomPosResponse), (MessageParser) JoinSceneRoomPosResponse.Parser, new string[1]
    {
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TownInteractiveInfo), (MessageParser) TownInteractiveInfo.Parser, new string[6]
    {
      "UID",
      "InteractiveUID",
      "InteractiveLevelID",
      "Pos",
      "Rot",
      "Type"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreateTownInteractiveRequest), (MessageParser) CreateTownInteractiveRequest.Parser, new string[4]
    {
      "SceneRoomID",
      "InteractiveLevelID",
      "Pos",
      "Rot"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreateTownInteractiveResponse), (MessageParser) CreateTownInteractiveResponse.Parser, new string[1]
    {
      "TownInteractiveInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ChangeTownInteractiveRequest), (MessageParser) ChangeTownInteractiveRequest.Parser, new string[3]
    {
      "InteractiveUID",
      "Type",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (DeleteTownInteractiveRequest), (MessageParser) DeleteTownInteractiveRequest.Parser, new string[2]
    {
      "InteractiveUID",
      "SceneRoomID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TownAllInteractivePush), (MessageParser) TownAllInteractivePush.Parser, new string[1]
    {
      "TownInteractiveList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (TownSingleInteractivePush), (MessageParser) TownSingleInteractivePush.Parser, new string[2]
    {
      "TownInteractiveInfo",
      "Type"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (WeaponPlacementS), (MessageParser) WeaponPlacementS.Parser, new string[4]
    {
      "ItemID",
      "StartX",
      "StartY",
      "Direction"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SceneRoomPlayerWeaponPlacementPush), (MessageParser) SceneRoomPlayerWeaponPlacementPush.Parser, new string[3]
    {
      "UID",
      "WeaponPlacement",
      "MRLevel"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (ScenePlayerActionRequest), (MessageParser) ScenePlayerActionRequest.Parser, new string[3]
    {
      "SceneRoomID",
      "Type",
      "ActionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ScenePlayerActionResponse), (MessageParser) ScenePlayerActionResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ScenePlayerActionPush), (MessageParser) ScenePlayerActionPush.Parser, new string[3]
    {
      "UID",
      "Type",
      "ActionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => GameMultiPlayerReflection.descriptor;
}
