// Decompiled with JetBrains decompiler
// Type: Protos.MarketOrder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class MarketOrder : 
  IMessage<MarketOrder>,
  IMessage,
  IEquatable<MarketOrder>,
  IDeepCloneable<MarketOrder>
{
  private static readonly MessageParser<MarketOrder> _parser = new MessageParser<MarketOrder>((Func<MarketOrder>) (() => new MarketOrder()));
  private UnknownFieldSet _unknownFields;
  public const int IDFieldNumber = 1;
  private long iD_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int TotalPriceFieldNumber = 3;
  private int totalPrice_;
  public const int AmountFieldNumber = 4;
  private int amount_;
  public const int DealAtFieldNumber = 5;
  private long dealAt_;
  public const int RemainFieldNumber = 6;
  private int remain_;
  public const int RankFieldNumber = 7;
  private int rank_;

  [DebuggerNonUserCode]
  public static MessageParser<MarketOrder> Parser => MarketOrder._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketOrder.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketOrder()
  {
  }

  [DebuggerNonUserCode]
  public MarketOrder(MarketOrder other)
    : this()
  {
    this.iD_ = other.iD_;
    this.itemID_ = other.itemID_;
    this.totalPrice_ = other.totalPrice_;
    this.amount_ = other.amount_;
    this.dealAt_ = other.dealAt_;
    this.remain_ = other.remain_;
    this.rank_ = other.rank_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketOrder Clone() => new MarketOrder(this);

  [DebuggerNonUserCode]
  public long ID
  {
    get => this.iD_;
    set => this.iD_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int TotalPrice
  {
    get => this.totalPrice_;
    set => this.totalPrice_ = value;
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public long DealAt
  {
    get => this.dealAt_;
    set => this.dealAt_ = value;
  }

  [DebuggerNonUserCode]
  public int Remain
  {
    get => this.remain_;
    set => this.remain_ = value;
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketOrder);

  [DebuggerNonUserCode]
  public bool Equals(MarketOrder other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ID == other.ID && this.ItemID == other.ItemID && this.TotalPrice == other.TotalPrice && this.Amount == other.Amount && this.DealAt == other.DealAt && this.Remain == other.Remain && this.Rank == other.Rank && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    long num1;
    if (this.ID != 0L)
    {
      int num2 = hashCode1;
      num1 = this.ID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    int num3;
    if (this.ItemID != 0)
    {
      int num4 = hashCode1;
      num3 = this.ItemID;
      int hashCode3 = num3.GetHashCode();
      hashCode1 = num4 ^ hashCode3;
    }
    if (this.TotalPrice != 0)
    {
      int num5 = hashCode1;
      num3 = this.TotalPrice;
      int hashCode4 = num3.GetHashCode();
      hashCode1 = num5 ^ hashCode4;
    }
    if (this.Amount != 0)
    {
      int num6 = hashCode1;
      num3 = this.Amount;
      int hashCode5 = num3.GetHashCode();
      hashCode1 = num6 ^ hashCode5;
    }
    if (this.DealAt != 0L)
    {
      int num7 = hashCode1;
      num1 = this.DealAt;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num7 ^ hashCode6;
    }
    if (this.Remain != 0)
    {
      int num8 = hashCode1;
      num3 = this.Remain;
      int hashCode7 = num3.GetHashCode();
      hashCode1 = num8 ^ hashCode7;
    }
    if (this.Rank != 0)
    {
      int num9 = hashCode1;
      num3 = this.Rank;
      int hashCode8 = num3.GetHashCode();
      hashCode1 = num9 ^ hashCode8;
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
    if (this.ID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.ID);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
    }
    if (this.TotalPrice != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.TotalPrice);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Amount);
    }
    if (this.DealAt != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.DealAt);
    }
    if (this.Remain != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.Remain);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.Rank);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.ID);
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.TotalPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.TotalPrice);
    if (this.Amount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this.DealAt != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.DealAt);
    if (this.Remain != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Remain);
    if (this.Rank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketOrder other)
  {
    if (other == null)
      return;
    if (other.ID != 0L)
      this.ID = other.ID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.TotalPrice != 0)
      this.TotalPrice = other.TotalPrice;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    if (other.DealAt != 0L)
      this.DealAt = other.DealAt;
    if (other.Remain != 0)
      this.Remain = other.Remain;
    if (other.Rank != 0)
      this.Rank = other.Rank;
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
          this.ID = input.ReadInt64();
          continue;
        case 16 /*0x10*/:
          this.ItemID = input.ReadInt32();
          continue;
        case 24:
          this.TotalPrice = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Amount = input.ReadInt32();
          continue;
        case 40:
          this.DealAt = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
          this.Remain = input.ReadInt32();
          continue;
        case 56:
          this.Rank = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
