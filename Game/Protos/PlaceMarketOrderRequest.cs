// Decompiled with JetBrains decompiler
// Type: Protos.PlaceMarketOrderRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PlaceMarketOrderRequest : 
  IMessage<PlaceMarketOrderRequest>,
  IMessage,
  IEquatable<PlaceMarketOrderRequest>,
  IDeepCloneable<PlaceMarketOrderRequest>
{
  private static readonly MessageParser<PlaceMarketOrderRequest> _parser = new MessageParser<PlaceMarketOrderRequest>((Func<PlaceMarketOrderRequest>) (() => new PlaceMarketOrderRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;
  public const int UnitPriceFieldNumber = 2;
  private int unitPrice_;
  public const int AmountFieldNumber = 3;
  private int amount_;
  public const int SeqIDFieldNumber = 4;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<PlaceMarketOrderRequest> Parser => PlaceMarketOrderRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[8];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlaceMarketOrderRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlaceMarketOrderRequest()
  {
  }

  [DebuggerNonUserCode]
  public PlaceMarketOrderRequest(PlaceMarketOrderRequest other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this.unitPrice_ = other.unitPrice_;
    this.amount_ = other.amount_;
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlaceMarketOrderRequest Clone() => new PlaceMarketOrderRequest(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int UnitPrice
  {
    get => this.unitPrice_;
    set => this.unitPrice_ = value;
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlaceMarketOrderRequest);

  [DebuggerNonUserCode]
  public bool Equals(PlaceMarketOrderRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && this.UnitPrice == other.UnitPrice && this.Amount == other.Amount && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ItemID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ItemID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.UnitPrice != 0)
    {
      int num3 = hashCode1;
      num1 = this.UnitPrice;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Amount != 0)
    {
      int num4 = hashCode1;
      num1 = this.Amount;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.SeqID != 0)
    {
      int num5 = hashCode1;
      num1 = this.SeqID;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    if (this.UnitPrice != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.UnitPrice);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Amount);
    }
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.UnitPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.UnitPrice);
    if (this.Amount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlaceMarketOrderRequest other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.UnitPrice != 0)
      this.UnitPrice = other.UnitPrice;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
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
          this.ItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.UnitPrice = input.ReadInt32();
          continue;
        case 24:
          this.Amount = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.SeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
