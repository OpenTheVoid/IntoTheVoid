// Decompiled with JetBrains decompiler
// Type: Protos.CheatWildOfferResponse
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

public sealed class CheatWildOfferResponse : 
  IMessage<CheatWildOfferResponse>,
  IMessage,
  IEquatable<CheatWildOfferResponse>,
  IDeepCloneable<CheatWildOfferResponse>
{
  private static readonly MessageParser<CheatWildOfferResponse> _parser = new MessageParser<CheatWildOfferResponse>((Func<CheatWildOfferResponse>) (() => new CheatWildOfferResponse()));
  private UnknownFieldSet _unknownFields;
  public const int OfferFieldNumber = 1;
  private static readonly FieldCodec<WildOfferProduct> _repeated_offer_codec = FieldCodec.ForMessage<WildOfferProduct>(10U, WildOfferProduct.Parser);
  private readonly RepeatedField<WildOfferProduct> offer_ = new RepeatedField<WildOfferProduct>();
  public const int DiscountFieldNumber = 2;
  private int discount_;
  public const int FinishTimestampFieldNumber = 3;
  private long finishTimestamp_;
  public const int PushedFieldNumber = 4;
  private bool pushed_;
  public const int PurchasedFieldNumber = 5;
  private bool purchased_;

  [DebuggerNonUserCode]
  public static MessageParser<CheatWildOfferResponse> Parser => CheatWildOfferResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CheatReflection.Descriptor.MessageTypes[29];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CheatWildOfferResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CheatWildOfferResponse()
  {
  }

  [DebuggerNonUserCode]
  public CheatWildOfferResponse(CheatWildOfferResponse other)
    : this()
  {
    this.offer_ = other.offer_.Clone();
    this.discount_ = other.discount_;
    this.finishTimestamp_ = other.finishTimestamp_;
    this.pushed_ = other.pushed_;
    this.purchased_ = other.purchased_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CheatWildOfferResponse Clone() => new CheatWildOfferResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<WildOfferProduct> Offer => this.offer_;

  [DebuggerNonUserCode]
  public int Discount
  {
    get => this.discount_;
    set => this.discount_ = value;
  }

  [DebuggerNonUserCode]
  public long FinishTimestamp
  {
    get => this.finishTimestamp_;
    set => this.finishTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public bool Pushed
  {
    get => this.pushed_;
    set => this.pushed_ = value;
  }

  [DebuggerNonUserCode]
  public bool Purchased
  {
    get => this.purchased_;
    set => this.purchased_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CheatWildOfferResponse);

  [DebuggerNonUserCode]
  public bool Equals(CheatWildOfferResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.offer_.Equals(other.offer_) && this.Discount == other.Discount && this.FinishTimestamp == other.FinishTimestamp && this.Pushed == other.Pushed && this.Purchased == other.Purchased && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.offer_.GetHashCode();
    if (this.Discount != 0)
      hashCode ^= this.Discount.GetHashCode();
    if (this.FinishTimestamp != 0L)
      hashCode ^= this.FinishTimestamp.GetHashCode();
    if (this.Pushed)
      hashCode ^= this.Pushed.GetHashCode();
    if (this.Purchased)
      hashCode ^= this.Purchased.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.offer_.WriteTo(output, CheatWildOfferResponse._repeated_offer_codec);
    if (this.Discount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Discount);
    }
    if (this.FinishTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.FinishTimestamp);
    }
    if (this.Pushed)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteBool(this.Pushed);
    }
    if (this.Purchased)
    {
      output.WriteRawTag((byte) 40);
      output.WriteBool(this.Purchased);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.offer_.CalculateSize(CheatWildOfferResponse._repeated_offer_codec);
    if (this.Discount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Discount);
    if (this.FinishTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.FinishTimestamp);
    if (this.Pushed)
      size += 2;
    if (this.Purchased)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CheatWildOfferResponse other)
  {
    if (other == null)
      return;
    this.offer_.Add((IEnumerable<WildOfferProduct>) other.offer_);
    if (other.Discount != 0)
      this.Discount = other.Discount;
    if (other.FinishTimestamp != 0L)
      this.FinishTimestamp = other.FinishTimestamp;
    if (other.Pushed)
      this.Pushed = other.Pushed;
    if (other.Purchased)
      this.Purchased = other.Purchased;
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
          this.offer_.AddEntriesFrom(input, CheatWildOfferResponse._repeated_offer_codec);
          continue;
        case 16 /*0x10*/:
          this.Discount = input.ReadInt32();
          continue;
        case 24:
          this.FinishTimestamp = input.ReadInt64();
          continue;
        case 32 /*0x20*/:
          this.Pushed = input.ReadBool();
          continue;
        case 40:
          this.Purchased = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
