// Decompiled with JetBrains decompiler
// Type: Protos.LimitedShopBuyRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class LimitedShopBuyRequest : 
  IMessage<LimitedShopBuyRequest>,
  IMessage,
  IEquatable<LimitedShopBuyRequest>,
  IDeepCloneable<LimitedShopBuyRequest>
{
  private static readonly MessageParser<LimitedShopBuyRequest> _parser = new MessageParser<LimitedShopBuyRequest>((Func<LimitedShopBuyRequest>) (() => new LimitedShopBuyRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ProductIDFieldNumber = 1;
  private int productID_;
  public const int AmountFieldNumber = 2;
  private int amount_;

  [DebuggerNonUserCode]
  public static MessageParser<LimitedShopBuyRequest> Parser => LimitedShopBuyRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[42];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => LimitedShopBuyRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public LimitedShopBuyRequest()
  {
  }

  [DebuggerNonUserCode]
  public LimitedShopBuyRequest(LimitedShopBuyRequest other)
    : this()
  {
    this.productID_ = other.productID_;
    this.amount_ = other.amount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public LimitedShopBuyRequest Clone() => new LimitedShopBuyRequest(this);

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
  public override bool Equals(object other) => this.Equals(other as LimitedShopBuyRequest);

  [DebuggerNonUserCode]
  public bool Equals(LimitedShopBuyRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ProductID == other.ProductID && this.Amount == other.Amount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(LimitedShopBuyRequest other)
  {
    if (other == null)
      return;
    if (other.ProductID != 0)
      this.ProductID = other.ProductID;
    if (other.Amount != 0)
      this.Amount = other.Amount;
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
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
