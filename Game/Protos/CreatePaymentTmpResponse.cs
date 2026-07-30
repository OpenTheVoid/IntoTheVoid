// Decompiled with JetBrains decompiler
// Type: Protos.CreatePaymentTmpResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CreatePaymentTmpResponse : 
  IMessage<CreatePaymentTmpResponse>,
  IMessage,
  IEquatable<CreatePaymentTmpResponse>,
  IDeepCloneable<CreatePaymentTmpResponse>
{
  private static readonly MessageParser<CreatePaymentTmpResponse> _parser = new MessageParser<CreatePaymentTmpResponse>((Func<CreatePaymentTmpResponse>) (() => new CreatePaymentTmpResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ShopItemIDFieldNumber = 1;
  private int shopItemID_;
  public const int ChannelFieldNumber = 2;
  private PaymentChannel channel_;

  [DebuggerNonUserCode]
  public static MessageParser<CreatePaymentTmpResponse> Parser => CreatePaymentTmpResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CreatePaymentTmpResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CreatePaymentTmpResponse()
  {
  }

  [DebuggerNonUserCode]
  public CreatePaymentTmpResponse(CreatePaymentTmpResponse other)
    : this()
  {
    this.shopItemID_ = other.shopItemID_;
    this.channel_ = other.channel_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CreatePaymentTmpResponse Clone() => new CreatePaymentTmpResponse(this);

  [DebuggerNonUserCode]
  public int ShopItemID
  {
    get => this.shopItemID_;
    set => this.shopItemID_ = value;
  }

  [DebuggerNonUserCode]
  public PaymentChannel Channel
  {
    get => this.channel_;
    set => this.channel_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CreatePaymentTmpResponse);

  [DebuggerNonUserCode]
  public bool Equals(CreatePaymentTmpResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ShopItemID == other.ShopItemID && this.Channel == other.Channel && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ShopItemID != 0)
      hashCode ^= this.ShopItemID.GetHashCode();
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
      hashCode ^= this.Channel.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ShopItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ShopItemID);
    }
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Channel);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ShopItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ShopItemID);
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Channel);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CreatePaymentTmpResponse other)
  {
    if (other == null)
      return;
    if (other.ShopItemID != 0)
      this.ShopItemID = other.ShopItemID;
    if (other.Channel != PaymentChannel.InvalidPaymentChannel)
      this.Channel = other.Channel;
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
          this.ShopItemID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Channel = (PaymentChannel) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
