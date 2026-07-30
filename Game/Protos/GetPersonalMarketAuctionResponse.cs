// Decompiled with JetBrains decompiler
// Type: Protos.GetPersonalMarketAuctionResponse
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

public sealed class GetPersonalMarketAuctionResponse : 
  IMessage<GetPersonalMarketAuctionResponse>,
  IMessage,
  IEquatable<GetPersonalMarketAuctionResponse>,
  IDeepCloneable<GetPersonalMarketAuctionResponse>
{
  private static readonly MessageParser<GetPersonalMarketAuctionResponse> _parser = new MessageParser<GetPersonalMarketAuctionResponse>((Func<GetPersonalMarketAuctionResponse>) (() => new GetPersonalMarketAuctionResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionsFieldNumber = 1;
  private static readonly FieldCodec<MarketAuction> _repeated_auctions_codec = FieldCodec.ForMessage<MarketAuction>(10U, MarketAuction.Parser);
  private readonly RepeatedField<MarketAuction> auctions_ = new RepeatedField<MarketAuction>();

  [DebuggerNonUserCode]
  public static MessageParser<GetPersonalMarketAuctionResponse> Parser
  {
    get => GetPersonalMarketAuctionResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[27];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetPersonalMarketAuctionResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketAuctionResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketAuctionResponse(GetPersonalMarketAuctionResponse other)
    : this()
  {
    this.auctions_ = other.auctions_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetPersonalMarketAuctionResponse Clone() => new GetPersonalMarketAuctionResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<MarketAuction> Auctions => this.auctions_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetPersonalMarketAuctionResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetPersonalMarketAuctionResponse other)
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
    this.auctions_.WriteTo(output, GetPersonalMarketAuctionResponse._repeated_auctions_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.auctions_.CalculateSize(GetPersonalMarketAuctionResponse._repeated_auctions_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetPersonalMarketAuctionResponse other)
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
        this.auctions_.AddEntriesFrom(input, GetPersonalMarketAuctionResponse._repeated_auctions_codec);
    }
  }
}
