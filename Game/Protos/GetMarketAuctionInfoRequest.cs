// Decompiled with JetBrains decompiler
// Type: Protos.GetMarketAuctionInfoRequest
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

public sealed class GetMarketAuctionInfoRequest : 
  IMessage<GetMarketAuctionInfoRequest>,
  IMessage,
  IEquatable<GetMarketAuctionInfoRequest>,
  IDeepCloneable<GetMarketAuctionInfoRequest>
{
  private static readonly MessageParser<GetMarketAuctionInfoRequest> _parser = new MessageParser<GetMarketAuctionInfoRequest>((Func<GetMarketAuctionInfoRequest>) (() => new GetMarketAuctionInfoRequest()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionIDsFieldNumber = 1;
  private static readonly FieldCodec<long> _repeated_auctionIDs_codec = FieldCodec.ForInt64(10U);
  private readonly RepeatedField<long> auctionIDs_ = new RepeatedField<long>();

  [DebuggerNonUserCode]
  public static MessageParser<GetMarketAuctionInfoRequest> Parser
  {
    get => GetMarketAuctionInfoRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => MarketReflection.Descriptor.MessageTypes[31 /*0x1F*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetMarketAuctionInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetMarketAuctionInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetMarketAuctionInfoRequest(GetMarketAuctionInfoRequest other)
    : this()
  {
    this.auctionIDs_ = other.auctionIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetMarketAuctionInfoRequest Clone() => new GetMarketAuctionInfoRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<long> AuctionIDs => this.auctionIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetMarketAuctionInfoRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetMarketAuctionInfoRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.auctionIDs_.Equals(other.auctionIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.auctionIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.auctionIDs_.WriteTo(output, GetMarketAuctionInfoRequest._repeated_auctionIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.auctionIDs_.CalculateSize(GetMarketAuctionInfoRequest._repeated_auctionIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetMarketAuctionInfoRequest other)
  {
    if (other == null)
      return;
    this.auctionIDs_.Add((IEnumerable<long>) other.auctionIDs_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U && num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.auctionIDs_.AddEntriesFrom(input, GetMarketAuctionInfoRequest._repeated_auctionIDs_codec);
    }
  }
}
