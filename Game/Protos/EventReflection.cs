// Decompiled with JetBrains decompiler
// Type: Protos.EventReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class EventReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgtFdmVudC5wcm90bxIGcHJvdG9zGgpHYW1lLnByb3RvIhIKEEV2ZW50TGlzdFJlcXVlc3QiXAoJRXZlbnRJdGVtEg8KB0V2ZW50SUQYASABKAUSFgoOU3RhcnRUaW1lc3RhbXAYAiABKAMSFAoMRW5kVGltZXN0YW1wGAMgASgDEhAKCFN0YWdlSURzGAQgAygFIjkKEUV2ZW50TGlzdFJlc3BvbnNlEiQKCUV2ZW50TGlzdBgBIAMoCzIRLnByb3Rvcy5FdmVudEl0ZW0iGwoZU2V2ZW5EYXlzQ2hlY2tJbmZvUmVxdWVzdCJHChpTZXZlbkRheXNDaGVja0luZm9SZXNwb25zZRITCgtDaGVja2VkRGF5cxgBIAEoBRIUCgxSZXdhcmRlZERheXMYAiADKAUiMAobU2V2ZW5EYXlzQ2hlY2tSZXdhcmRSZXF1ZXN0EhEKCVJld2FyZERheRgBIAEoBSJZChxTZXZlbkRheXNDaGVja1Jld2FyZFJlc3BvbnNlEhEKCVJld2FyZERheRgBIAEoBRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iHwodUm9hZFNSYW5rSW5jZW50aXZlSW5mb1JlcXVlc3QiVQoeUm9hZFNSYW5rSW5jZW50aXZlSW5mb1Jlc3BvbnNlEhkKEVJld2FyZGVkUmFua0luZGV4GAEgASgFEhgKEE1heFJhbmtBdmFpbGFibGUYAiABKAUiIQofUm9hZFNSYW5rSW5jZW50aXZlUmV3YXJkUmVxdWVzdCJlCiBSb2FkU1JhbmtJbmNlbnRpdmVSZXdhcmRSZXNwb25zZRIZChFSZXdhcmRlZFJhbmtJbmRleBgBIAEoBRImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iHgocUmVzZXJ2YXRpb25SZXdhcmRJbmZvUmVxdWVzdCIxCh1SZXNlcnZhdGlvblJld2FyZEluZm9SZXNwb25zZRIQCghSZXdhcmRlZBgBIAEoCCIaChhSZXNlcnZhdGlvblJld2FyZFJlcXVlc3QiQwoZUmVzZXJ2YXRpb25SZXdhcmRSZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iUAoPU29jaWFsTWVkaWFJdGVtEhUKDVNvY2lhbE1lZGlhSUQYASABKAUSJgoFU3RhdGUYAiABKA4yFy5wcm90b3MuUmV3YXJkU3RhdGVUeXBlIh4KHFNvY2lhbE1lZGlhU2hhcmVkSW5mb1JlcXVlc3QiVAodU29jaWFsTWVkaWFTaGFyZWRJbmZvUmVzcG9uc2USMwoSU2hhcmVkU29jaWFsTWVkaWFzGAEgAygLMhcucHJvdG9zLlNvY2lhbE1lZGlhSXRlbSIwChdTb2NpYWxNZWRpYVNoYXJlUmVxdWVzdBIVCg1Tb2NpYWxNZWRpYUlEGAEgASgFIk4KGFNvY2lhbE1lZGlhU2hhcmVSZXNwb25zZRIyChFTaGFyZWRTb2NpYWxNZWRpYRgBIAEoCzIXLnByb3Rvcy5Tb2NpYWxNZWRpYUl0ZW0iMQoYU29jaWFsTWVkaWFSZXdhcmRSZXF1ZXN0EhUKDVNvY2lhbE1lZGlhSUQYASABKAUidwoZU29jaWFsTWVkaWFSZXdhcmRSZXNwb25zZRIyChFTaGFyZWRTb2NpYWxNZWRpYRgBIAEoCzIXLnByb3Rvcy5Tb2NpYWxNZWRpYUl0ZW0SJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIhUKE05vb2JCb29rSW5mb1JlcXVlc3QiSgoMTm9vYkJvb2tJdGVtEhIKCk5vb2JCb29rSUQYASABKAUSJgoFU3RhdGUYAiABKA4yFy5wcm90b3MuUmV3YXJkU3RhdGVUeXBlIm0KFE5vb2JCb29rSW5mb1Jlc3BvbnNlEhYKDk1haW5Ob29iQm9va0lEGAEgASgFEhAKCFJld2FyZGVkGAIgASgIEisKDU5vb2JCb29rSXRlbXMYAyADKAsyFC5wcm90b3MuTm9vYkJvb2tJdGVtIkYKGE5vb2JCb29rSXRlbVB1c2hSZXNwb25zZRIqCgxOb29iQm9va0l0ZW0YASABKAsyFC5wcm90b3MuTm9vYkJvb2tJdGVtIjAKGk5vb2JCb29rSXRlbXNSZXdhcmRSZXF1ZXN0EhIKCk5vb2JCb29rSUQYASABKAUicgobTm9vYkJvb2tJdGVtc1Jld2FyZFJlc3BvbnNlEisKDU5vb2JCb29rSXRlbXMYASADKAsyFC5wcm90b3MuTm9vYkJvb2tJdGVtEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyIbChlNYWluTm9vYkJvb2tSZXdhcmRSZXF1ZXN0IqMBChpNYWluTm9vYkJvb2tSZXdhcmRSZXNwb25zZRIaChJOZXh0TWFpbk5vb2JCb29rSUQYASABKAUSEAoIUmV3YXJkZWQYAiABKAgSLwoRTmV4dE5vb2JCb29rSXRlbXMYAyADKAsyFC5wcm90b3MuTm9vYkJvb2tJdGVtEiYKClVwZGF0ZUluZm8YBCABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyLsAQoTUml2ZW5TaG9wQ2hhbmdlSW5mbxIRCglJc09wZW5pbmcYASABKAgSFQoNQ3VycmVudFNlYXNvbhgCIAEoBRIvChFUaGlzU2Vhc29uUHJvZHVjdBgDIAMoCzIULnByb3Rvcy5Qcm9kdWN0c0luZm8SLwoRTmV4dFNlYXNvblByb2R1Y3QYBCADKAsyFC5wcm90b3MuUHJvZHVjdHNJbmZvEhYKDlN0YXJ0VGltZXN0YW1wGAUgASgDEhQKDEVuZFRpbWVzdGFtcBgGIAEoAxIbChNJc05ld1JlZnJlc2hDaGVja2VkGAcgASgIIhYKFFJpdmVuU2hvcEluZm9SZXF1ZXN0InUKFVJpdmVuU2hvcEluZm9SZXNwb25zZRIRCglJc09wZW5pbmcYASABKAgSFgoOU3RhcnRUaW1lc3RhbXAYAiABKAMSFAoMRW5kVGltZXN0YW1wGAMgASgDEhsKE0lzTmV3UmVmcmVzaENoZWNrZWQYBCABKAgiHgocUml2ZW5TaG9wUmVmcmVzaENoZWNrUmVxdWVzdCIfCh1SaXZlblNob3BSZWZyZXNoQ2hlY2tSZXNwb25zZSI9ChBTbmFrZU5ld1llYXJJbmZvEhYKDkN1cnJlbnRRdWVzdElEGAEgASgFEhEKCU9wZW5MZXZlbBgDIAEoBSImCgxBaXJFdmVudEluZm8SFgoOQ3VycmVudFF1ZXN0SUQYASABKAUiTQoPU2luZ2xlU3RhZ2VJbmZvEg8KB1N0YWdlSUQYASABKAUSFgoOQ3VycmVudFF1ZXN0SUQYAiABKAUSEQoJSXNPcGVuaW5nGAMgASgIIjkKDlN0YWdlRXZlbnRJbmZvEicKBlN0YWdlcxgBIAMoCzIXLnByb3Rvcy5TaW5nbGVTdGFnZUluZm8iRgoPRXZlbnRDaGFuZ2VQdXNoEhEKCUlzT3BlbmluZxgBIAEoCBIPCgdFdmVudElEGAIgASgFEg8KB1N0YWdlSUQYAyABKAUiZQoWRXZlbnRDaGFuZ2VJbmZvUmVxdWVzdBIRCglJc09wZW5pbmcYASABKAgSDwoHRXZlbnRJRBgCIAEoBRIPCgdTdGFnZUlEGAMgASgFEhYKDklzU3RhZ2VPcGVuaW5nGAQgASgIIu0EChdFdmVudENoYW5nZUluZm9SZXNwb25zZRIRCglJc09wZW5pbmcYASABKAgSDwoHRXZlbnRJRBgCIAEoBRIoCglRdWVzdERhdGEYAyADKAsyFS5wcm90b3MuU2hvd1F1ZXN0RGF0YRIjCglOb2RlSW5mb3MYBCADKAsyEC5wcm90b3MuTm9kZUluZm8SJAoJRXZlbnRMaXN0GAUgAygLMhEucHJvdG9zLkV2ZW50SXRlbRI2ChRJbnRlcmFjdGlvblN0YXRlTGlzdBgGIAMoCzIYLnByb3Rvcy5JbnRlcmFjdGlvblN0YXRlEiIKCFN0YXREYXRhGAcgAygLMhAucHJvdG9zLlN0YXREYXRhEisKCVNuYWtlSW5mbxgIIAEoCzIYLnByb3Rvcy5TbmFrZU5ld1llYXJJbmZvEioKDEFpckV2ZW50SW5mbxgJIAEoCzIULnByb3Rvcy5BaXJFdmVudEluZm8SMwoOU3RhZ2VFdmVudEluZm8YCiABKAsyGy5wcm90b3MuTXVsdGlTdGFnZUV2ZW50SW5mbxI4ChNSaXZlblNob3BDaGFuZ2VJbmZvGAsgASgLMhsucHJvdG9zLlJpdmVuU2hvcENoYW5nZUluZm8SLwoOTWlsZXN0b25lSW5mb3MYDCADKAsyFy5wcm90b3MuTWlsZUluZm9CeUV2ZW50EioKC0JvdW50eUluZm9zGA0gAygLMhUucHJvdG9zLkJvdW50eUluRXZlbnQSOAoPU3lzdGVtQm9vc3RJbmZvGA4gASgLMh8ucHJvdG9zLlN5c3RlbUJvb3N0SW5mb1Jlc3BvbnNlIhkKF0FpclR5cGVFdmVudEluZm9SZXF1ZXN0Il8KEEFpclR5cGVFdmVudEluZm8SDwoHRXZlbnRJRBgBIAEoBRIWCg5DdXJyZW50UXVlc3RJRBgCIAEoBRIiCghPcGVuTm9kZRgDIAMoCzIQLnByb3Rvcy5Ob2RlSW5mbyJJChhBaXJUeXBlRXZlbnRJbmZvUmVzcG9uc2USLQoLQWlyVHBlSW5mb3MYASADKAsyGC5wcm90b3MuQWlyVHlwZUV2ZW50SW5mbyJoChRBaXJUeXBlRXZlbnRJbmZvUHVzaBImCgRJbmZvGAEgASgLMhgucHJvdG9zLkFpclR5cGVFdmVudEluZm8SKAoJUXVlc3REYXRhGAIgAygLMhUucHJvdG9zLlNob3dRdWVzdERhdGEiRwoNU2luZ0V2ZW50SW5mbxIPCgdFdmVudElEGAEgASgFEhIKCkNoZWNrZWREYXkYAiABKAUSEQoJUmV3YXJkRGF5GAMgAygFIhsKGUV2ZW50U2luZ0NoZWNrSW5mb1JlcXVlc3QiRwoaRXZlbnRTaW5nQ2hlY2tJbmZvUmVzcG9uc2USKQoKU2luZ0V2ZW50cxgBIAMoCzIVLnByb3Rvcy5TaW5nRXZlbnRJbmZvIkEKG0V2ZW50U2luZ0NoZWNrUmV3YXJkUmVxdWVzdBIPCgdFdmVudElEGAEgASgFEhEKCVJld2FyZERheRgCIAEoBSJqChxFdmVudFNpbmdDaGVja1Jld2FyZFJlc3BvbnNlEg8KB0V2ZW50SUQYASABKAUSEQoJUmV3YXJkRGF5GAIgASgFEiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyIXChVTdGFnZUV2ZW50SW5mb1JlcXVlc3Qi1AEKFFNpbmdsZVN0YWdlRXZlbnRJbmZvEg8KB1N0YWdlSUQYASABKAUSFgoOQ3VycmVudFF1ZXN0SUQYAiABKAUSIgoIT3Blbk5vZGUYAyADKAsyEC5wcm90b3MuTm9kZUluZm8SEQoJSXNPcGVuaW5nGAQgASgIEhEKCUJlZ2luVGltZRgFIAEoAxISCgpJc0NvbXBsZXRlGAYgASgIEg8KB0VuZFRpbWUYByABKAMSEAoISXNBY3RpdmUYCCABKAgSEgoKSXNTdGFnZVJ1bhgJIAEoCCLrAQoTTXVsdGlTdGFnZUV2ZW50SW5mbxIPCgdFdmVudElEGAEgASgFEiwKBlN0YWdlcxgCIAMoCzIcLnByb3Rvcy5TaW5nbGVTdGFnZUV2ZW50SW5mbxISCgpNaXNzaW9uSURzGAMgAygFEjkKB1RhZ0luZm8YBCADKAsyKC5wcm90b3MuTXVsdGlTdGFnZUV2ZW50SW5mby5UYWdJbmZvRW50cnkSFgoOQ29tcGxldGVRdWVzdHMYBSADKAUaLgoMVGFnSW5mb0VudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoBToCOAEiRAoWU3RhZ2VFdmVudEluZm9SZXNwb25zZRIqCgVJbmZvcxgBIAMoCzIbLnByb3Rvcy5NdWx0aVN0YWdlRXZlbnRJbmZvIi8KGVN0YWdlTWlzc2lvblJld2FyZFJlcXVlc3QSEgoKTWlzc2lvbklEcxgBIAMoBSJ5ChpTdGFnZU1pc3Npb25SZXdhcmRSZXNwb25zZRISCgpNaXNzaW9uSURzGAEgAygFEh8KBUl0ZW1zGAIgASgLMhAucHJvdG9zLkl0ZW1MaXN0EiYKClVwZGF0ZUluZm8YAyABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyKwAQoSU3RhZ2VFdmVudEluZm9QdXNoEg8KB0V2ZW50SUQYASABKAUSDwoHU3RhZ2VJRBgCIAEoBRIWCg5DdXJyZW50UXVlc3RJRBgDIAEoBRIiCghPcGVuTm9kZRgEIAMoCzIQLnByb3Rvcy5Ob2RlSW5mbxIoCglRdWVzdERhdGEYBSADKAsyFS5wcm90b3MuU2hvd1F1ZXN0RGF0YRISCgpJc0NvbXBsZXRlGAYgASgIIqsBChFTdGFnZUV2ZW50VGFnUHVzaBIPCgdFdmVudElEGAEgASgFEjsKCVRhZ1VwZGF0ZRgCIAMoCzIoLnByb3Rvcy5TdGFnZUV2ZW50VGFnUHVzaC5UYWdVcGRhdGVFbnRyeRIWCg5Db21wbGV0ZVF1ZXN0cxgDIAMoBRowCg5UYWdVcGRhdGVFbnRyeRILCgNrZXkYASABKAkSDQoFdmFsdWUYAiABKAU6AjgBIhsKGUV2ZW50TWlsZXN0b25lSW5mb1JlcXVlc3QiiQEKD01pbGVJbmZvQnlFdmVudBIPCgdFdmVudElEGAEgASgFEjMKDk1pbGVzdG9uZUluZm9zGAIgAygLMhsucHJvdG9zLlNpbmdsZU1pbGVzdG9uZUluZm8SGAoQTXlDaG9vc2VNaWxlVHlwZRgDIAEoBRIWCg5QaWNrSm9pblJld2FyZBgEIAEoCCJEChpFdmVudE1pbGVzdG9uZUluZm9SZXNwb25zZRImCgVJbmZvcxgBIAMoCzIXLnByb3Rvcy5NaWxlSW5mb0J5RXZlbnQiRAoWRXZlbnRNaWxlc3RvbmVJbmZvUHVzaBIqCgVJbmZvcxgBIAMoCzIbLnByb3Rvcy5TaW5nbGVNaWxlc3RvbmVJbmZvIi4KGkV2ZW50Q2hvb3NlTWlsZVR5cGVSZXF1ZXN0EhAKCE1pbGVUeXBlGAEgASgFIoABChtFdmVudENob29zZU1pbGVUeXBlUmVzcG9uc2USKQoITWlsZUluZm8YASABKAsyFy5wcm90b3MuTWlsZUluZm9CeUV2ZW50EjYKFEludGVyYWN0aW9uU3RhdGVMaXN0GAIgAygLMhgucHJvdG9zLkludGVyYWN0aW9uU3RhdGUiMAodR2V0TWlsZXN0b25lSm9pblJld2FyZFJlcXVlc3QSDwoHRXZlbnRJRBgBIAEoBSJ6Ch5HZXRNaWxlc3RvbmVKb2luUmV3YXJkUmVzcG9uc2USDwoHRXZlbnRJRBgBIAEoBRIfCgVJdGVtcxgCIAEoCzIQLnByb3Rvcy5JdGVtTGlzdBImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iGAoWRXZlbnRCb3VudHlJbmZvUmVxdWVzdCJECgpCb3VudHlJbmZvEhAKCEJvdW50eUlEGAEgASgFEhAKCFByb2dyZXNzGAIgASgFEhIKClBpY2tSZXdhcmQYAyABKAgi+QEKDUJvdW50eUluRXZlbnQSDwoHRXZlbnRJRBgBIAEoBRIZChFEYWlseVdhaXRCb3VudGllcxgCIAMoBRIaChJXZWVrbHlXYWl0Qm91bnRpZXMYBCADKAUSMAoURGFpbHlSdW5uaW5nQm91bnRpZXMYAyADKAsyEi5wcm90b3MuQm91bnR5SW5mbxIxChVXZWVrbHlSdW5uaW5nQm91bnRpZXMYBSADKAsyEi5wcm90b3MuQm91bnR5SW5mbxIqCg5QaWNrZWRCb3VudGllcxgGIAMoCzISLnByb3Rvcy5Cb3VudHlJbmZvEg8KB1N0YWdlSUQYByABKAUiPwoXRXZlbnRCb3VudHlJbmZvUmVzcG9uc2USJAoFSW5mb3MYASADKAsyFS5wcm90b3MuQm91bnR5SW5FdmVudCI9ChhFdmVudEFjY2VwdEJvdW50eVJlcXVlc3QSDwoHRXZlbnRJRBgBIAEoBRIQCghCb3VudHlJRBgCIAEoBSJuChlFdmVudEFjY2VwdEJvdW50eVJlc3BvbnNlEikKCkJvdW50eUluZm8YASABKAsyFS5wcm90b3MuQm91bnR5SW5FdmVudBImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iLwocRXZlbnRQaWNrUmFuZG9tQm91bnR5UmVxdWVzdBIPCgdFdmVudElEGAEgASgFInIKHUV2ZW50UGlja1JhbmRvbUJvdW50eVJlc3BvbnNlEikKCkJvdW50eUluZm8YASABKAsyFS5wcm90b3MuQm91bnR5SW5FdmVudBImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iSAoSRXZlbnRCb3VudHlUYWdQdXNoEg8KB0V2ZW50SUQYASABKAUSIQoFSW5mb3MYAiADKAsyEi5wcm90b3MuQm91bnR5SW5mbyI9ChhFdmVudEJvdW50eVJld2FyZFJlcXVlc3QSDwoHRXZlbnRJRBgBIAEoBRIQCghCb3VudHlJRBgCIAMoBSKPAQoZRXZlbnRCb3VudHlSZXdhcmRSZXNwb25zZRIpCgpCb3VudHlJbmZvGAEgASgLMhUucHJvdG9zLkJvdW50eUluRXZlbnQSHwoFSXRlbXMYAiABKAsyEC5wcm90b3MuSXRlbUxpc3QSJgoKVXBkYXRlSW5mbxgDIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIj0KGEV2ZW50Q2FuY2VsQm91bnR5UmVxdWVzdBIPCgdFdmVudElEGAEgASgFEhAKCEJvdW50eUlEGAIgASgFIlgKGUV2ZW50Q2FuY2VsQm91bnR5UmVzcG9uc2USKQoKQm91bnR5SW5mbxgBIAEoCzIVLnByb3Rvcy5Cb3VudHlJbkV2ZW50EhAKCEJvdW50eUlEGAIgASgFIlAKGUdldE1pbGVzdG9uZVJld2FyZFJlcXVlc3QSDwoHRXZlbnRJRBgBIAEoBRIQCghQb3NpdGlvbhgCIAEoBRIQCghNaWxlVHlwZRgDIAEoBSKeAQoaR2V0TWlsZXN0b25lUmV3YXJkUmVzcG9uc2USDwoHRXZlbnRJRBgBIAEoBRIUCgxQaWNrZWRSZXdhcmQYAiADKAUSHwoFSXRlbXMYAyABKAsyEC5wcm90b3MuSXRlbUxpc3QSJgoKVXBkYXRlSW5mbxgEIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEhAKCE1pbGVUeXBlGAUgASgFIpgBChVTeXN0ZW1Cb29zdENoYW5nZUluZm8SEQoJSXNPcGVuaW5nGAEgASgIEhYKDlN0YXJ0VGltZXN0YW1wGAIgASgDEhQKDEVuZFRpbWVzdGFtcBgDIAEoAxIhCgZCb29zdHMYBCADKAsyES5wcm90b3MuQm9vc3RUeXBlEhsKE0lzTmV3UmVmcmVzaENoZWNrZWQYBSABKAgiGAoWU3lzdGVtQm9vc3RJbmZvUmVxdWVzdCKrAQoXU3lzdGVtQm9vc3RJbmZvUmVzcG9uc2USDwoHRXZlbnRJRBgBIAEoBRIRCglJc09wZW5pbmcYAiABKAgSFgoOU3RhcnRUaW1lc3RhbXAYAyABKAMSFAoMRW5kVGltZXN0YW1wGAQgASgDEiEKBkJvb3N0cxgFIAMoCzIRLnByb3Rvcy5Cb29zdFR5cGUSGwoTSXNOZXdSZWZyZXNoQ2hlY2tlZBgGIAEoCCIzCiBFdmVudFJlZFBvaW50UmVmcmVzaENoZWNrUmVxdWVzdBIPCgdFdmVudElEGAEgASgFIjQKIUV2ZW50UmVkUG9pbnRSZWZyZXNoQ2hlY2tSZXNwb25zZRIPCgdFdmVudElEGAEgASgFIjoKFUNoZWF0QWRkQm91bnR5UmVxdWVzdBIPCgdFdmVudElEGAEgASgFEhAKCEJvdW50eUlEGAIgASgFIkMKFkNoZWF0QWRkQm91bnR5UmVzcG9uc2USKQoKQm91bnR5SW5mbxgBIAEoCzIVLnByb3Rvcy5Cb3VudHlJbkV2ZW50IjcKIFNlbmRQaG9uZVZlcmlmaWNhdGlvbkNvZGVSZXF1ZXN0EhMKC1Bob25lTnVtYmVyGAEgASgJIiMKIVNlbmRQaG9uZVZlcmlmaWNhdGlvbkNvZGVSZXNwb25zZSIfCh1HZXRQaG9uZU51bWJlckJpbmRJbmZvUmVxdWVzdCKKAQoeR2V0UGhvbmVOdW1iZXJCaW5kSW5mb1Jlc3BvbnNlEhMKC1Bob25lTnVtYmVyGAEgASgJEhoKEkdldEZpcnN0UmV3YXJkVGltZRgCIAEoAxIcChRHZXRNb250aGx5UmV3YXJkVGltZRgDIAEoAxIZChFNb250aGx5VmVyaWZ5VGltZRgEIAEoAyI7ChZCaW5kUGhvbmVOdW1iZXJSZXF1ZXN0EhMKC1Bob25lTnVtYmVyGAEgASgJEgwKBENvZGUYAiABKAkiSQoXQmluZFBob25lTnVtYmVyUmVzcG9uc2USEwoLUGhvbmVOdW1iZXIYASABKAkSGQoRTW9udGhseVZlcmlmeVRpbWUYAiABKAMiPQoYVW5CaW5kUGhvbmVOdW1iZXJSZXF1ZXN0EhMKC1Bob25lTnVtYmVyGAEgASgJEgwKBENvZGUYAiABKAkiMAoZVW5CaW5kUGhvbmVOdW1iZXJSZXNwb25zZRITCgtQaG9uZU51bWJlchgBIAEoCSIvCh9HZXRQaG9uZU51bWJlckJpbmRSZXdhcmRSZXF1ZXN0EgwKBFR5cGUYASABKAUihAEKIEdldFBob25lTnVtYmVyQmluZFJld2FyZFJlc3BvbnNlEhoKEkdldEZpcnN0UmV3YXJkVGltZRgBIAEoAxIcChRHZXRNb250aGx5UmV3YXJkVGltZRgCIAEoAxImCgpVcGRhdGVJbmZvGAMgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8iGAoWTG9naW5EZXZpY2VJbmZvUmVxdWVzdCKRAQoXTG9naW5EZXZpY2VJbmZvUmVzcG9uc2USQwoKRGV2aWNlSW5mbxgBIAMoCzIvLnByb3Rvcy5Mb2dpbkRldmljZUluZm9SZXNwb25zZS5EZXZpY2VJbmZvRW50cnkaMQoPRGV2aWNlSW5mb0VudHJ5EgsKA2tleRgBIAEoBRINCgV2YWx1ZRgCIAEoBToCOAEiKAoWTG9naW5EZXZpY2VQaWNrUmVxdWVzdBIOCgZEZXZpY2UYASABKAUiuQEKF0xvZ2luRGV2aWNlUGlja1Jlc3BvbnNlEkMKCkRldmljZUluZm8YASADKAsyLy5wcm90b3MuTG9naW5EZXZpY2VQaWNrUmVzcG9uc2UuRGV2aWNlSW5mb0VudHJ5EiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbxoxCg9EZXZpY2VJbmZvRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgFOgI4AWIGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo((Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[103]
  {
    new GeneratedClrTypeInfo(typeof (EventListRequest), (MessageParser) EventListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventItem), (MessageParser) EventItem.Parser, new string[4]
    {
      "EventID",
      "StartTimestamp",
      "EndTimestamp",
      "StageIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventListResponse), (MessageParser) EventListResponse.Parser, new string[1]
    {
      "EventList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SevenDaysCheckInfoRequest), (MessageParser) SevenDaysCheckInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SevenDaysCheckInfoResponse), (MessageParser) SevenDaysCheckInfoResponse.Parser, new string[2]
    {
      "CheckedDays",
      "RewardedDays"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SevenDaysCheckRewardRequest), (MessageParser) SevenDaysCheckRewardRequest.Parser, new string[1]
    {
      "RewardDay"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SevenDaysCheckRewardResponse), (MessageParser) SevenDaysCheckRewardResponse.Parser, new string[2]
    {
      "RewardDay",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankIncentiveInfoRequest), (MessageParser) RoadSRankIncentiveInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankIncentiveInfoResponse), (MessageParser) RoadSRankIncentiveInfoResponse.Parser, new string[2]
    {
      "RewardedRankIndex",
      "MaxRankAvailable"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankIncentiveRewardRequest), (MessageParser) RoadSRankIncentiveRewardRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RoadSRankIncentiveRewardResponse), (MessageParser) RoadSRankIncentiveRewardResponse.Parser, new string[2]
    {
      "RewardedRankIndex",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReservationRewardInfoRequest), (MessageParser) ReservationRewardInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReservationRewardInfoResponse), (MessageParser) ReservationRewardInfoResponse.Parser, new string[1]
    {
      "Rewarded"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReservationRewardRequest), (MessageParser) ReservationRewardRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ReservationRewardResponse), (MessageParser) ReservationRewardResponse.Parser, new string[1]
    {
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SocialMediaItem), (MessageParser) SocialMediaItem.Parser, new string[2]
    {
      "SocialMediaID",
      "State"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SocialMediaSharedInfoRequest), (MessageParser) SocialMediaSharedInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SocialMediaSharedInfoResponse), (MessageParser) SocialMediaSharedInfoResponse.Parser, new string[1]
    {
      "SharedSocialMedias"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SocialMediaShareRequest), (MessageParser) SocialMediaShareRequest.Parser, new string[1]
    {
      "SocialMediaID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SocialMediaShareResponse), (MessageParser) SocialMediaShareResponse.Parser, new string[1]
    {
      "SharedSocialMedia"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SocialMediaRewardRequest), (MessageParser) SocialMediaRewardRequest.Parser, new string[1]
    {
      "SocialMediaID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SocialMediaRewardResponse), (MessageParser) SocialMediaRewardResponse.Parser, new string[2]
    {
      "SharedSocialMedia",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NoobBookInfoRequest), (MessageParser) NoobBookInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NoobBookItem), (MessageParser) NoobBookItem.Parser, new string[2]
    {
      "NoobBookID",
      "State"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NoobBookInfoResponse), (MessageParser) NoobBookInfoResponse.Parser, new string[3]
    {
      "MainNoobBookID",
      "Rewarded",
      "NoobBookItems"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NoobBookItemPushResponse), (MessageParser) NoobBookItemPushResponse.Parser, new string[1]
    {
      "NoobBookItem"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NoobBookItemsRewardRequest), (MessageParser) NoobBookItemsRewardRequest.Parser, new string[1]
    {
      "NoobBookID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (NoobBookItemsRewardResponse), (MessageParser) NoobBookItemsRewardResponse.Parser, new string[2]
    {
      "NoobBookItems",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MainNoobBookRewardRequest), (MessageParser) MainNoobBookRewardRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MainNoobBookRewardResponse), (MessageParser) MainNoobBookRewardResponse.Parser, new string[4]
    {
      "NextMainNoobBookID",
      "Rewarded",
      "NextNoobBookItems",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RivenShopChangeInfo), (MessageParser) RivenShopChangeInfo.Parser, new string[7]
    {
      "IsOpening",
      "CurrentSeason",
      "ThisSeasonProduct",
      "NextSeasonProduct",
      "StartTimestamp",
      "EndTimestamp",
      "IsNewRefreshChecked"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RivenShopInfoRequest), (MessageParser) RivenShopInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RivenShopInfoResponse), (MessageParser) RivenShopInfoResponse.Parser, new string[4]
    {
      "IsOpening",
      "StartTimestamp",
      "EndTimestamp",
      "IsNewRefreshChecked"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RivenShopRefreshCheckRequest), (MessageParser) RivenShopRefreshCheckRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (RivenShopRefreshCheckResponse), (MessageParser) RivenShopRefreshCheckResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SnakeNewYearInfo), (MessageParser) SnakeNewYearInfo.Parser, new string[2]
    {
      "CurrentQuestID",
      "OpenLevel"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AirEventInfo), (MessageParser) AirEventInfo.Parser, new string[1]
    {
      "CurrentQuestID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SingleStageInfo), (MessageParser) SingleStageInfo.Parser, new string[3]
    {
      "StageID",
      "CurrentQuestID",
      "IsOpening"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StageEventInfo), (MessageParser) StageEventInfo.Parser, new string[1]
    {
      "Stages"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventChangePush), (MessageParser) EventChangePush.Parser, new string[3]
    {
      "IsOpening",
      "EventID",
      "StageID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventChangeInfoRequest), (MessageParser) EventChangeInfoRequest.Parser, new string[4]
    {
      "IsOpening",
      "EventID",
      "StageID",
      "IsStageOpening"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventChangeInfoResponse), (MessageParser) EventChangeInfoResponse.Parser, new string[14]
    {
      "IsOpening",
      "EventID",
      "QuestData",
      "NodeInfos",
      "EventList",
      "InteractionStateList",
      "StatData",
      "SnakeInfo",
      "AirEventInfo",
      "StageEventInfo",
      "RivenShopChangeInfo",
      "MilestoneInfos",
      "BountyInfos",
      "SystemBoostInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AirTypeEventInfoRequest), (MessageParser) AirTypeEventInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AirTypeEventInfo), (MessageParser) AirTypeEventInfo.Parser, new string[3]
    {
      "EventID",
      "CurrentQuestID",
      "OpenNode"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AirTypeEventInfoResponse), (MessageParser) AirTypeEventInfoResponse.Parser, new string[1]
    {
      "AirTpeInfos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (AirTypeEventInfoPush), (MessageParser) AirTypeEventInfoPush.Parser, new string[2]
    {
      "Info",
      "QuestData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SingEventInfo), (MessageParser) SingEventInfo.Parser, new string[3]
    {
      "EventID",
      "CheckedDay",
      "RewardDay"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventSingCheckInfoRequest), (MessageParser) EventSingCheckInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventSingCheckInfoResponse), (MessageParser) EventSingCheckInfoResponse.Parser, new string[1]
    {
      "SingEvents"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventSingCheckRewardRequest), (MessageParser) EventSingCheckRewardRequest.Parser, new string[2]
    {
      "EventID",
      "RewardDay"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventSingCheckRewardResponse), (MessageParser) EventSingCheckRewardResponse.Parser, new string[3]
    {
      "EventID",
      "RewardDay",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StageEventInfoRequest), (MessageParser) StageEventInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SingleStageEventInfo), (MessageParser) SingleStageEventInfo.Parser, new string[9]
    {
      "StageID",
      "CurrentQuestID",
      "OpenNode",
      "IsOpening",
      "BeginTime",
      "IsComplete",
      "EndTime",
      "IsActive",
      "IsStageRun"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MultiStageEventInfo), (MessageParser) MultiStageEventInfo.Parser, new string[5]
    {
      "EventID",
      "Stages",
      "MissionIDs",
      "TagInfo",
      "CompleteQuests"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (StageEventInfoResponse), (MessageParser) StageEventInfoResponse.Parser, new string[1]
    {
      "Infos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StageMissionRewardRequest), (MessageParser) StageMissionRewardRequest.Parser, new string[1]
    {
      "MissionIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StageMissionRewardResponse), (MessageParser) StageMissionRewardResponse.Parser, new string[3]
    {
      "MissionIDs",
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StageEventInfoPush), (MessageParser) StageEventInfoPush.Parser, new string[6]
    {
      "EventID",
      "StageID",
      "CurrentQuestID",
      "OpenNode",
      "QuestData",
      "IsComplete"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (StageEventTagPush), (MessageParser) StageEventTagPush.Parser, new string[3]
    {
      "EventID",
      "TagUpdate",
      "CompleteQuests"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (EventMilestoneInfoRequest), (MessageParser) EventMilestoneInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MileInfoByEvent), (MessageParser) MileInfoByEvent.Parser, new string[4]
    {
      "EventID",
      "MilestoneInfos",
      "MyChooseMileType",
      "PickJoinReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventMilestoneInfoResponse), (MessageParser) EventMilestoneInfoResponse.Parser, new string[1]
    {
      "Infos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventMilestoneInfoPush), (MessageParser) EventMilestoneInfoPush.Parser, new string[1]
    {
      "Infos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventChooseMileTypeRequest), (MessageParser) EventChooseMileTypeRequest.Parser, new string[1]
    {
      "MileType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventChooseMileTypeResponse), (MessageParser) EventChooseMileTypeResponse.Parser, new string[2]
    {
      "MileInfo",
      "InteractionStateList"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMilestoneJoinRewardRequest), (MessageParser) GetMilestoneJoinRewardRequest.Parser, new string[1]
    {
      "EventID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMilestoneJoinRewardResponse), (MessageParser) GetMilestoneJoinRewardResponse.Parser, new string[3]
    {
      "EventID",
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventBountyInfoRequest), (MessageParser) EventBountyInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BountyInfo), (MessageParser) BountyInfo.Parser, new string[3]
    {
      "BountyID",
      "Progress",
      "PickReward"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BountyInEvent), (MessageParser) BountyInEvent.Parser, new string[7]
    {
      "EventID",
      "DailyWaitBounties",
      "WeeklyWaitBounties",
      "DailyRunningBounties",
      "WeeklyRunningBounties",
      "PickedBounties",
      "StageID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventBountyInfoResponse), (MessageParser) EventBountyInfoResponse.Parser, new string[1]
    {
      "Infos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventAcceptBountyRequest), (MessageParser) EventAcceptBountyRequest.Parser, new string[2]
    {
      "EventID",
      "BountyID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventAcceptBountyResponse), (MessageParser) EventAcceptBountyResponse.Parser, new string[2]
    {
      "BountyInfo",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventPickRandomBountyRequest), (MessageParser) EventPickRandomBountyRequest.Parser, new string[1]
    {
      "EventID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventPickRandomBountyResponse), (MessageParser) EventPickRandomBountyResponse.Parser, new string[2]
    {
      "BountyInfo",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventBountyTagPush), (MessageParser) EventBountyTagPush.Parser, new string[2]
    {
      "EventID",
      "Infos"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventBountyRewardRequest), (MessageParser) EventBountyRewardRequest.Parser, new string[2]
    {
      "EventID",
      "BountyID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventBountyRewardResponse), (MessageParser) EventBountyRewardResponse.Parser, new string[3]
    {
      "BountyInfo",
      "Items",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventCancelBountyRequest), (MessageParser) EventCancelBountyRequest.Parser, new string[2]
    {
      "EventID",
      "BountyID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventCancelBountyResponse), (MessageParser) EventCancelBountyResponse.Parser, new string[2]
    {
      "BountyInfo",
      "BountyID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMilestoneRewardRequest), (MessageParser) GetMilestoneRewardRequest.Parser, new string[3]
    {
      "EventID",
      "Position",
      "MileType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMilestoneRewardResponse), (MessageParser) GetMilestoneRewardResponse.Parser, new string[5]
    {
      "EventID",
      "PickedReward",
      "Items",
      "UpdateInfo",
      "MileType"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SystemBoostChangeInfo), (MessageParser) SystemBoostChangeInfo.Parser, new string[5]
    {
      "IsOpening",
      "StartTimestamp",
      "EndTimestamp",
      "Boosts",
      "IsNewRefreshChecked"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SystemBoostInfoRequest), (MessageParser) SystemBoostInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SystemBoostInfoResponse), (MessageParser) SystemBoostInfoResponse.Parser, new string[6]
    {
      "EventID",
      "IsOpening",
      "StartTimestamp",
      "EndTimestamp",
      "Boosts",
      "IsNewRefreshChecked"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventRedPointRefreshCheckRequest), (MessageParser) EventRedPointRefreshCheckRequest.Parser, new string[1]
    {
      "EventID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (EventRedPointRefreshCheckResponse), (MessageParser) EventRedPointRefreshCheckResponse.Parser, new string[1]
    {
      "EventID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddBountyRequest), (MessageParser) CheatAddBountyRequest.Parser, new string[2]
    {
      "EventID",
      "BountyID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CheatAddBountyResponse), (MessageParser) CheatAddBountyResponse.Parser, new string[1]
    {
      "BountyInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SendPhoneVerificationCodeRequest), (MessageParser) SendPhoneVerificationCodeRequest.Parser, new string[1]
    {
      "PhoneNumber"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SendPhoneVerificationCodeResponse), (MessageParser) SendPhoneVerificationCodeResponse.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPhoneNumberBindInfoRequest), (MessageParser) GetPhoneNumberBindInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPhoneNumberBindInfoResponse), (MessageParser) GetPhoneNumberBindInfoResponse.Parser, new string[4]
    {
      "PhoneNumber",
      "GetFirstRewardTime",
      "GetMonthlyRewardTime",
      "MonthlyVerifyTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BindPhoneNumberRequest), (MessageParser) BindPhoneNumberRequest.Parser, new string[2]
    {
      "PhoneNumber",
      "Code"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BindPhoneNumberResponse), (MessageParser) BindPhoneNumberResponse.Parser, new string[2]
    {
      "PhoneNumber",
      "MonthlyVerifyTime"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (UnBindPhoneNumberRequest), (MessageParser) UnBindPhoneNumberRequest.Parser, new string[2]
    {
      "PhoneNumber",
      "Code"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (UnBindPhoneNumberResponse), (MessageParser) UnBindPhoneNumberResponse.Parser, new string[1]
    {
      "PhoneNumber"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPhoneNumberBindRewardRequest), (MessageParser) GetPhoneNumberBindRewardRequest.Parser, new string[1]
    {
      "Type"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPhoneNumberBindRewardResponse), (MessageParser) GetPhoneNumberBindRewardResponse.Parser, new string[3]
    {
      "GetFirstRewardTime",
      "GetMonthlyRewardTime",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LoginDeviceInfoRequest), (MessageParser) LoginDeviceInfoRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LoginDeviceInfoResponse), (MessageParser) LoginDeviceInfoResponse.Parser, new string[1]
    {
      "DeviceInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (LoginDevicePickRequest), (MessageParser) LoginDevicePickRequest.Parser, new string[1]
    {
      "Device"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (LoginDevicePickResponse), (MessageParser) LoginDevicePickResponse.Parser, new string[2]
    {
      "DeviceInfo",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1])
  }));

  public static FileDescriptor Descriptor => EventReflection.descriptor;
}
