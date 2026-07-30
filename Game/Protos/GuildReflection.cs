// Decompiled with JetBrains decompiler
// Type: Protos.GuildReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class GuildReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgtHdWlsZC5wcm90bxIGcHJvdG9zGgpHYW1lLnByb3RvGg9GdXJuaXR1cmUucHJvdG8ixgEKC0d1aWxkTWVtYmVyEgsKA1VJRBgBIAEoCRIQCghOaWNrbmFtZRgCIAEoCRINCgVMZXZlbBgDIAEoBRIKCgJSUhgEIAEoBRIOCgZPbkxpbmUYBSABKAMSKwoIUG9zaXRpb24YBiABKA4yGS5wcm90b3MuR3VpbGRQb3NpdGlvblR5cGUSDQoFTXV0ZWQYByABKAUSEAoISm9pblRpbWUYCCABKAMSDAoESWNvbhgJIAEoCRIRCglJY29uRnJhbWUYCiABKAkihAEKEEFwcGx5R3VpbGRNZW1iZXISCwoDVUlEGAEgASgJEhAKCE5pY2tuYW1lGAIgASgJEg0KBUxldmVsGAMgASgFEg4KBk9uTGluZRgEIAEoAxIRCglBcHBseVRpbWUYBSABKAMSDAoESWNvbhgGIAEoCRIRCglJY29uRnJhbWUYByABKAki7AEKCUd1aWxkSW5mbxIPCgdHdWlsZElEGAEgASgFEgwKBE5hbWUYAiABKAkSDAoESWNvbhgDIAEoCRIOCgZOb3RpY2UYBCABKAkSDwoHQ29udGVudBgFIAEoCRIQCghKb2luVHlwZRgGIAEoBRIOCgZQb2xpY3kYByABKAUSDQoFU2NhbGUYCCABKAUSKAoLTGVhZGVyRmlyc3QYCSABKAsyEy5wcm90b3MuR3VpbGRNZW1iZXISEQoJTWVtYmVyTnVtGAogASgFEg8KB1N1ZVRpbWUYCyABKAMSEgoKQ3JlYXRlVGltZRgMIAEoAyIsCglHdWlsZEl0ZW0SDgoGSXRlbUlkGAEgASgFEg8KB0l0ZW1OdW0YAiABKAMiXQoLR3VpbGRSZWNvcmQSEgoKUmVjb3JkVHlwZRgBIAEoBRIMCgRUaW1lGAIgASgDEgwKBE5hbWUYAyABKAkSDgoGUGFyYW0xGAQgASgFEg4KBlBhcmFtMhgFIAEoCSKpAQoPR3VpbGRSZXBhaXJJbmZvEgoKAklkGAEgASgFEjUKB0l0ZW1OdW0YAiADKAsyJC5wcm90b3MuR3VpbGRSZXBhaXJJbmZvLkl0ZW1OdW1FbnRyeRIUCgxSZXBhaXJlZFRpbWUYAyABKAMSDQoFTGV2ZWwYBCABKAUaLgoMSXRlbU51bUVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoAzoCOAEiFgoUTG9hZEd1aWxkSW5mb1JlcXVlc3QiYQoVTG9hZEd1aWxkSW5mb1Jlc3BvbnNlEh8KBEluZm8YASABKAsyES5wcm90b3MuR3VpbGRJbmZvEicKCnNlbGZNZW1iZXIYAiABKAsyEy5wcm90b3MuR3VpbGRNZW1iZXIiIwoTR2V0R3VpbGRMaXN0UmVxdWVzdBIMCgRQYWdlGAEgASgFImMKFEdldEd1aWxkTGlzdFJlc3BvbnNlEigKDUd1aWxkSW5mb0xpc3QYASADKAsyES5wcm90b3MuR3VpbGRJbmZvEhAKCEN1cnJQYWdlGAIgASgFEg8KB01heFBhZ2UYAyABKAUieAoWU2VhcmNoR3VpbGRJbmZvUmVxdWVzdBIMCgROYW1lGAEgASgJEg8KB0d1aWxkSUQYAiABKAUSEAoISm9pblR5cGUYAyABKAUSDgoGUG9saWN5GAQgASgFEg8KB1NjYWxlTHYYBSABKAUSDAoEUGFnZRgGIAEoBSJmChdTZWFyY2hHdWlsZEluZm9SZXNwb25zZRIoCg1HdWlsZEluZm9MaXN0GAEgAygLMhEucHJvdG9zLkd1aWxkSW5mbxIQCghDdXJyUGFnZRgCIAEoBRIPCgdNYXhQYWdlGAMgASgFIikKFkdldEd1aWxkTWVtYmVyc1JlcXVlc3QSDwoHR3VpbGRJRBgBIAEoBSJVChdHZXRHdWlsZE1lbWJlcnNSZXNwb25zZRIPCgdHdWlsZElEGAEgASgFEikKDEd1aWxkTWVtYmVycxgCIAMoCzITLnByb3Rvcy5HdWlsZE1lbWJlciIiChJDcmVhdGVHdWlsZFJlcXVlc3QSDAoETmFtZRgBIAEoCSKuAQoTQ3JlYXRlR3VpbGRSZXNwb25zZRIfCgRJbmZvGAEgASgLMhEucHJvdG9zLkd1aWxkSW5mbxIjCgZNZW1iZXIYAiABKAsyEy5wcm90b3MuR3VpbGRNZW1iZXISJgoKVXBkYXRlSW5mbxgDIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEikKCkd1aWRlUXVlc3QYBCADKAsyFS5wcm90b3MuU2hvd1F1ZXN0RGF0YSIgCh5HZXRBcHBseUd1aWxkTWVtYmVyTGlzdFJlcXVlc3QiWQofR2V0QXBwbHlHdWlsZE1lbWJlckxpc3RSZXNwb25zZRI2ChRBcHBseUd1aWxkTWVtYmVyTGlzdBgCIAMoCzIYLnByb3Rvcy5BcHBseUd1aWxkTWVtYmVyIigKFUFwcGx5Sm9pbkd1aWxkUmVxdWVzdBIPCgdHdWlsZElEGAEgASgFIokBChZBcHBseUpvaW5HdWlsZFJlc3BvbnNlEh8KBEluZm8YASABKAsyES5wcm90b3MuR3VpbGRJbmZvEiMKBm1lbWJlchgCIAEoCzITLnByb3Rvcy5HdWlsZE1lbWJlchIpCgpHdWlkZVF1ZXN0GAMgAygLMhUucHJvdG9zLlNob3dRdWVzdERhdGEiEgoQRXhpdEd1aWxkUmVxdWVzdCITChFFeGl0R3VpbGRSZXNwb25zZSIXChVHZXRHdWlsZFJlY29yZFJlcXVlc3QiRgoWR2V0R3VpbGRSZWNvcmRSZXNwb25zZRIsCg9HdWlsZFJlY29yZExpc3QYASADKAsyEy5wcm90b3MuR3VpbGRSZWNvcmQiggEKE09wZXJhdGVHdWlsZFJlcXVlc3QSKAoGT3BUeXBlGAEgASgOMhgucHJvdG9zLkd1aWxkT3BlcmF0ZVR5cGUSEQoJVGFyZ2V0VUlEGAIgASgJEg4KBlBhcmFtMRgDIAEoBRIOCgZQYXJhbTIYBCABKAkSDgoGUGFyYW0zGAUgASgFIrkBChRPcGVyYXRlR3VpbGRSZXNwb25zZRIoCgZPcFR5cGUYASABKA4yGC5wcm90b3MuR3VpbGRPcGVyYXRlVHlwZRIkCglHdWlsZEluZm8YAiABKAsyES5wcm90b3MuR3VpbGRJbmZvEikKDFRhcmdldE1lbWJlchgDIAEoCzITLnByb3Rvcy5HdWlsZE1lbWJlchImCgpVcGRhdGVJbmZvGAQgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iuAEKEE9wZXJhdGVHdWlsZFB1c2gSKAoGT3BUeXBlGAEgASgOMhgucHJvdG9zLkd1aWxkT3BlcmF0ZVR5cGUSJAoJR3VpbGRJbmZvGAIgASgLMhEucHJvdG9zLkd1aWxkSW5mbxIpCgxUYXJnZXRNZW1iZXIYAyABKAsyEy5wcm90b3MuR3VpbGRNZW1iZXISKQoKR3VpZGVRdWVzdBgEIAMoCzIVLnByb3Rvcy5TaG93UXVlc3REYXRhIhkKF0dldEd1aWxkSXRlbUxpc3RSZXF1ZXN0IkQKGEdldEd1aWxkSXRlbUxpc3RSZXNwb25zZRIoCg1HdWlsZEl0ZW1MaXN0GAEgAygLMhEucHJvdG9zLkd1aWxkSXRlbSI1ChJEb25hdGVHdWlsZFJlcXVlc3QSDgoGSXRlbUlkGAEgASgFEg8KB0l0ZW1OdW0YAiABKAMiZwoTRG9uYXRlR3VpbGRSZXNwb25zZRIoCg1HdWlsZEl0ZW1MaXN0GAEgAygLMhEucHJvdG9zLkd1aWxkSXRlbRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iMAobR2V0R3VpbGREb25hdGVSZWNvcmRSZXF1ZXN0EhEKCVRhcmdldFVJRBgBIAEoCSKuAQocR2V0R3VpbGREb25hdGVSZWNvcmRSZXNwb25zZRIRCglUYXJnZXRVSUQYASABKAkSSAoKRG9uYXRlSXRlbRgCIAMoCzI0LnByb3Rvcy5HZXRHdWlsZERvbmF0ZVJlY29yZFJlc3BvbnNlLkRvbmF0ZUl0ZW1FbnRyeRoxCg9Eb25hdGVJdGVtRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgDOgI4ASIbChlHZXRHdWlsZFJlcGFpckxpc3RSZXF1ZXN0IlgKGkdldEd1aWxkUmVwYWlyTGlzdFJlc3BvbnNlEg0KBVBvd2VyGAEgASgFEisKClJlcGFpckxpc3QYAiADKAsyFy5wcm90b3MuR3VpbGRSZXBhaXJJbmZvIrEBChJHdWlsZFJlcGFpclJlcXVlc3QSCgoCSWQYASABKAUSJQoEVHlwZRgCIAEoDjIXLnByb3Rvcy5HdWlsZFJlcGFpclR5cGUSOAoHSXRlbU51bRgDIAMoCzInLnByb3Rvcy5HdWlsZFJlcGFpclJlcXVlc3QuSXRlbU51bUVudHJ5Gi4KDEl0ZW1OdW1FbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAM6AjgBIt4BChNHdWlsZFJlcGFpclJlc3BvbnNlEiUKBFR5cGUYASABKA4yFy5wcm90b3MuR3VpbGRSZXBhaXJUeXBlEg0KBVBvd2VyGAIgASgFEisKClJlcGFpckluZm8YAyABKAsyFy5wcm90b3MuR3VpbGRSZXBhaXJJbmZvEigKDUd1aWxkSXRlbUxpc3QYBCADKAsyES5wcm90b3MuR3VpbGRJdGVtEiYKClVwZGF0ZUluZm8YBSABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxISCgpHdWlsZFNjYWxlGAYgASgFIo8BChNHdWlsZFJlcGFpckluZm9QdXNoEg0KBVBvd2VyGAEgASgFEisKClJlcGFpckluZm8YAiABKAsyFy5wcm90b3MuR3VpbGRSZXBhaXJJbmZvEigKDUd1aWxkSXRlbUxpc3QYAyADKAsyES5wcm90b3MuR3VpbGRJdGVtEhIKCkd1aWxkU2NhbGUYBCABKAUiGgoYR2V0R3VpbGRQb2ludEluZm9SZXF1ZXN0IrUBChlHZXRHdWlsZFBvaW50SW5mb1Jlc3BvbnNlEhIKCkd1aWxkUG9pbnQYASABKAUSEQoJU2VsZlBvaW50GAIgASgFEhgKEFJlZnJlc2hQb2ludFRpbWUYAyABKAMSGAoQUmVmcmVzaFF1ZXN0VGltZRgEIAEoAxITCgtSZXdhcmRlZEFychgFIAMoBRIoCghRdWVzdEFychgGIAMoCzIWLnByb3Rvcy5HdWlsZFF1ZXN0RGF0YSIuChpHZXRHdWlsZFBvaW50UmV3YXJkUmVxdWVzdBIQCghSZXdhcmRJZBgBIAEoBSJsChtHZXRHdWlsZFBvaW50UmV3YXJkUmVzcG9uc2USEAoIUmV3YXJkSWQYASABKAUSJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEhMKC1Jld2FyZGVkQXJyGAMgAygFIhoKGEdldEd1aWxkUG9pbnRSYW5rUmVxdWVzdCJbChlHZXRHdWlsZFBvaW50UmFua1Jlc3BvbnNlEiwKCFJhbmtMaXN0GAEgAygLMhoucHJvdG9zLkd1aWxkUG9pbnRSYW5rRGF0YRIQCghTZWxmUmFuaxgCIAEoBSIqChdHdWlsZFF1ZXN0UmV3YXJkUmVxdWVzdBIPCgdRdWVzdElkGAEgASgFIpQBChhHdWlsZFF1ZXN0UmV3YXJkUmVzcG9uc2USEQoJU2VsZlBvaW50GAEgASgFEhIKCkd1aWxkUG9pbnQYAiABKAUSKQoJUXVlc3REYXRhGAMgASgLMhYucHJvdG9zLkd1aWxkUXVlc3REYXRhEiYKClVwZGF0ZUluZm8YBCABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyJACg5HdWlsZFF1ZXN0RGF0YRIPCgdRdWVzdElkGAEgASgFEg0KBUNvdW50GAIgASgFEg4KBlN0YXR1cxgDIAEoBSKaAQoSR3VpbGRQb2ludFJhbmtEYXRhEgsKA1VJRBgBIAEoCRIMCgROYW1lGAIgASgJEg0KBVZhbHVlGAMgASgFEgwKBEljb24YBCABKAkSEQoJSWNvbkZyYW1lGAUgASgJEgwKBFJhbmsYBiABKAUSKwoIUG9zaXRpb24YByABKA4yGS5wcm90b3MuR3VpbGRQb3NpdGlvblR5cGUiJwoWR01BZGRHdWlsZFBvaW50UmVxdWVzdBINCgVQb2ludBgBIAEoBSIoChdHTUFkZEd1aWxkUG9pbnRSZXNwb25zZRINCgVQb2ludBgBIAEoBSJEChJHdWlsZFF1ZXN0RGF0YVB1c2gSLgoOVXBkYXRlUXVlc3RBcnIYASADKAsyFi5wcm90b3MuR3VpbGRRdWVzdERhdGEiEQoPR3VpbGRTdWVSZXF1ZXN0IiMKEEd1aWxkU3VlUmVzcG9uc2USDwoHU3VlVGltZRgBIAEoAyIdChtHZXRHdWlsZFJlc2VhcmNoSW5mb1JlcXVlc3QiwgEKHEdldEd1aWxkUmVzZWFyY2hJbmZvUmVzcG9uc2USKwoISW5mb0xpc3QYASADKAsyGS5wcm90b3MuR3VpbGRSZXNlYXJjaEluZm8SRAoIQnV5Q291bnQYAiADKAsyMi5wcm90b3MuR2V0R3VpbGRSZXNlYXJjaEluZm9SZXNwb25zZS5CdXlDb3VudEVudHJ5Gi8KDUJ1eUNvdW50RW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASKcAQoUR3VpbGRSZXNlYXJjaFJlcXVlc3QSCgoCSWQYASABKAUSDAoEVHlwZRgCIAEoBRI6CgdJdGVtTnVtGAMgAygLMikucHJvdG9zLkd1aWxkUmVzZWFyY2hSZXF1ZXN0Lkl0ZW1OdW1FbnRyeRouCgxJdGVtTnVtRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4ASKsAQoVR3VpbGRSZXNlYXJjaFJlc3BvbnNlEgoKAklkGAEgASgFEgwKBFR5cGUYAiABKAUSJwoESW5mbxgDIAEoCzIZLnByb3Rvcy5HdWlsZFJlc2VhcmNoSW5mbxIoCg1HdWlsZEl0ZW1MaXN0GAQgAygLMhEucHJvdG9zLkd1aWxkSXRlbRImCgpVcGRhdGVJbmZvGAUgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iJQoXR3VpbGRSZXNlYXJjaEJ1eVJlcXVlc3QSCgoCSWQYASABKAUiwQEKGEd1aWxkUmVzZWFyY2hCdXlSZXNwb25zZRIKCgJJZBgBIAEoBRJACghCdXlDb3VudBgCIAMoCzIuLnByb3Rvcy5HdWlsZFJlc2VhcmNoQnV5UmVzcG9uc2UuQnV5Q291bnRFbnRyeRImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8aLwoNQnV5Q291bnRFbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIpkBChFHdWlsZFJlc2VhcmNoSW5mbxIKCgJJZBgBIAEoBRIPCgdFbmRUaW1lGAIgASgDEjcKB0l0ZW1OdW0YAyADKAsyJi5wcm90b3MuR3VpbGRSZXNlYXJjaEluZm8uSXRlbU51bUVudHJ5Gi4KDEl0ZW1OdW1FbnRyeRILCgNrZXkYASABKAUSDQoFdmFsdWUYAiABKAU6AjgBIjIKIUdldEd1aWxkRnVybml0dXJlQnVpbGRJbmZvUmVxdWVzdBINCgVTZXFJRBgBIAEoAyJTCiJHZXRHdWlsZEZ1cm5pdHVyZUJ1aWxkSW5mb1Jlc3BvbnNlEi0KBGluZm8YASABKAsyHy5wcm90b3MuR3VpbGRGdXJuaXR1cmVCdWlsZEluZm8iqwEKGkd1aWxkRnVybml0dXJlQnVpbGRSZXF1ZXN0Eg0KBVNlcUlEGAEgASgDEgwKBFR5cGUYAiABKAUSQAoHSXRlbU51bRgDIAMoCzIvLnByb3Rvcy5HdWlsZEZ1cm5pdHVyZUJ1aWxkUmVxdWVzdC5JdGVtTnVtRW50cnkaLgoMSXRlbU51bUVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToCOAEiuwEKG0d1aWxkRnVybml0dXJlQnVpbGRSZXNwb25zZRINCgVTZXFJRBgBIAEoAxIMCgRUeXBlGAIgASgFEi0KBGluZm8YAyABKAsyHy5wcm90b3MuR3VpbGRGdXJuaXR1cmVCdWlsZEluZm8SKAoNR3VpbGRJdGVtTGlzdBgEIAMoCzIRLnByb3Rvcy5HdWlsZEl0ZW0SJgoKVXBkYXRlSW5mbxgFIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIq0BChdHdWlsZEZ1cm5pdHVyZUJ1aWxkSW5mbxIjCgRJdGVtGAEgASgLMhUucHJvdG9zLkZ1cm5pdHVyZUl0ZW0SPQoHSXRlbU51bRgCIAMoCzIsLnByb3Rvcy5HdWlsZEZ1cm5pdHVyZUJ1aWxkSW5mby5JdGVtTnVtRW50cnkaLgoMSXRlbU51bUVudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToCOAEiewocR3VpbGRGdXJuaXR1cmVJbmZvQ2hhbmdlUHVzaBIMCgRUeXBlGAEgASgFEiMKBEl0ZW0YAiABKAsyFS5wcm90b3MuRnVybml0dXJlSXRlbRIoCg1HdWlsZEl0ZW1MaXN0GAMgAygLMhEucHJvdG9zLkd1aWxkSXRlbSIWChRHTUd1aWxkUmVwYWlyUmVxdWVzdCJnChVHTUd1aWxkUmVwYWlyUmVzcG9uc2USDQoFUG93ZXIYASABKAUSKwoKUmVwYWlyTGlzdBgCIAMoCzIXLnByb3Rvcy5HdWlsZFJlcGFpckluZm8SEgoKR3VpbGRTY2FsZRgDIAEoBSpyChFHdWlsZFBvc2l0aW9uVHlwZRIOCgpJbnZhbGlkUG9zEAASDwoLTGVhZGVyRmlyc3QQARIQCgxMZWFkZXJTZWNvbmQQAhIPCgtMZWFkZXJUaHJlZRADEgoKBk5vcm1hbBAEEg0KCUZ1cm5pdHVyZRAFKt4BChBHdWlsZE9wZXJhdGVUeXBlEg0KCUludmFsaWRPcBAAEgwKCEpvaW5UeXBlEAESDQoJSm9pbkNoZWNrEAISEgoOQ2hhbmdlUG9zaXRpb24QAxILCgdTZXRJY29uEAQSDwoLRWRpdENvbnRlbnQQBRIOCgpFZGl0Tm90aWNlEAYSCAoES2ljaxAHEgkKBU11dGVkEAgSCwoHRGlzYmFuZBAJEg4KCkNyZWF0ZVJvb20QChIMCghFZGl0Um9vbRALEg0KCU9wZW5zdHVkeRAMEg0KCUVkaXRTY2FsZRANKkcKD0d1aWxkUmVwYWlyVHlwZRIQCgxSZXBhaXJDb21taXQQABIQCgxSZXBhaXJDYW5jZWwQARIQCgxSZXBhaXJGaW5pc2gQAmIGcHJvdG8z"), new FileDescriptor[2]
  {
    GameReflection.Descriptor,
    FurnitureReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[3]
  {
    typeof (GuildPositionType),
    typeof (GuildOperateType),
    typeof (GuildRepairType)
  }, (Extension[]) null, new GeneratedClrTypeInfo[68]
  {
    new GeneratedClrTypeInfo(typeof (GuildMember), (MessageParser) GuildMember.Parser, new string[10]
    {
      "UID",
      "Nickname",
      "Level",
      "RR",
      "OnLine",
      "Position",
      "Muted",
      "JoinTime",
      "Icon",
      "IconFrame"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ApplyGuildMember), (MessageParser) ApplyGuildMember.Parser, new string[7]
    {
      "UID",
      "Nickname",
      "Level",
      "OnLine",
      "ApplyTime",
      "Icon",
      "IconFrame"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildInfo), (MessageParser) GuildInfo.Parser, new string[12]
    {
      "GuildID",
      "Name",
      "Icon",
      "Notice",
      "Content",
      "JoinType",
      "Policy",
      "Scale",
      "LeaderFirst",
      "MemberNum",
      "SueTime",
      "CreateTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildItem), (MessageParser) GuildItem.Parser, new string[2]
    {
      "ItemId",
      "ItemNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildRecord), (MessageParser) GuildRecord.Parser, new string[5]
    {
      "RecordType",
      "Time",
      "Name",
      "Param1",
      "Param2"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildRepairInfo), (MessageParser) GuildRepairInfo.Parser, new string[4]
    {
      "Id",
      "ItemNum",
      "RepairedTime",
      "Level"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (LoadGuildInfoRequest), (MessageParser) LoadGuildInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LoadGuildInfoResponse), (MessageParser) LoadGuildInfoResponse.Parser, new string[2]
    {
      "Info",
      "SelfMember"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildListRequest), (MessageParser) GetGuildListRequest.Parser, new string[1]
    {
      "Page"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildListResponse), (MessageParser) GetGuildListResponse.Parser, new string[3]
    {
      "GuildInfoList",
      "CurrPage",
      "MaxPage"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchGuildInfoRequest), (MessageParser) SearchGuildInfoRequest.Parser, new string[6]
    {
      "Name",
      "GuildID",
      "JoinType",
      "Policy",
      "ScaleLv",
      "Page"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchGuildInfoResponse), (MessageParser) SearchGuildInfoResponse.Parser, new string[3]
    {
      "GuildInfoList",
      "CurrPage",
      "MaxPage"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildMembersRequest), (MessageParser) GetGuildMembersRequest.Parser, new string[1]
    {
      "GuildID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildMembersResponse), (MessageParser) GetGuildMembersResponse.Parser, new string[2]
    {
      "GuildID",
      "GuildMembers"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreateGuildRequest), (MessageParser) CreateGuildRequest.Parser, new string[1]
    {
      "Name"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreateGuildResponse), (MessageParser) CreateGuildResponse.Parser, new string[4]
    {
      "Info",
      "Member",
      "UpdateInfo",
      "GuideQuest"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetApplyGuildMemberListRequest), (MessageParser) GetApplyGuildMemberListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetApplyGuildMemberListResponse), (MessageParser) GetApplyGuildMemberListResponse.Parser, new string[1]
    {
      "ApplyGuildMemberList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ApplyJoinGuildRequest), (MessageParser) ApplyJoinGuildRequest.Parser, new string[1]
    {
      "GuildID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ApplyJoinGuildResponse), (MessageParser) ApplyJoinGuildResponse.Parser, new string[3]
    {
      "Info",
      "Member",
      "GuideQuest"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ExitGuildRequest), (MessageParser) ExitGuildRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ExitGuildResponse), (MessageParser) ExitGuildResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildRecordRequest), (MessageParser) GetGuildRecordRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildRecordResponse), (MessageParser) GetGuildRecordResponse.Parser, new string[1]
    {
      "GuildRecordList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (OperateGuildRequest), (MessageParser) OperateGuildRequest.Parser, new string[5]
    {
      "OpType",
      "TargetUID",
      "Param1",
      "Param2",
      "Param3"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (OperateGuildResponse), (MessageParser) OperateGuildResponse.Parser, new string[4]
    {
      "OpType",
      "GuildInfo",
      "TargetMember",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (OperateGuildPush), (MessageParser) OperateGuildPush.Parser, new string[4]
    {
      "OpType",
      "GuildInfo",
      "TargetMember",
      "GuideQuest"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildItemListRequest), (MessageParser) GetGuildItemListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildItemListResponse), (MessageParser) GetGuildItemListResponse.Parser, new string[1]
    {
      "GuildItemList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (DonateGuildRequest), (MessageParser) DonateGuildRequest.Parser, new string[2]
    {
      "ItemId",
      "ItemNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (DonateGuildResponse), (MessageParser) DonateGuildResponse.Parser, new string[2]
    {
      "GuildItemList",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildDonateRecordRequest), (MessageParser) GetGuildDonateRecordRequest.Parser, new string[1]
    {
      "TargetUID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildDonateRecordResponse), (MessageParser) GetGuildDonateRecordResponse.Parser, new string[2]
    {
      "TargetUID",
      "DonateItem"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GetGuildRepairListRequest), (MessageParser) GetGuildRepairListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildRepairListResponse), (MessageParser) GetGuildRepairListResponse.Parser, new string[2]
    {
      "Power",
      "RepairList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildRepairRequest), (MessageParser) GuildRepairRequest.Parser, new string[3]
    {
      "Id",
      "Type",
      "ItemNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GuildRepairResponse), (MessageParser) GuildRepairResponse.Parser, new string[6]
    {
      "Type",
      "Power",
      "RepairInfo",
      "GuildItemList",
      "UpdateInfo",
      "GuildScale"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildRepairInfoPush), (MessageParser) GuildRepairInfoPush.Parser, new string[4]
    {
      "Power",
      "RepairInfo",
      "GuildItemList",
      "GuildScale"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildPointInfoRequest), (MessageParser) GetGuildPointInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildPointInfoResponse), (MessageParser) GetGuildPointInfoResponse.Parser, new string[6]
    {
      "GuildPoint",
      "SelfPoint",
      "RefreshPointTime",
      "RefreshQuestTime",
      "RewardedArr",
      "QuestArr"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildPointRewardRequest), (MessageParser) GetGuildPointRewardRequest.Parser, new string[1]
    {
      "RewardId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildPointRewardResponse), (MessageParser) GetGuildPointRewardResponse.Parser, new string[3]
    {
      "RewardId",
      "UpdateInfo",
      "RewardedArr"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildPointRankRequest), (MessageParser) GetGuildPointRankRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildPointRankResponse), (MessageParser) GetGuildPointRankResponse.Parser, new string[2]
    {
      "RankList",
      "SelfRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildQuestRewardRequest), (MessageParser) GuildQuestRewardRequest.Parser, new string[1]
    {
      "QuestId"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildQuestRewardResponse), (MessageParser) GuildQuestRewardResponse.Parser, new string[4]
    {
      "SelfPoint",
      "GuildPoint",
      "QuestData",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildQuestData), (MessageParser) GuildQuestData.Parser, new string[3]
    {
      "QuestId",
      "Count",
      "Status"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildPointRankData), (MessageParser) GuildPointRankData.Parser, new string[7]
    {
      "UID",
      "Name",
      "Value",
      "Icon",
      "IconFrame",
      "Rank",
      "Position"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GMAddGuildPointRequest), (MessageParser) GMAddGuildPointRequest.Parser, new string[1]
    {
      "Point"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GMAddGuildPointResponse), (MessageParser) GMAddGuildPointResponse.Parser, new string[1]
    {
      "Point"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildQuestDataPush), (MessageParser) GuildQuestDataPush.Parser, new string[1]
    {
      "UpdateQuestArr"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildSueRequest), (MessageParser) GuildSueRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildSueResponse), (MessageParser) GuildSueResponse.Parser, new string[1]
    {
      "SueTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildResearchInfoRequest), (MessageParser) GetGuildResearchInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildResearchInfoResponse), (MessageParser) GetGuildResearchInfoResponse.Parser, new string[2]
    {
      "InfoList",
      "BuyCount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GuildResearchRequest), (MessageParser) GuildResearchRequest.Parser, new string[3]
    {
      "Id",
      "Type",
      "ItemNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GuildResearchResponse), (MessageParser) GuildResearchResponse.Parser, new string[5]
    {
      "Id",
      "Type",
      "Info",
      "GuildItemList",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildResearchBuyRequest), (MessageParser) GuildResearchBuyRequest.Parser, new string[1]
    {
      "Id"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildResearchBuyResponse), (MessageParser) GuildResearchBuyResponse.Parser, new string[3]
    {
      "Id",
      "BuyCount",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GuildResearchInfo), (MessageParser) GuildResearchInfo.Parser, new string[3]
    {
      "Id",
      "EndTime",
      "ItemNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GetGuildFurnitureBuildInfoRequest), (MessageParser) GetGuildFurnitureBuildInfoRequest.Parser, new string[1]
    {
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetGuildFurnitureBuildInfoResponse), (MessageParser) GetGuildFurnitureBuildInfoResponse.Parser, new string[1]
    {
      "Info"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildFurnitureBuildRequest), (MessageParser) GuildFurnitureBuildRequest.Parser, new string[3]
    {
      "SeqID",
      "Type",
      "ItemNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GuildFurnitureBuildResponse), (MessageParser) GuildFurnitureBuildResponse.Parser, new string[5]
    {
      "SeqID",
      "Type",
      "Info",
      "GuildItemList",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GuildFurnitureBuildInfo), (MessageParser) GuildFurnitureBuildInfo.Parser, new string[2]
    {
      "Item",
      "ItemNum"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (GuildFurnitureInfoChangePush), (MessageParser) GuildFurnitureInfoChangePush.Parser, new string[3]
    {
      "Type",
      "Item",
      "GuildItemList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GMGuildRepairRequest), (MessageParser) GMGuildRepairRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GMGuildRepairResponse), (MessageParser) GMGuildRepairResponse.Parser, new string[3]
    {
      "Power",
      "RepairList",
      "GuildScale"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => GuildReflection.descriptor;
}
