// Decompiled with JetBrains decompiler
// Type: Protos.ShopBuyMultipleRequest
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

public sealed class ShopBuyMultipleRequest : 
  IMessage<ShopBuyMultipleRequest>,
  IMessage,
  IEquatable<ShopBuyMultipleRequest>,
  IDeepCloneable<ShopBuyMultipleRequest>
{
  private static readonly MessageParser<ShopBuyMultipleRequest> _parser = new MessageParser<ShopBuyMultipleRequest>((Func<ShopBuyMultipleRequest>) (() => new ShopBuyMultipleRequest()));
  private UnknownFieldSet _unknownFields;
  public const int BuyProductsFieldNumber = 1;
  private static readonly FieldCodec<ProductBuyInfo> _repeated_buyProducts_codec = FieldCodec.ForMessage<ProductBuyInfo>(10U, ProductBuyInfo.Parser);
  private readonly RepeatedField<ProductBuyInfo> buyProducts_ = new RepeatedField<ProductBuyInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<ShopBuyMultipleRequest> Parser => ShopBuyMultipleRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[45];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShopBuyMultipleRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShopBuyMultipleRequest()
  {
  }

  [DebuggerNonUserCode]
  public ShopBuyMultipleRequest(ShopBuyMultipleRequest other)
    : this()
  {
    this.buyProducts_ = other.buyProducts_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShopBuyMultipleRequest Clone() => new ShopBuyMultipleRequest(this);

  [DebuggerNonUserCode]
  public RepeatedField<ProductBuyInfo> BuyProducts => this.buyProducts_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShopBuyMultipleRequest);

  [DebuggerNonUserCode]
  public bool Equals(ShopBuyMultipleRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.buyProducts_.Equals(other.buyProducts_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.buyProducts_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.buyProducts_.WriteTo(output, ShopBuyMultipleRequest._repeated_buyProducts_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.buyProducts_.CalculateSize(ShopBuyMultipleRequest._repeated_buyProducts_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShopBuyMultipleRequest other)
  {
    if (other == null)
      return;
    this.buyProducts_.Add((IEnumerable<ProductBuyInfo>) other.buyProducts_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.buyProducts_.AddEntriesFrom(input, ShopBuyMultipleRequest._repeated_buyProducts_codec);
    }
  }
}
