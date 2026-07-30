// Decompiled with JetBrains decompiler
// Type: Protos.GetMarketAuctionInfoResponse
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

public sealed class GetMarketAuctionInfoResponse : 
  IMessage<GetMarketAuctionInfoResponse>,
  IMessage,
  IEquatable<GetMarketAuctionInfoResponse>,
  IDeepCloneable<GetMarketAuctionInfoResponse>
{
  private static readonly MessageParser<GetMarketAuctionInfoResponse> _parser = new MessageParser<GetMarketAuctionInfoResponse>((Func<GetMarketAuctionInfoResponse>) (() => new GetMarketAuctionInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionsFieldNumber = 1;
  private static readonly FieldCodec<MarketAuction> _repeated_auctions_codec = FieldCodec.ForMessage<MarketAuction>(10U, MarketAuction.Parser);
  private readonly RepeatedField<MarketAuction> auctions_ = new RepeatedField<MarketAuction>();

  [DebuggerNonUserCode]
  public static MessageParser<GetMarketAuctionInfoResponse> Parser
  {
    get => GetMarketAuctionInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => MarketReflection.Descriptor.MessageTypes[32 /*0x20*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetMarketAuctionInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetMarketAuctionInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetMarketAuctionInfoResponse(GetMarketAuctionInfoResponse other)
    : this()
  {
    this.auctions_ = other.auctions_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetMarketAuctionInfoResponse Clone() => new GetMarketAuctionInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MarketAuction> Auctions => this.auctions_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetMarketAuctionInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetMarketAuctionInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.auctions_.Equals(other.auctions_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.auctions_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.auctions_.WriteTo(output, GetMarketAuctionInfoResponse._repeated_auctions_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.auctions_.CalculateSize(GetMarketAuctionInfoResponse._repeated_auctions_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetMarketAuctionInfoResponse other)
  {
    if (other == null)
      return;
    this.auctions_.Add((IEnumerable<MarketAuction>) other.auctions_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.auctions_.AddEntriesFrom(input, GetMarketAuctionInfoResponse._repeated_auctions_codec);
    }
  }
}
