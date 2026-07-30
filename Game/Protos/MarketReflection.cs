// Decompiled with JetBrains decompiler
// Type: Protos.MarketReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;

#nullable disable
namespace Protos;

public static class MarketReflection
{
  private static FileDescriptor descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String($"CgxNYXJrZXQucHJvdG8SBnByb3RvcxoKR2FtZS5wcm90byJ7CgtNYXJrZXRPcmRlchIKCgJJRBgBIAEoAxIOCgZJdGVtSUQYAiABKAUSEgoKVG90YWxQcmljZRgDIAEoBRIOCgZBbW91bnQYBCABKAUSDgoGRGVhbEF0GAUgASgDEg4KBlJlbWFpbhgGIAEoBRIMCgRSYW5rGAcgASgFIiEKH0dldFBlcnNvbmFsTWFya2V0SGlzdG9yeVJlcXVlc3Qi4wIKIEdldFBlcnNvbmFsTWFya2V0SGlzdG9yeVJlc3BvbnNlEigKC0V4Y2hhbmdlQnV5GAEgAygLMhMucHJvdG9zLk1hcmtldE9yZGVyEikKDEV4Y2hhbmdlU2VsbBgCIAMoCzITLnByb3Rvcy5NYXJrZXRPcmRlchIyCgpBdWN0aW9uQnV5GAMgAygLMh4ucHJvdG9zLk1hcmtldE9yZGVyV2l0aE1vZEluZm8SMwoLQXVjdGlvblNlbGwYBCADKAsyHi5wcm90b3MuTWFya2V0T3JkZXJXaXRoTW9kSW5mbxIYChBCaWRkZW5BdWN0aW9uSURzGAUgAygDEjIKCFNsaWNlQnV5GAYgAygLMiAucHJvdG9zLk1hcmtldE9yZGVyV2l0aFNsaWNlSW5mbxIzCglTbGljZVNlbGwYByADKAsyIC5wcm90b3MuTWFya2V0T3JkZXJXaXRoU2xpY2VJbmZvIvoBChZNYXJrZXRPcmRlcldpdGhNb2RJbmZvEiIKBU9yZGVyGAEgASgLMhMucHJvdG9zLk1hcmtldE9yZGVyEhEKCVJpdmVuVHlwZRgCIAEoBRJCCgpBdHRyaWJ1dGVzGAMgAygLMi4ucHJvdG9zLk1hcmtldE9yZGVyV2l0aE1vZEluZm8uQXR0cmlidXRlc0VudHJ5Eg0KBUxldmVsGAQgASgFEhAKCFBvbGFyaXR5GAUgASgFEhEKCUNhc3RDb3VudBgGIAEoBRoxCg9BdHRyaWJ1dGVzRW50cnkSCwoDa2V5GAEgASgFEg0KBXZhbHVlGAIgASgCOgI4ASJqChhNYXJrZXRPcmRlcldpdGhTbGljZUluZm8SIgoFT3JkZXIYASABKAsyEy5wcm90b3MuTWFya2V0T3JkZXISDQoFRWdnSUQYAiABKAUSDQoFUGV0SUQYAyABKAUSDAoER2VuZRgEIAMoBSJpCgpNYXJrZXRTZWxsEgoKAklEGAEgASgDEg4KBkl0ZW1JRBgCIAEoBRIRCglVbml0UHJpY2UYAyABKAUSDgoGQW1vdW50GAQgASgFEg4KBlJlbWFpbhgFIAEoBRIMCgRSYW5rGAYgASgFIh8KHUdldFBlcnNvbmFsTWFya2V0T3JkZXJSZXF1ZXN0IkMKHkdldFBlcnNvbmFsTWFya2V0T3JkZXJSZXNwb25zZRIhCgVTZWxscxgBIAMoCzISLnByb3Rvcy5NYXJrZXRTZWxsIlsKF1BsYWNlTWFya2V0T3JkZXJSZXF1ZXN0Eg4KBkl0ZW1JRBgBIAEoBRIRCglVbml0UHJpY2UYAiABKAUSDgoGQW1vdW50GAMgASgFEg0KBVNlcUlEGAQgASgFIpABChhQbGFjZU1hcmtldE9yZGVyUmVzcG9uc2USJgoKVXBkYXRlSW5mbxgBIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvEiEKBU9yZGVyGAIgASgLMhIucHJvdG9zLk1hcmtldFNlbGwSKQoLU3VibWl0SXRlbXMYAyADKAsyFC5wcm90b3MuQmFja1BhY2tJdGVtIisKGENhbmNlbE1hcmtldE9yZGVyUmVxdWVzdBIPCgdPcmRlcklEGAEgASgDIlQKGUNhbmNlbE1hcmtldE9yZGVyUmVzcG9uc2USDwoHT3JkZXJJRBgBIAEoAxImCgpVcGRhdGVJbmZvGAIgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8icQoaUHVyY2hhc2VNYXJrZXRPcmRlclJlcXVlc3QSDgoGSXRlbUlEGAEgASgFEhEKCVVuaXRQcmljZRgCIAEoBRIOCgZBbW91bnQYAyABKAUSDAoEUmFuaxgEIAEoBRISCgpUb3RhbFByaWNlGAUgASgFIlUKG1B1cmNoYXNlTWFya2V0T3JkZXJSZXNwb25zZRIOCgZJdGVtSUQYASABKAUSJgoKVXBkYXRlSW5mbxgCIAEoCzISLnByb3Rvcy5VcGRhdGVJbmZvIi4KCVByaWNlU3RlcBIRCglVbml0UHJpY2UYASABKAUSDgoGQW1vdW50GAIgASgFIoYBCgtQcmljZUxhZGRlchIlCgpQcmljZVN0ZXBzGAEgAygLMhEucHJvdG9zLlByaWNlU3RlcBIUCgxDbG9zaW5nUHJpY2UYAiABKAUSFgoOTGltaXREb3duUHJpY2UYAyABKAUSFAoMTGltaXRVcFByaWNlGAQgASgFEgwKBFJhbmsYBSABKAUiQAoZR2V0SXRlbVByaWNlTGFkZGVyUmVxdWVzdBIPCgdJdGVtSURzGAEgAygFEhIKClNlYXJjaFJhbmsYAiABKAgiPAoPUHJpY2VMYWRkZXJMaXN0EikKDFByaWNlTGFkZGVycxgBIAMoCzITLnByb3Rvcy5QcmljZUxhZGRlciK8AQoaR2V0SXRlbVByaWNlTGFkZGVyUmVzcG9uc2USTgoOUHJpY2VMYWRkZXJNYXAYASADKAsyNi5wcm90b3MuR2V0SXRlbVByaWNlTGFkZGVyUmVzcG9uc2UuUHJpY2VMYWRkZXJNYXBFbnRyeRpOChNQcmljZUxhZGRlck1hcEVudHJ5EgsKA2tleRgBIAEoBRImCgV2YWx1ZRgCIAEoCzIXLnByb3Rvcy5QcmljZUxhZGRlckxpc3Q6AjgBIvYBCg1NYXJrZXRBdWN0aW9uEgoKAklEGAEgASgDEg4KBkl0ZW1JRBgCIAEoBRIVCg1TdGFydGluZ1ByaWNlGAMgASgFEhMKC0J1eW91dFByaWNlGAQgASgFEhAKCFRvcFByaWNlGAUgASgFEg8KB1Nob3duQXQYBiABKAMSKAoLTW9kUGFja0l0ZW0YByABKAsyEy5wcm90b3MuTW9kUGFja0l0ZW0SEgoKRmluaXNoZWRBdBgIIAEoAxIQCghCaWRQcmljZRgJIAEoBRIqCgxQZXRTbGljZUl0ZW0YCiABKAsyFC5wcm90b3MuUGV0U2xpY2VJdGVtImcKGkNyZWF0ZU1hcmtldEF1Y3Rpb25SZXF1ZXN0Eg4KBkl0ZW1JRBgBIAEoBRINCgVTZXFJRBgCIAEoBRIVCg1TdGFydGluZ1ByaWNlGAMgASgFEhMKC0J1eW91dFByaWNlGAQgASgFIm0KG0NyZWF0ZU1hcmtldEF1Y3Rpb25SZXNwb25zZRImCgpVcGRhdGVJbmZvGAEgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SJgoHQXVjdGlvbhgCIAEoCzIVLnByb3Rvcy5NYXJrZXRBdWN0aW9uIi8KGkNhbmNlbE1hcmtldEF1Y3Rpb25SZXF1ZXN0EhEKCUF1Y3Rpb25JRBgBIAEoAyJYChtDYW5jZWxNYXJrZXRBdWN0aW9uUmVzcG9uc2USEQoJQXVjdGlvbklEGAEgASgDEiYKClVwZGF0ZUluZm8YAiABKAsyEi5wcm90b3MuVXBkYXRlSW5mbyI+ChdCaWRNYXJrZXRBdWN0aW9uUmVxdWVzdBIRCglBdWN0aW9uSUQYASABKAMSEAoIQmlkUHJpY2UYAiABKAUioAEKGEJpZE1hcmtldEF1Y3Rpb25SZXNwb25zZRIRCglBdWN0aW9uSUQYASABKAMSEAoIVG9wUHJpY2UYAiABKAUSEgoKRmluaXNoZWRBdBgDIAEoAxImCgpVcGRhdGVJbmZvGAQgASgLMhIucHJvdG9zLlVwZGF0ZUluZm8SEQoJRXJyb3JDb2RlGAUgASgJEhAKCEJpZFByaWNlGAYgASgFIiEKH0dldFBlcnNvbmFsTWFya2V0QXVjdGlvblJlcXVlc3QiSwogR2V0UGVyc29uYWxNYXJrZXRBdWN0aW9uUmVzcG9uc2USJwoIQXVjdGlvbnMYASADKAsyFS5wcm90b3MuTWFya2V0QXVjdGlvbiIOCgxNb2RTZWFyY2hLZXkivgIKHVNlYXJjaE1vZE1hcmtldEF1Y3Rpb25SZXF1ZXN0EgwKBFBhZ2UYASABKAUSEgoKTW9kSXRlbUlEcxgCIAMoBRISCgpQb2xhcml0aWVzGAMgAygFEhEKCVJpdmVuVHlwZRgEIAMoBRIcChRQb3NpdGl2ZUF0dHJpYnV0ZUlEcxgFIAMoBRIcChROZWdhdGl2ZUF0dHJpYnV0ZUlEcxgGIAMoBRIUCgxDYXN0Q291bnRNaW4YByABKAUSFAoMQ2FzdENvdW50TWF4GAggASgFEhIKCklzRnVsbFJhbmsYCSABKAgSJQoGU3RhdHVzGAogASgOMhUucHJvdG9zLkF1Y3Rpb25TdGF0dXMSEgoKTXJNZWV0T25seRgLIAEoCBIPCgdTb3J0S2V5GAwgASgFEgwKBERlc2MYDSABKAgiZgoeU2VhcmNoTW9kTWFya2V0QXVjdGlvblJlc3BvbnNlEgwKBFBhZ2UYASABKAUSDQoFVG90YWwYAiABKAUSJwoIQXVjdGlvbnMYAyADKAsyFS5wcm90b3MuTWFya2V0QXVjdGlvbiIxChtHZXRNYXJrZXRBdWN0aW9uSW5mb1JlcXVlc3QSEgoKQXVjdGlvbklEcxgBIAMoAyJHChxHZXRNYXJrZXRBdWN0aW9uSW5mb1Jlc3BvbnNlEicKCEF1Y3Rpb25zGAEgAygLMhUucHJvdG9zLk1hcmtldEF1Y3Rpb24iPwodU2VhcmNoUGV0TWFya2V0QXVjdGlvblJlcXVlc3QSDAoEUGFnZRgBIAEoBRIQCghQYWdlU2l6ZRgCIAEoBSJPCh5TZWFyY2hQZXRNYXJrZXRBdWN0aW9uUmVzcG9uc2USDQoFVG90YWwYASABKAUSDAoEUGFnZRgCIAEoBRIQCghQYWdlU2l6ZRgDIAEoBSI4ChVNYXJrZXRPcmRlclVwZGF0ZVB1c2gSDwoHT3JkZXJJRBgBIAEoAxIOCgZSZW1haW4YAiABKAUiLgoZTWFya2V0QXVjdGlvbkNvbXBsZXRlUHVzaBIRCglBdWN0aW9uSUQYASABKAMiLwodR2V0TWFya2V0T3JkZXJJdGVtTG9ja1JlcXVlc3QSDgoGSXRlbUlEGAEgASgFIk0KHkdldE1hcmtldE9yZGVySXRlbUxvY2tSZXNwb25zZRIOCgZJdGVtSUQYASABKAUSGwoTTG9ja0V4cGlyZVRpbWVzdGFtcBgCIAEoAyJ5ChdNYXJrZXRBdWN0aW9uVXBkYXRlUHVzaBIRCglBdWN0aW9uSUQYASABKAMSJQoGU3RhdHVzGAIgASgOMhUucHJvdG9zLkF1Y3Rpb25TdGF0dXMSEAoIVG9wUHJpY2UYAyABKAUSEgoKRmluaXNoZWRBdBgEIAEoAyIZChdHZXRCaWRkZW5BdWN0aW9uUmVxdWVzdCJDChhHZXRCaWRkZW5BdWN0aW9uUmVzcG9uc2USJwoIQXVjdGlvbnMYASADKAsyFS5wcm90b3MuTWFya2V0QXVjdGlvbiIYChZHZXRNYXJrZXRTdGF0dXNSZXF1ZXN0In0KF0dldE1hcmtldFN0YXR1c1Jlc3BvbnNlEi8KEU1hcmtldE9yZGVyU3RhdHVzGAEgASgOMhQucHJvdG9zLk1hcmtldFN0YXR1cxIxChNNYXJrZXRBdWN0aW9uU3RhdHVzGAIgASgOMhQucHJvdG9zLk1hcmtldFN0YXR1cyIfCh1NYXJrZXREYWlseUFjdGlvbkNvdW50UmVxdWVzdCJJCh5NYXJrZXREYWlseUFjdGlvbkNvdW50UmVzcG9uc2USDQoFQ291bnQYASABKAUSGAoQUmVmcmVzaFRpbWVzdGFtcBgCIAEoAyIzCiJNYXJrZXREYWlseUFjdGlvbkNvdW50UHVzaFJlc3BvbnNlEg0KBUNvdW50GAEgASgFIlwKGU1hcmtldEJpZFBhc3NQdXNoUmVzcG9uc2USEQoJQXVjdGlvbklEGAEgASgDEiwKDEN1cnJlbmN5RGF0YRgCIAMoCzIWLnByb3Rvcy5DdXJyZW5jeUVudGl0eSIhCh9NYXJrZXRPcmRlckF0dGVudGlvbkxpc3RSZXF1ZXN0IjsKIE1hcmtldE9yZGVyQXR0ZW50aW9uTGlzdFJlc3BvbnNlEhcKD09yZGVyQXR0ZW5kS2V5cxgBIAMoCSIyChhNYXJrZXRPcmRlckF0dGVuZFJlcXVlc3QSFgoOT3JkZXJBdHRlbmRLZXkYASABKAkiMwoZTWFya2V0T3JkZXJBdHRlbmRSZXNwb25zZRIWCg5PcmRlckF0dGVuZEtleRgBIAEoCSI0ChpNYXJrZXRPcmRlclVuZm9sbG93UmVxdWVzdBIWCg5PcmRlckF0dGVuZEtleRgBIAEoCSI1ChtNYXJrZXRPcmRlclVuZm9sbG93UmVzcG9uc2USFgoOT3JkZXJBdHRlbmRLZXkYASABKAkiIwohTWFya2V0QXVjdGlvbkF0dGVudGlvbkxpc3RSZXF1ZXN0IjgKIk1hcmtldEF1Y3Rpb25BdHRlbnRpb25MaXN0UmVzcG9uc2USEgoKQXVjdGlvbklEcxgBIAMoAyIvChpNYXJrZXRBdWN0aW9uQXR0ZW5kUmVxdWVzdBIRCglBdWN0aW9uSUQYASABKAMiMAobTWFya2V0QXVjdGlvbkF0dGVuZFJlc3BvbnNlEhEKCUF1Y3Rpb25JRBgBIAEoAyIxChxNYXJrZXRBdWN0aW9uVW5mb2xsb3dSZXF1ZXN0EhEKCUF1Y3Rpb25JRBgBIAEoAyIyCh1NYXJrZXRBdWN0aW9uVW5mb2xsb3dSZXNwb25zZRIRCglBdWN0aW9uSUQYASABKAMilgEKH1NlYXJjaFNsaWNlTWFya2V0QXVjdGlvblJlcXVlc3QSDAoEUGFnZRgBIAEoBRIQCghQZXRJdGVtcxgCIAMoBRINCgVHZW5lcxgDIAMoBRIlCgZTdGF0dXMYBCABKA4yFS5wcm90b3MuQXVjdGlvblN0YXR1cxIPCgdTb3J0S2V5GAUgASgFEgwKBERlc2MYBiABKAgiaAogU2VhcmNoU2xpY2VNYXJrZXRBdWN0aW9uUmVzcG9uc2USDAoEUGFnZRgBIAEoBRINCgVUb3RhbBgCIAEoBRInCghBdWN0aW9ucxgDIAMoCzIVLnByb3Rvcy5NYXJrZXRBdWN0aW9uKpEBCg1BdWN0aW9uU3RhdHVzEhgKFEF1Y3Rpb25TdGF0dXNJbnZhbGlkEAASGAoUQXVjdGlvblN0YXR1c0NyZWF0ZWQQARIWChJBdWN0aW9uU3RhdHVzU2hvd24QAhIYChRBdWN0aW9uU3RhdHVzU3RhcnRlZBADEhoKFkF1Y3Rpb25TdGF0dXNDb21wbGV0ZWQQBCpzCgxNYXJrZXRTdGF0dXMSEQoNTWFya2V0SW52YWxpZBAAEg8KC01hcmtldENsb3NlEAESDgoKTWFya2V0T3BlbhACEhUKEU1hcmtldFN5c3RlbUNsb3NlEAMSGAoUTWFya2V0UGxhY2VGb3JiaWRkZW4QBGIGcHJvdG8z"), new FileDescriptor[1]
  {
    GameReflection.Descriptor
  }, new GeneratedClrTypeInfo(new Type[2]
  {
    typeof (AuctionStatus),
    typeof (MarketStatus)
  }, (Extension[]) null, new GeneratedClrTypeInfo[62]
  {
    new GeneratedClrTypeInfo(typeof (MarketOrder), (MessageParser) MarketOrder.Parser, new string[7]
    {
      "ID",
      "ItemID",
      "TotalPrice",
      "Amount",
      "DealAt",
      "Remain",
      "Rank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPersonalMarketHistoryRequest), (MessageParser) GetPersonalMarketHistoryRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPersonalMarketHistoryResponse), (MessageParser) GetPersonalMarketHistoryResponse.Parser, new string[7]
    {
      "ExchangeBuy",
      "ExchangeSell",
      "AuctionBuy",
      "AuctionSell",
      "BiddenAuctionIDs",
      "SliceBuy",
      "SliceSell"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketOrderWithModInfo), (MessageParser) MarketOrderWithModInfo.Parser, new string[6]
    {
      "Order",
      "RivenType",
      "Attributes",
      "Level",
      "Polarity",
      "CastCount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (MarketOrderWithSliceInfo), (MessageParser) MarketOrderWithSliceInfo.Parser, new string[4]
    {
      "Order",
      "EggID",
      "PetID",
      "Gene"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketSell), (MessageParser) MarketSell.Parser, new string[6]
    {
      "ID",
      "ItemID",
      "UnitPrice",
      "Amount",
      "Remain",
      "Rank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPersonalMarketOrderRequest), (MessageParser) GetPersonalMarketOrderRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPersonalMarketOrderResponse), (MessageParser) GetPersonalMarketOrderResponse.Parser, new string[1]
    {
      "Sells"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PlaceMarketOrderRequest), (MessageParser) PlaceMarketOrderRequest.Parser, new string[4]
    {
      "ItemID",
      "UnitPrice",
      "Amount",
      "SeqID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PlaceMarketOrderResponse), (MessageParser) PlaceMarketOrderResponse.Parser, new string[3]
    {
      "UpdateInfo",
      "Order",
      "SubmitItems"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CancelMarketOrderRequest), (MessageParser) CancelMarketOrderRequest.Parser, new string[1]
    {
      "OrderID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CancelMarketOrderResponse), (MessageParser) CancelMarketOrderResponse.Parser, new string[2]
    {
      "OrderID",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PurchaseMarketOrderRequest), (MessageParser) PurchaseMarketOrderRequest.Parser, new string[5]
    {
      "ItemID",
      "UnitPrice",
      "Amount",
      "Rank",
      "TotalPrice"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PurchaseMarketOrderResponse), (MessageParser) PurchaseMarketOrderResponse.Parser, new string[2]
    {
      "ItemID",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PriceStep), (MessageParser) PriceStep.Parser, new string[2]
    {
      "UnitPrice",
      "Amount"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PriceLadder), (MessageParser) PriceLadder.Parser, new string[5]
    {
      "PriceSteps",
      "ClosingPrice",
      "LimitDownPrice",
      "LimitUpPrice",
      "Rank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetItemPriceLadderRequest), (MessageParser) GetItemPriceLadderRequest.Parser, new string[2]
    {
      "ItemIDs",
      "SearchRank"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (PriceLadderList), (MessageParser) PriceLadderList.Parser, new string[1]
    {
      "PriceLadders"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetItemPriceLadderResponse), (MessageParser) GetItemPriceLadderResponse.Parser, new string[1]
    {
      "PriceLadderMap"
    }, (string[]) null, (Type[]) null, (Extension[]) null, new GeneratedClrTypeInfo[1]),
    new GeneratedClrTypeInfo(typeof (MarketAuction), (MessageParser) MarketAuction.Parser, new string[10]
    {
      "ID",
      "ItemID",
      "StartingPrice",
      "BuyoutPrice",
      "TopPrice",
      "ShownAt",
      "ModPackItem",
      "FinishedAt",
      "BidPrice",
      "PetSliceItem"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreateMarketAuctionRequest), (MessageParser) CreateMarketAuctionRequest.Parser, new string[4]
    {
      "ItemID",
      "SeqID",
      "StartingPrice",
      "BuyoutPrice"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CreateMarketAuctionResponse), (MessageParser) CreateMarketAuctionResponse.Parser, new string[2]
    {
      "UpdateInfo",
      "Auction"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CancelMarketAuctionRequest), (MessageParser) CancelMarketAuctionRequest.Parser, new string[1]
    {
      "AuctionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (CancelMarketAuctionResponse), (MessageParser) CancelMarketAuctionResponse.Parser, new string[2]
    {
      "AuctionID",
      "UpdateInfo"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BidMarketAuctionRequest), (MessageParser) BidMarketAuctionRequest.Parser, new string[2]
    {
      "AuctionID",
      "BidPrice"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (BidMarketAuctionResponse), (MessageParser) BidMarketAuctionResponse.Parser, new string[6]
    {
      "AuctionID",
      "TopPrice",
      "FinishedAt",
      "UpdateInfo",
      "ErrorCode",
      "BidPrice"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPersonalMarketAuctionRequest), (MessageParser) GetPersonalMarketAuctionRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetPersonalMarketAuctionResponse), (MessageParser) GetPersonalMarketAuctionResponse.Parser, new string[1]
    {
      "Auctions"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (ModSearchKey), (MessageParser) ModSearchKey.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchModMarketAuctionRequest), (MessageParser) SearchModMarketAuctionRequest.Parser, new string[13]
    {
      "Page",
      "ModItemIDs",
      "Polarities",
      "RivenType",
      "PositiveAttributeIDs",
      "NegativeAttributeIDs",
      "CastCountMin",
      "CastCountMax",
      "IsFullRank",
      "Status",
      "MrMeetOnly",
      "SortKey",
      "Desc"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchModMarketAuctionResponse), (MessageParser) SearchModMarketAuctionResponse.Parser, new string[3]
    {
      "Page",
      "Total",
      "Auctions"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMarketAuctionInfoRequest), (MessageParser) GetMarketAuctionInfoRequest.Parser, new string[1]
    {
      "AuctionIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMarketAuctionInfoResponse), (MessageParser) GetMarketAuctionInfoResponse.Parser, new string[1]
    {
      "Auctions"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchPetMarketAuctionRequest), (MessageParser) SearchPetMarketAuctionRequest.Parser, new string[2]
    {
      "Page",
      "PageSize"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchPetMarketAuctionResponse), (MessageParser) SearchPetMarketAuctionResponse.Parser, new string[3]
    {
      "Total",
      "Page",
      "PageSize"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketOrderUpdatePush), (MessageParser) MarketOrderUpdatePush.Parser, new string[2]
    {
      "OrderID",
      "Remain"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketAuctionCompletePush), (MessageParser) MarketAuctionCompletePush.Parser, new string[1]
    {
      "AuctionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMarketOrderItemLockRequest), (MessageParser) GetMarketOrderItemLockRequest.Parser, new string[1]
    {
      "ItemID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMarketOrderItemLockResponse), (MessageParser) GetMarketOrderItemLockResponse.Parser, new string[2]
    {
      "ItemID",
      "LockExpireTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketAuctionUpdatePush), (MessageParser) MarketAuctionUpdatePush.Parser, new string[4]
    {
      "AuctionID",
      "Status",
      "TopPrice",
      "FinishedAt"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetBiddenAuctionRequest), (MessageParser) GetBiddenAuctionRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetBiddenAuctionResponse), (MessageParser) GetBiddenAuctionResponse.Parser, new string[1]
    {
      "Auctions"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMarketStatusRequest), (MessageParser) GetMarketStatusRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (GetMarketStatusResponse), (MessageParser) GetMarketStatusResponse.Parser, new string[2]
    {
      "MarketOrderStatus",
      "MarketAuctionStatus"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketDailyActionCountRequest), (MessageParser) MarketDailyActionCountRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketDailyActionCountResponse), (MessageParser) MarketDailyActionCountResponse.Parser, new string[2]
    {
      "Count",
      "RefreshTimestamp"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketDailyActionCountPushResponse), (MessageParser) MarketDailyActionCountPushResponse.Parser, new string[1]
    {
      "Count"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketBidPassPushResponse), (MessageParser) MarketBidPassPushResponse.Parser, new string[2]
    {
      "AuctionID",
      "CurrencyData"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketOrderAttentionListRequest), (MessageParser) MarketOrderAttentionListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketOrderAttentionListResponse), (MessageParser) MarketOrderAttentionListResponse.Parser, new string[1]
    {
      "OrderAttendKeys"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketOrderAttendRequest), (MessageParser) MarketOrderAttendRequest.Parser, new string[1]
    {
      "OrderAttendKey"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketOrderAttendResponse), (MessageParser) MarketOrderAttendResponse.Parser, new string[1]
    {
      "OrderAttendKey"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketOrderUnfollowRequest), (MessageParser) MarketOrderUnfollowRequest.Parser, new string[1]
    {
      "OrderAttendKey"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketOrderUnfollowResponse), (MessageParser) MarketOrderUnfollowResponse.Parser, new string[1]
    {
      "OrderAttendKey"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketAuctionAttentionListRequest), (MessageParser) MarketAuctionAttentionListRequest.Parser, (string[]) null, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketAuctionAttentionListResponse), (MessageParser) MarketAuctionAttentionListResponse.Parser, new string[1]
    {
      "AuctionIDs"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketAuctionAttendRequest), (MessageParser) MarketAuctionAttendRequest.Parser, new string[1]
    {
      "AuctionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketAuctionAttendResponse), (MessageParser) MarketAuctionAttendResponse.Parser, new string[1]
    {
      "AuctionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketAuctionUnfollowRequest), (MessageParser) MarketAuctionUnfollowRequest.Parser, new string[1]
    {
      "AuctionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (MarketAuctionUnfollowResponse), (MessageParser) MarketAuctionUnfollowResponse.Parser, new string[1]
    {
      "AuctionID"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchSliceMarketAuctionRequest), (MessageParser) SearchSliceMarketAuctionRequest.Parser, new string[6]
    {
      "Page",
      "PetItems",
      "Genes",
      "Status",
      "SortKey",
      "Desc"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null),
    new GeneratedClrTypeInfo(typeof (SearchSliceMarketAuctionResponse), (MessageParser) SearchSliceMarketAuctionResponse.Parser, new string[3]
    {
      "Page",
      "Total",
      "Auctions"
    }, (string[]) null, (Type[]) null, (Extension[]) null, (GeneratedClrTypeInfo[]) null)
  }));

  public static FileDescriptor Descriptor => MarketReflection.descriptor;
}
