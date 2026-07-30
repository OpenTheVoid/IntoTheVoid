// Decompiled with JetBrains decompiler
// Type: Protos.MarketBidPassPushResponse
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

public sealed class MarketBidPassPushResponse : 
  IMessage<MarketBidPassPushResponse>,
  IMessage,
  IEquatable<MarketBidPassPushResponse>,
  IDeepCloneable<MarketBidPassPushResponse>
{
  private static readonly MessageParser<MarketBidPassPushResponse> _parser = new MessageParser<MarketBidPassPushResponse>((Func<MarketBidPassPushResponse>) (() => new MarketBidPassPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionIDFieldNumber = 1;
  private long auctionID_;
  public const int CurrencyDataFieldNumber = 2;
  private static readonly FieldCodec<CurrencyEntity> _repeated_currencyData_codec = FieldCodec.ForMessage<CurrencyEntity>(18U, CurrencyEntity.Parser);
  private readonly RepeatedField<CurrencyEntity> currencyData_ = new RepeatedField<CurrencyEntity>();

  [DebuggerNonUserCode]
  public static MessageParser<MarketBidPassPushResponse> Parser
  {
    get => MarketBidPassPushResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[47];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketBidPassPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketBidPassPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public MarketBidPassPushResponse(MarketBidPassPushResponse other)
    : this()
  {
    this.auctionID_ = other.auctionID_;
    this.currencyData_ = other.currencyData_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketBidPassPushResponse Clone() => new MarketBidPassPushResponse(this);

  [DebuggerNonUserCode]
  public long AuctionID
  {
    get => this.auctionID_;
    set => this.auctionID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<CurrencyEntity> CurrencyData => this.currencyData_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketBidPassPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(MarketBidPassPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AuctionID == other.AuctionID && this.currencyData_.Equals(other.currencyData_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.AuctionID != 0L)
      num ^= this.AuctionID.GetHashCode();
    int hashCode = num ^ this.currencyData_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.AuctionID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.AuctionID);
    }
    this.currencyData_.WriteTo(output, MarketBidPassPushResponse._repeated_currencyData_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.AuctionID != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.AuctionID);
    int size = num + this.currencyData_.CalculateSize(MarketBidPassPushResponse._repeated_currencyData_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketBidPassPushResponse other)
  {
    if (other == null)
      return;
    if (other.AuctionID != 0L)
      this.AuctionID = other.AuctionID;
    this.currencyData_.Add((IEnumerable<CurrencyEntity>) other.currencyData_);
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
        case 8:
          this.AuctionID = input.ReadInt64();
          continue;
        case 18:
          this.currencyData_.AddEntriesFrom(input, MarketBidPassPushResponse._repeated_currencyData_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
