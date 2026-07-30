// Decompiled with JetBrains decompiler
// Type: Protos.PriceLadder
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

public sealed class PriceLadder : 
  IMessage<PriceLadder>,
  IMessage,
  IEquatable<PriceLadder>,
  IDeepCloneable<PriceLadder>
{
  private static readonly MessageParser<PriceLadder> _parser = new MessageParser<PriceLadder>((Func<PriceLadder>) (() => new PriceLadder()));
  private UnknownFieldSet _unknownFields;
  public const int PriceStepsFieldNumber = 1;
  private static readonly FieldCodec<PriceStep> _repeated_priceSteps_codec = FieldCodec.ForMessage<PriceStep>(10U, PriceStep.Parser);
  private readonly RepeatedField<PriceStep> priceSteps_ = new RepeatedField<PriceStep>();
  public const int ClosingPriceFieldNumber = 2;
  private int closingPrice_;
  public const int LimitDownPriceFieldNumber = 3;
  private int limitDownPrice_;
  public const int LimitUpPriceFieldNumber = 4;
  private int limitUpPrice_;
  public const int RankFieldNumber = 5;
  private int rank_;

  [DebuggerNonUserCode]
  public static MessageParser<PriceLadder> Parser => PriceLadder._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => MarketReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PriceLadder.Descriptor;
  }

  [DebuggerNonUserCode]
  public PriceLadder()
  {
  }

  [DebuggerNonUserCode]
  public PriceLadder(PriceLadder other)
    : this()
  {
    this.priceSteps_ = other.priceSteps_.Clone();
    this.closingPrice_ = other.closingPrice_;
    this.limitDownPrice_ = other.limitDownPrice_;
    this.limitUpPrice_ = other.limitUpPrice_;
    this.rank_ = other.rank_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PriceLadder Clone() => new PriceLadder(this);

  [DebuggerNonUserCode]
  public RepeatedField<PriceStep> PriceSteps => this.priceSteps_;

  [DebuggerNonUserCode]
  public int ClosingPrice
  {
    get => this.closingPrice_;
    set => this.closingPrice_ = value;
  }

  [DebuggerNonUserCode]
  public int LimitDownPrice
  {
    get => this.limitDownPrice_;
    set => this.limitDownPrice_ = value;
  }

  [DebuggerNonUserCode]
  public int LimitUpPrice
  {
    get => this.limitUpPrice_;
    set => this.limitUpPrice_ = value;
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PriceLadder);

  [DebuggerNonUserCode]
  public bool Equals(PriceLadder other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.priceSteps_.Equals(other.priceSteps_) && this.ClosingPrice == other.ClosingPrice && this.LimitDownPrice == other.LimitDownPrice && this.LimitUpPrice == other.LimitUpPrice && this.Rank == other.Rank && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.priceSteps_.GetHashCode();
    if (this.ClosingPrice != 0)
      hashCode ^= this.ClosingPrice.GetHashCode();
    if (this.LimitDownPrice != 0)
      hashCode ^= this.LimitDownPrice.GetHashCode();
    if (this.LimitUpPrice != 0)
      hashCode ^= this.LimitUpPrice.GetHashCode();
    if (this.Rank != 0)
      hashCode ^= this.Rank.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.priceSteps_.WriteTo(output, PriceLadder._repeated_priceSteps_codec);
    if (this.ClosingPrice != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ClosingPrice);
    }
    if (this.LimitDownPrice != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.LimitDownPrice);
    }
    if (this.LimitUpPrice != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.LimitUpPrice);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Rank);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.priceSteps_.CalculateSize(PriceLadder._repeated_priceSteps_codec);
    if (this.ClosingPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ClosingPrice);
    if (this.LimitDownPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LimitDownPrice);
    if (this.LimitUpPrice != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LimitUpPrice);
    if (this.Rank != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PriceLadder other)
  {
    if (other == null)
      return;
    this.priceSteps_.Add((IEnumerable<PriceStep>) other.priceSteps_);
    if (other.ClosingPrice != 0)
      this.ClosingPrice = other.ClosingPrice;
    if (other.LimitDownPrice != 0)
      this.LimitDownPrice = other.LimitDownPrice;
    if (other.LimitUpPrice != 0)
      this.LimitUpPrice = other.LimitUpPrice;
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
        case 10:
          this.priceSteps_.AddEntriesFrom(input, PriceLadder._repeated_priceSteps_codec);
          continue;
        case 16 /*0x10*/:
          this.ClosingPrice = input.ReadInt32();
          continue;
        case 24:
          this.LimitDownPrice = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.LimitUpPrice = input.ReadInt32();
          continue;
        case 40:
          this.Rank = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
