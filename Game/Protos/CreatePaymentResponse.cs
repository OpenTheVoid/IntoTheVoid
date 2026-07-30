// Decompiled with JetBrains decompiler
// Type: Protos.CreatePaymentResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CreatePaymentResponse : 
  IMessage<CreatePaymentResponse>,
  IMessage,
  IEquatable<CreatePaymentResponse>,
  IDeepCloneable<CreatePaymentResponse>
{
  private static readonly MessageParser<CreatePaymentResponse> _parser = new MessageParser<CreatePaymentResponse>((Func<CreatePaymentResponse>) (() => new CreatePaymentResponse()));
  private UnknownFieldSet _unknownFields;
  public const int URLFieldNumber = 1;
  private string uRL_ = "";
  public const int OutOrderNoFieldNumber = 2;
  private string outOrderNo_ = "";
  public const int ShopItemIDFieldNumber = 3;
  private int shopItemID_;
  public const int ChannelFieldNumber = 4;
  private PaymentChannel channel_;
  public const int ExtInfoFieldNumber = 5;
  private string extInfo_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<CreatePaymentResponse> Parser => CreatePaymentResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CreatePaymentResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public CreatePaymentResponse()
  {
  }

  [DebuggerNonUserCode]
  public CreatePaymentResponse(CreatePaymentResponse other)
    : this()
  {
    this.uRL_ = other.uRL_;
    this.outOrderNo_ = other.outOrderNo_;
    this.shopItemID_ = other.shopItemID_;
    this.channel_ = other.channel_;
    this.extInfo_ = other.extInfo_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CreatePaymentResponse Clone() => new CreatePaymentResponse(this);

  [DebuggerNonUserCode]
  public string URL
  {
    get => this.uRL_;
    set => this.uRL_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string OutOrderNo
  {
    get => this.outOrderNo_;
    set => this.outOrderNo_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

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
  public string ExtInfo
  {
    get => this.extInfo_;
    set => this.extInfo_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CreatePaymentResponse);

  [DebuggerNonUserCode]
  public bool Equals(CreatePaymentResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.URL != other.URL) && !(this.OutOrderNo != other.OutOrderNo) && this.ShopItemID == other.ShopItemID && this.Channel == other.Channel && !(this.ExtInfo != other.ExtInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.URL.Length != 0)
      hashCode ^= this.URL.GetHashCode();
    if (this.OutOrderNo.Length != 0)
      hashCode ^= this.OutOrderNo.GetHashCode();
    if (this.ShopItemID != 0)
      hashCode ^= this.ShopItemID.GetHashCode();
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
      hashCode ^= this.Channel.GetHashCode();
    if (this.ExtInfo.Length != 0)
      hashCode ^= this.ExtInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.URL.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.URL);
    }
    if (this.OutOrderNo.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.OutOrderNo);
    }
    if (this.ShopItemID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.ShopItemID);
    }
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteEnum((int) this.Channel);
    }
    if (this.ExtInfo.Length != 0)
    {
      output.WriteRawTag((byte) 42);
      output.WriteString(this.ExtInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.URL.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.URL);
    if (this.OutOrderNo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.OutOrderNo);
    if (this.ShopItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ShopItemID);
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Channel);
    if (this.ExtInfo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ExtInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CreatePaymentResponse other)
  {
    if (other == null)
      return;
    if (other.URL.Length != 0)
      this.URL = other.URL;
    if (other.OutOrderNo.Length != 0)
      this.OutOrderNo = other.OutOrderNo;
    if (other.ShopItemID != 0)
      this.ShopItemID = other.ShopItemID;
    if (other.Channel != PaymentChannel.InvalidPaymentChannel)
      this.Channel = other.Channel;
    if (other.ExtInfo.Length != 0)
      this.ExtInfo = other.ExtInfo;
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
          this.URL = input.ReadString();
          continue;
        case 18:
          this.OutOrderNo = input.ReadString();
          continue;
        case 24:
          this.ShopItemID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Channel = (PaymentChannel) input.ReadEnum();
          continue;
        case 42:
          this.ExtInfo = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
