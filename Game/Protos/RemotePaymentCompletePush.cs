// Decompiled with JetBrains decompiler
// Type: Protos.RemotePaymentCompletePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class RemotePaymentCompletePush : 
  IMessage<RemotePaymentCompletePush>,
  IMessage,
  IEquatable<RemotePaymentCompletePush>,
  IDeepCloneable<RemotePaymentCompletePush>
{
  private static readonly MessageParser<RemotePaymentCompletePush> _parser = new MessageParser<RemotePaymentCompletePush>((Func<RemotePaymentCompletePush>) (() => new RemotePaymentCompletePush()));
  private UnknownFieldSet _unknownFields;
  public const int ChannelFieldNumber = 1;
  private PaymentChannel channel_;
  public const int OutOrderNoFieldNumber = 2;
  private string outOrderNo_ = "";
  public const int UIDFieldNumber = 3;
  private string uID_ = "";
  public const int ShopItemIDFieldNumber = 4;
  private int shopItemID_;
  public const int PurchaseTimestampFieldNumber = 5;
  private long purchaseTimestamp_;
  public const int PriceFieldNumber = 6;
  private long price_;
  public const int ExtInfoFieldNumber = 7;
  private string extInfo_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<RemotePaymentCompletePush> Parser
  {
    get => RemotePaymentCompletePush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => RemotePaymentCompletePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public RemotePaymentCompletePush()
  {
  }

  [DebuggerNonUserCode]
  public RemotePaymentCompletePush(RemotePaymentCompletePush other)
    : this()
  {
    this.channel_ = other.channel_;
    this.outOrderNo_ = other.outOrderNo_;
    this.uID_ = other.uID_;
    this.shopItemID_ = other.shopItemID_;
    this.purchaseTimestamp_ = other.purchaseTimestamp_;
    this.price_ = other.price_;
    this.extInfo_ = other.extInfo_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public RemotePaymentCompletePush Clone() => new RemotePaymentCompletePush(this);

  [DebuggerNonUserCode]
  public PaymentChannel Channel
  {
    get => this.channel_;
    set => this.channel_ = value;
  }

  [DebuggerNonUserCode]
  public string OutOrderNo
  {
    get => this.outOrderNo_;
    set => this.outOrderNo_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int ShopItemID
  {
    get => this.shopItemID_;
    set => this.shopItemID_ = value;
  }

  [DebuggerNonUserCode]
  public long PurchaseTimestamp
  {
    get => this.purchaseTimestamp_;
    set => this.purchaseTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public long Price
  {
    get => this.price_;
    set => this.price_ = value;
  }

  [DebuggerNonUserCode]
  public string ExtInfo
  {
    get => this.extInfo_;
    set => this.extInfo_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as RemotePaymentCompletePush);

  [DebuggerNonUserCode]
  public bool Equals(RemotePaymentCompletePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Channel == other.Channel && !(this.OutOrderNo != other.OutOrderNo) && !(this.UID != other.UID) && this.ShopItemID == other.ShopItemID && this.PurchaseTimestamp == other.PurchaseTimestamp && this.Price == other.Price && !(this.ExtInfo != other.ExtInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
      hashCode1 ^= this.Channel.GetHashCode();
    if (this.OutOrderNo.Length != 0)
      hashCode1 ^= this.OutOrderNo.GetHashCode();
    if (this.UID.Length != 0)
      hashCode1 ^= this.UID.GetHashCode();
    if (this.ShopItemID != 0)
      hashCode1 ^= this.ShopItemID.GetHashCode();
    long num1;
    if (this.PurchaseTimestamp != 0L)
    {
      int num2 = hashCode1;
      num1 = this.PurchaseTimestamp;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.Price != 0L)
    {
      int num3 = hashCode1;
      num1 = this.Price;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.ExtInfo.Length != 0)
      hashCode1 ^= this.ExtInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Channel);
    }
    if (this.OutOrderNo.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.OutOrderNo);
    }
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.UID);
    }
    if (this.ShopItemID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ShopItemID);
    }
    if (this.PurchaseTimestamp != 0L)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt64(this.PurchaseTimestamp);
    }
    if (this.Price != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.Price);
    }
    if (this.ExtInfo.Length != 0)
    {
      output.WriteRawTag((byte) 58);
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
    if (this.Channel != PaymentChannel.InvalidPaymentChannel)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Channel);
    if (this.OutOrderNo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.OutOrderNo);
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.ShopItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ShopItemID);
    if (this.PurchaseTimestamp != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.PurchaseTimestamp);
    if (this.Price != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.Price);
    if (this.ExtInfo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ExtInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(RemotePaymentCompletePush other)
  {
    if (other == null)
      return;
    if (other.Channel != PaymentChannel.InvalidPaymentChannel)
      this.Channel = other.Channel;
    if (other.OutOrderNo.Length != 0)
      this.OutOrderNo = other.OutOrderNo;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.ShopItemID != 0)
      this.ShopItemID = other.ShopItemID;
    if (other.PurchaseTimestamp != 0L)
      this.PurchaseTimestamp = other.PurchaseTimestamp;
    if (other.Price != 0L)
      this.Price = other.Price;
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
        case 8:
          this.Channel = (PaymentChannel) input.ReadEnum();
          continue;
        case 18:
          this.OutOrderNo = input.ReadString();
          continue;
        case 26:
          this.UID = input.ReadString();
          continue;
        case 32 /*0x20*/:
          this.ShopItemID = input.ReadInt32();
          continue;
        case 40:
          this.PurchaseTimestamp = input.ReadInt64();
          continue;
        case 48 /*0x30*/:
          this.Price = input.ReadInt64();
          continue;
        case 58:
          this.ExtInfo = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
