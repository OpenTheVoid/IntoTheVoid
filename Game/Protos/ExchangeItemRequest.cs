// Decompiled with JetBrains decompiler
// Type: Protos.ExchangeItemRequest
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

public sealed class ExchangeItemRequest : 
  IMessage<ExchangeItemRequest>,
  IMessage,
  IEquatable<ExchangeItemRequest>,
  IDeepCloneable<ExchangeItemRequest>
{
  private static readonly MessageParser<ExchangeItemRequest> _parser = new MessageParser<ExchangeItemRequest>((Func<ExchangeItemRequest>) (() => new ExchangeItemRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ItemListFieldNumber = 1;
  private static readonly FieldCodec<BackPackItem> _repeated_itemList_codec = FieldCodec.ForMessage<BackPackItem>(10U, BackPackItem.Parser);
  private readonly RepeatedField<BackPackItem> itemList_ = new RepeatedField<BackPackItem>();
  public const int ShopTypeFieldNumber = 2;
  private ShopType shopType_;

  [DebuggerNonUserCode]
  public static MessageParser<ExchangeItemRequest> Parser => ExchangeItemRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[204];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ExchangeItemRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ExchangeItemRequest()
  {
  }

  [DebuggerNonUserCode]
  public ExchangeItemRequest(ExchangeItemRequest other)
    : this()
  {
    this.itemList_ = other.itemList_.Clone();
    this.shopType_ = other.shopType_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ExchangeItemRequest Clone() => new ExchangeItemRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<BackPackItem> ItemList => this.itemList_;

  [DebuggerNonUserCode]
  public ShopType ShopType
  {
    get => this.shopType_;
    set => this.shopType_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ExchangeItemRequest);

  [DebuggerNonUserCode]
  public bool Equals(ExchangeItemRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.itemList_.Equals(other.itemList_) && this.ShopType == other.ShopType && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.itemList_.GetHashCode();
    if (this.ShopType != ShopType.ShopStorage)
      hashCode ^= this.ShopType.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.itemList_.WriteTo(output, ExchangeItemRequest._repeated_itemList_codec);
    if (this.ShopType != ShopType.ShopStorage)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.ShopType);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.itemList_.CalculateSize(ExchangeItemRequest._repeated_itemList_codec);
    if (this.ShopType != ShopType.ShopStorage)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.ShopType);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ExchangeItemRequest other)
  {
    if (other == null)
      return;
    this.itemList_.Add((IEnumerable<BackPackItem>) other.itemList_);
    if (other.ShopType != ShopType.ShopStorage)
      this.ShopType = other.ShopType;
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
          this.itemList_.AddEntriesFrom(input, ExchangeItemRequest._repeated_itemList_codec);
          continue;
        case 16 /*0x10*/:
          this.ShopType = (ShopType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
