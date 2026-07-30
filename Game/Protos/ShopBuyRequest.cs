// Decompiled with JetBrains decompiler
// Type: Protos.ShopBuyRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ShopBuyRequest : 
  IMessage<ShopBuyRequest>,
  IMessage,
  IEquatable<ShopBuyRequest>,
  IDeepCloneable<ShopBuyRequest>
{
  private static readonly MessageParser<ShopBuyRequest> _parser = new MessageParser<ShopBuyRequest>((Func<ShopBuyRequest>) (() => new ShopBuyRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ProductIDFieldNumber = 1;
  private int productID_;
  public const int AmountFieldNumber = 2;
  private int amount_;
  public const int DiscountFieldNumber = 3;
  private int discount_;

  [DebuggerNonUserCode]
  public static MessageParser<ShopBuyRequest> Parser => ShopBuyRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[31 /*0x1F*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShopBuyRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShopBuyRequest()
  {
  }

  [DebuggerNonUserCode]
  public ShopBuyRequest(ShopBuyRequest other)
    : this()
  {
    this.productID_ = other.productID_;
    this.amount_ = other.amount_;
    this.discount_ = other.discount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShopBuyRequest Clone() => new ShopBuyRequest(this);

  [DebuggerNonUserCode]
  public int ProductID
  {
    get => this.productID_;
    set => this.productID_ = value;
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public int Discount
  {
    get => this.discount_;
    set => this.discount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShopBuyRequest);

  [DebuggerNonUserCode]
  public bool Equals(ShopBuyRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ProductID == other.ProductID && this.Amount == other.Amount && this.Discount == other.Discount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.ProductID != 0)
    {
      int num2 = hashCode1;
      num1 = this.ProductID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Amount != 0)
    {
      int num3 = hashCode1;
      num1 = this.Amount;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Discount != 0)
    {
      int num4 = hashCode1;
      num1 = this.Discount;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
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
    if (this.ProductID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ProductID);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Amount);
    }
    if (this.Discount != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Discount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ProductID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ProductID);
    if (this.Amount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this.Discount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Discount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShopBuyRequest other)
  {
    if (other == null)
      return;
    if (other.ProductID != 0)
      this.ProductID = other.ProductID;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    if (other.Discount != 0)
      this.Discount = other.Discount;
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
          this.ProductID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Amount = input.ReadInt32();
          continue;
        case 24:
          this.Discount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
