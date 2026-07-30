// Decompiled with JetBrains decompiler
// Type: Protos.MarketAuctionAttentionListResponse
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

public sealed class MarketAuctionAttentionListResponse : 
  IMessage<MarketAuctionAttentionListResponse>,
  IMessage,
  IEquatable<MarketAuctionAttentionListResponse>,
  IDeepCloneable<MarketAuctionAttentionListResponse>
{
  private static readonly MessageParser<MarketAuctionAttentionListResponse> _parser = new MessageParser<MarketAuctionAttentionListResponse>((Func<MarketAuctionAttentionListResponse>) (() => new MarketAuctionAttentionListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionIDsFieldNumber = 1;
  private static readonly FieldCodec<long> _repeated_auctionIDs_codec = FieldCodec.ForInt64(10U);
  private readonly RepeatedField<long> auctionIDs_ = new RepeatedField<long>();

  [DebuggerNonUserCode]
  public static MessageParser<MarketAuctionAttentionListResponse> Parser
  {
    get => MarketAuctionAttentionListResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[55];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketAuctionAttentionListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketAuctionAttentionListResponse()
  {
  }

  [DebuggerNonUserCode]
  public MarketAuctionAttentionListResponse(MarketAuctionAttentionListResponse other)
    : this()
  {
    this.auctionIDs_ = other.auctionIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketAuctionAttentionListResponse Clone() => new MarketAuctionAttentionListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<long> AuctionIDs => this.auctionIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as MarketAuctionAttentionListResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(MarketAuctionAttentionListResponse other)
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
    this.auctionIDs_.WriteTo(output, MarketAuctionAttentionListResponse._repeated_auctionIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.auctionIDs_.CalculateSize(MarketAuctionAttentionListResponse._repeated_auctionIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketAuctionAttentionListResponse other)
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
        this.auctionIDs_.AddEntriesFrom(input, MarketAuctionAttentionListResponse._repeated_auctionIDs_codec);
    }
  }
}
