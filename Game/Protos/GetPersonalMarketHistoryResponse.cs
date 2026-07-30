// Decompiled with JetBrains decompiler
// Type: Protos.GetPersonalMarketHistoryResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetPersonalMarketHistoryResponse : 
  IMessage<GetPersonalMarketHistoryResponse>,
  IMessage,
  IEquatable<GetPersonalMarketHistoryResponse>,
  IDeepCloneable<GetPersonalMarketHistoryResponse>
{
  private static readonly MessageParser<GetPersonalMarketHistoryResponse> _parser = new MessageParser<GetPersonalMarketHistoryResponse>((Func<GetPersonalMarketHistoryResponse>) (() => new GetPersonalMarketHistoryResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ExchangeBuyFieldNumber = 1;
  private static readonly FieldCodec<MarketOrder> _repeated_exchangeBuy_codec = FieldCodec.ForMessage<MarketOrder>(10U, MarketOrder.Parser);
  private readonly RepeatedField<MarketOrder> exchangeBuy_ = new RepeatedField<MarketOrder>();
  public const int ExchangeSellFieldNumber = 2;
  private static readonly FieldCodec<MarketOrder> _repeated_exchangeSell_codec = FieldCodec.ForMessage<MarketOrder>(18U, MarketOrder.Parser);
  private readonly RepeatedField<MarketOrder> exchangeSell_ = new RepeatedField<MarketOrder>();
  public const int AuctionBuyFieldNumber = 3;
  private static readonly FieldCodec<MarketOrderWithModInfo> _repeated_auctionBuy_codec = FieldCodec.ForMessage<MarketOrderWithModInfo>(26U, MarketOrderWithModInfo.Parser);
  private readonly RepeatedField<MarketOrderWithModInfo> auctionBuy_ = new RepeatedField<MarketOrderWithModInfo>();
  public const int AuctionSellFieldNumber = 4;
  private static readonly FieldCodec<MarketOrderWithModInfo> _repeated_auctionSell_codec = FieldCodec.ForMessage<MarketOrderWithModInfo>(34U, MarketOrderWithModInfo.Parser);
  private readonly RepeatedField<MarketOrderWithModInfo> auctionSell_ = new RepeatedField<MarketOrderWithModInfo>();
  public const int BiddenAuctionIDsFieldNumber = 5;
  private static readonly FieldCodec<long> _repeated_biddenAuctionIDs_codec = FieldCodec.ForInt64(42U);
  private readonly RepeatedField<long> biddenAuctionIDs_ = new RepeatedField<long>();
  public const int SliceBuyFieldNumber = 6;
  private static readonly FieldCodec<MarketOrderWithSliceInfo> _repeated_sliceBuy_codec = FieldCodec.ForMessage<MarketOrderWithSliceInfo>(50U, MarketOrderWithSliceInfo.Parser);
  private readonly RepeatedField<MarketOrderWithSliceInfo> sliceBuy_ = new RepeatedField<MarketOrderWithSliceInfo>();
  public const int SliceSellFieldNumber = 7;
  private static readonly FieldCodec<MarketOrderWithSliceInfo> _repeated_sliceSell_codec = FieldCodec.ForMessage<MarketOrderWithSliceInfo>(58U, MarketOrderWithSliceInfo.Parser);
  private readonly RepeatedField<MarketOrderWithSliceInfo> sliceSell_ = new RepeatedField<MarketOrderWithSliceInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<GetPersonalMarketHistoryResponse> Parser
  {
    get => GetPersonalMarketHistoryResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetPersonalMarketHistoryResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketHistoryResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketHistoryResponse(GetPersonalMarketHistoryResponse other)
    : this()
  {
    this.exchangeBuy_ = other.exchangeBuy_.Clone();
    this.exchangeSell_ = other.exchangeSell_.Clone();
    this.auctionBuy_ = other.auctionBuy_.Clone();
    this.auctionSell_ = other.auctionSell_.Clone();
    this.biddenAuctionIDs_ = other.biddenAuctionIDs_.Clone();
    this.sliceBuy_ = other.sliceBuy_.Clone();
    this.sliceSell_ = other.sliceSell_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketHistoryResponse Clone() => new GetPersonalMarketHistoryResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MarketOrder> ExchangeBuy => this.exchangeBuy_;

  [DebuggerNonUserCode]
  public RepeatedField<MarketOrder> ExchangeSell => this.exchangeSell_;

  [DebuggerNonUserCode]
  public RepeatedField<MarketOrderWithModInfo> AuctionBuy => this.auctionBuy_;

  [DebuggerNonUserCode]
  public RepeatedField<MarketOrderWithModInfo> AuctionSell => this.auctionSell_;

  [DebuggerNonUserCode]
  public RepeatedField<long> BiddenAuctionIDs => this.biddenAuctionIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<MarketOrderWithSliceInfo> SliceBuy => this.sliceBuy_;

  [DebuggerNonUserCode]
  public RepeatedField<MarketOrderWithSliceInfo> SliceSell => this.sliceSell_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetPersonalMarketHistoryResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetPersonalMarketHistoryResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.exchangeBuy_.Equals(other.exchangeBuy_) && this.exchangeSell_.Equals(other.exchangeSell_) && this.auctionBuy_.Equals(other.auctionBuy_) && this.auctionSell_.Equals(other.auctionSell_) && this.biddenAuctionIDs_.Equals(other.biddenAuctionIDs_) && this.sliceBuy_.Equals(other.sliceBuy_) && this.sliceSell_.Equals(other.sliceSell_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.exchangeBuy_.GetHashCode() ^ this.exchangeSell_.GetHashCode() ^ this.auctionBuy_.GetHashCode() ^ this.auctionSell_.GetHashCode() ^ this.biddenAuctionIDs_.GetHashCode() ^ this.sliceBuy_.GetHashCode() ^ this.sliceSell_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.exchangeBuy_.WriteTo(output, GetPersonalMarketHistoryResponse._repeated_exchangeBuy_codec);
    this.exchangeSell_.WriteTo(output, GetPersonalMarketHistoryResponse._repeated_exchangeSell_codec);
    this.auctionBuy_.WriteTo(output, GetPersonalMarketHistoryResponse._repeated_auctionBuy_codec);
    this.auctionSell_.WriteTo(output, GetPersonalMarketHistoryResponse._repeated_auctionSell_codec);
    this.biddenAuctionIDs_.WriteTo(output, GetPersonalMarketHistoryResponse._repeated_biddenAuctionIDs_codec);
    this.sliceBuy_.WriteTo(output, GetPersonalMarketHistoryResponse._repeated_sliceBuy_codec);
    this.sliceSell_.WriteTo(output, GetPersonalMarketHistoryResponse._repeated_sliceSell_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.exchangeBuy_.CalculateSize(GetPersonalMarketHistoryResponse._repeated_exchangeBuy_codec) + this.exchangeSell_.CalculateSize(GetPersonalMarketHistoryResponse._repeated_exchangeSell_codec) + this.auctionBuy_.CalculateSize(GetPersonalMarketHistoryResponse._repeated_auctionBuy_codec) + this.auctionSell_.CalculateSize(GetPersonalMarketHistoryResponse._repeated_auctionSell_codec) + this.biddenAuctionIDs_.CalculateSize(GetPersonalMarketHistoryResponse._repeated_biddenAuctionIDs_codec) + this.sliceBuy_.CalculateSize(GetPersonalMarketHistoryResponse._repeated_sliceBuy_codec) + this.sliceSell_.CalculateSize(GetPersonalMarketHistoryResponse._repeated_sliceSell_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetPersonalMarketHistoryResponse other)
  {
    if (other == null)
      return;
    this.exchangeBuy_.Add((IEnumerable<MarketOrder>) other.exchangeBuy_);
    this.exchangeSell_.Add((IEnumerable<MarketOrder>) other.exchangeSell_);
    this.auctionBuy_.Add((IEnumerable<MarketOrderWithModInfo>) other.auctionBuy_);
    this.auctionSell_.Add((IEnumerable<MarketOrderWithModInfo>) other.auctionSell_);
    this.biddenAuctionIDs_.Add((IEnumerable<long>) other.biddenAuctionIDs_);
    this.sliceBuy_.Add((IEnumerable<MarketOrderWithSliceInfo>) other.sliceBuy_);
    this.sliceSell_.Add((IEnumerable<MarketOrderWithSliceInfo>) other.sliceSell_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          this.exchangeBuy_.AddEntriesFrom(input, GetPersonalMarketHistoryResponse._repeated_exchangeBuy_codec);
          continue;
        case 18:
          this.exchangeSell_.AddEntriesFrom(input, GetPersonalMarketHistoryResponse._repeated_exchangeSell_codec);
          continue;
        case 26:
          this.auctionBuy_.AddEntriesFrom(input, GetPersonalMarketHistoryResponse._repeated_auctionBuy_codec);
          continue;
        case 34:
          this.auctionSell_.AddEntriesFrom(input, GetPersonalMarketHistoryResponse._repeated_auctionSell_codec);
          continue;
        case 40:
        case 42:
          this.biddenAuctionIDs_.AddEntriesFrom(input, GetPersonalMarketHistoryResponse._repeated_biddenAuctionIDs_codec);
          continue;
        case 50:
          this.sliceBuy_.AddEntriesFrom(input, GetPersonalMarketHistoryResponse._repeated_sliceBuy_codec);
          continue;
        case 58:
          this.sliceSell_.AddEntriesFrom(input, GetPersonalMarketHistoryResponse._repeated_sliceSell_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
