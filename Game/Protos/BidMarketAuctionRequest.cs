// Decompiled with JetBrains decompiler
// Type: Protos.BidMarketAuctionRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class BidMarketAuctionRequest : 
  IMessage<BidMarketAuctionRequest>,
  IMessage,
  IEquatable<BidMarketAuctionRequest>,
  IDeepCloneable<BidMarketAuctionRequest>
{
  private static readonly MessageParser<BidMarketAuctionRequest> _parser = new MessageParser<BidMarketAuctionRequest>((Func<BidMarketAuctionRequest>) (() => new BidMarketAuctionRequest()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionIDFieldNumber = 1;
  private long auctionID_;
  public const int BidPriceFieldNumber = 2;
  private int bidPrice_;

  [DebuggerNonUserCode]
  public static MessageParser<BidMarketAuctionRequest> Parser => BidMarketAuctionRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[24];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => BidMarketAuctionRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public BidMarketAuctionRequest()
  {
  }

  [DebuggerNonUserCode]
  public BidMarketAuctionRequest(BidMarketAuctionRequest other)
    : this()
  {
    this.auctionID_ = other.auctionID_;
    this.bidPrice_ = other.bidPrice_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public BidMarketAuctionRequest Clone() => new BidMarketAuctionRequest(this);

  [DebuggerNonUserCode]
  public long AuctionID
  {
    get => this.auctionID_;
    set => this.auctionID_ = value;
  }

  [DebuggerNonUserCode]
  public int BidPrice
  {
    get => this.bidPrice_;
    set => this.bidPrice_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as BidMarketAuctionRequest);

  [DebuggerNonUserCode]
  public bool Equals(BidMarketAuctionRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AuctionID == other.AuctionID && this.BidPrice == other.BidPrice && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.AuctionID != 0L)
      hashCode ^= this.AuctionID.GetHashCode();
    if (this.BidPrice != 0)
      hashCode ^= this.BidPrice.GetHashCode();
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
    if (this.BidPrice != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.BidPrice);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.AuctionID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.AuctionID);
    if (this.BidPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BidPrice);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(BidMarketAuctionRequest other)
  {
    if (other == null)
      return;
    if (other.AuctionID != 0L)
      this.AuctionID = other.AuctionID;
    if (other.BidPrice != 0)
      this.BidPrice = other.BidPrice;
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
        case 16 /*0x10*/:
          this.BidPrice = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
