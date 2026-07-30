// Decompiled with JetBrains decompiler
// Type: Protos.MarketAuctionUpdatePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MarketAuctionUpdatePush : 
  IMessage<MarketAuctionUpdatePush>,
  IMessage,
  IEquatable<MarketAuctionUpdatePush>,
  IDeepCloneable<MarketAuctionUpdatePush>
{
  private static readonly MessageParser<MarketAuctionUpdatePush> _parser = new MessageParser<MarketAuctionUpdatePush>((Func<MarketAuctionUpdatePush>) (() => new MarketAuctionUpdatePush()));
  private UnknownFieldSet _unknownFields;
  public const int AuctionIDFieldNumber = 1;
  private long auctionID_;
  public const int StatusFieldNumber = 2;
  private AuctionStatus status_;
  public const int TopPriceFieldNumber = 3;
  private int topPrice_;
  public const int FinishedAtFieldNumber = 4;
  private long finishedAt_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketAuctionUpdatePush> Parser => MarketAuctionUpdatePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[39];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketAuctionUpdatePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketAuctionUpdatePush()
  {
  }

  [DebuggerNonUserCode]
  public MarketAuctionUpdatePush(MarketAuctionUpdatePush other)
    : this()
  {
    this.auctionID_ = other.auctionID_;
    this.status_ = other.status_;
    this.topPrice_ = other.topPrice_;
    this.finishedAt_ = other.finishedAt_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketAuctionUpdatePush Clone() => new MarketAuctionUpdatePush(this);

  [DebuggerNonUserCode]
  public long AuctionID
  {
    get => this.auctionID_;
    set => this.auctionID_ = value;
  }

  [DebuggerNonUserCode]
  public AuctionStatus Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public int TopPrice
  {
    get => this.topPrice_;
    set => this.topPrice_ = value;
  }

  [DebuggerNonUserCode]
  public long FinishedAt
  {
    get => this.finishedAt_;
    set => this.finishedAt_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketAuctionUpdatePush);

  [DebuggerNonUserCode]
  public bool Equals(MarketAuctionUpdatePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AuctionID == other.AuctionID && this.Status == other.Status && this.TopPrice == other.TopPrice && this.FinishedAt == other.FinishedAt && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    long num1;
    if (this.AuctionID != 0L)
    {
      int num2 = hashCode1;
      num1 = this.AuctionID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Status != AuctionStatus.Invalid)
      hashCode1 ^= this.Status.GetHashCode();
    if (this.TopPrice != 0)
      hashCode1 ^= this.TopPrice.GetHashCode();
    if (this.FinishedAt != 0L)
    {
      int num3 = hashCode1;
      num1 = this.FinishedAt;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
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
    if (this.Status != AuctionStatus.Invalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Status);
    }
    if (this.TopPrice != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.TopPrice);
    }
    if (this.FinishedAt != 0L)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt64(this.FinishedAt);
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
    if (this.Status != AuctionStatus.Invalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Status);
    if (this.TopPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TopPrice);
    if (this.FinishedAt != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.FinishedAt);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketAuctionUpdatePush other)
  {
    if (other == null)
      return;
    if (other.AuctionID != 0L)
      this.AuctionID = other.AuctionID;
    if (other.Status != AuctionStatus.Invalid)
      this.Status = other.Status;
    if (other.TopPrice != 0)
      this.TopPrice = other.TopPrice;
    if (other.FinishedAt != 0L)
      this.FinishedAt = other.FinishedAt;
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
          this.Status = (AuctionStatus) input.ReadEnum();
          continue;
        case 24:
          this.TopPrice = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.FinishedAt = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
