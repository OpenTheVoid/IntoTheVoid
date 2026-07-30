// Decompiled with JetBrains decompiler
// Type: Protos.MarketOrderWithSliceInfo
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

public sealed class MarketOrderWithSliceInfo : 
  IMessage<MarketOrderWithSliceInfo>,
  IMessage,
  IEquatable<MarketOrderWithSliceInfo>,
  IDeepCloneable<MarketOrderWithSliceInfo>
{
  private static readonly MessageParser<MarketOrderWithSliceInfo> _parser = new MessageParser<MarketOrderWithSliceInfo>((Func<MarketOrderWithSliceInfo>) (() => new MarketOrderWithSliceInfo()));
  private UnknownFieldSet _unknownFields;
  public const int OrderFieldNumber = 1;
  private MarketOrder order_;
  public const int EggIDFieldNumber = 2;
  private int eggID_;
  public const int PetIDFieldNumber = 3;
  private int petID_;
  public const int GeneFieldNumber = 4;
  private static readonly FieldCodec<int> _repeated_gene_codec = FieldCodec.ForInt32(34U);
  private readonly RepeatedField<int> gene_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<MarketOrderWithSliceInfo> Parser => MarketOrderWithSliceInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MarketOrderWithSliceInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public MarketOrderWithSliceInfo()
  {
  }

  [DebuggerNonUserCode]
  public MarketOrderWithSliceInfo(MarketOrderWithSliceInfo other)
    : this()
  {
    this.order_ = other.order_ != null ? other.order_.Clone() : (MarketOrder) null;
    this.eggID_ = other.eggID_;
    this.petID_ = other.petID_;
    this.gene_ = other.gene_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MarketOrderWithSliceInfo Clone() => new MarketOrderWithSliceInfo(this);

  [DebuggerNonUserCode]
  public MarketOrder Order
  {
    get => this.order_;
    set => this.order_ = value;
  }

  [DebuggerNonUserCode]
  public int EggID
  {
    get => this.eggID_;
    set => this.eggID_ = value;
  }

  [DebuggerNonUserCode]
  public int PetID
  {
    get => this.petID_;
    set => this.petID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> Gene => this.gene_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MarketOrderWithSliceInfo);

  [DebuggerNonUserCode]
  public bool Equals(MarketOrderWithSliceInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Order, (object) other.Order) && this.EggID == other.EggID && this.PetID == other.PetID && this.gene_.Equals(other.gene_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    if (this.order_ != null)
      num1 ^= this.Order.GetHashCode();
    int num2;
    if (this.EggID != 0)
    {
      int num3 = num1;
      num2 = this.EggID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.PetID != 0)
    {
      int num4 = num1;
      num2 = this.PetID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.gene_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.order_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Order);
    }
    if (this.EggID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EggID);
    }
    if (this.PetID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.PetID);
    }
    this.gene_.WriteTo(output, MarketOrderWithSliceInfo._repeated_gene_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.order_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Order);
    if (this.EggID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EggID);
    if (this.PetID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.PetID);
    int size = num + this.gene_.CalculateSize(MarketOrderWithSliceInfo._repeated_gene_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MarketOrderWithSliceInfo other)
  {
    if (other == null)
      return;
    if (other.order_ != null)
    {
      if (this.order_ == null)
        this.Order = new MarketOrder();
      this.Order.MergeFrom(other.Order);
    }
    if (other.EggID != 0)
      this.EggID = other.EggID;
    if (other.PetID != 0)
      this.PetID = other.PetID;
    this.gene_.Add((IEnumerable<int>) other.gene_);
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
          if (this.order_ == null)
            this.Order = new MarketOrder();
          input.ReadMessage((IMessage) this.Order);
          continue;
        case 16 /*0x10*/:
          this.EggID = input.ReadInt32();
          continue;
        case 24:
          this.PetID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
        case 34:
          this.gene_.AddEntriesFrom(input, MarketOrderWithSliceInfo._repeated_gene_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
