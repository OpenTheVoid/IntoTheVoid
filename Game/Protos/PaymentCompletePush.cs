// Decompiled with JetBrains decompiler
// Type: Protos.PaymentCompletePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PaymentCompletePush : 
  IMessage<PaymentCompletePush>,
  IMessage,
  IEquatable<PaymentCompletePush>,
  IDeepCloneable<PaymentCompletePush>
{
  private static readonly MessageParser<PaymentCompletePush> _parser = new MessageParser<PaymentCompletePush>((Func<PaymentCompletePush>) (() => new PaymentCompletePush()));
  private UnknownFieldSet _unknownFields;
  public const int OutOrderNoFieldNumber = 1;
  private string outOrderNo_ = "";
  public const int ShopItemIDFieldNumber = 2;
  private int shopItemID_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;
  public const int ProductsFieldNumber = 4;
  private ProductsInfo products_;
  public const int PriceFieldNumber = 5;
  private int price_;
  public const int ExtInfoFieldNumber = 6;
  private string extInfo_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<PaymentCompletePush> Parser => PaymentCompletePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => PaymentReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PaymentCompletePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public PaymentCompletePush()
  {
  }

  [DebuggerNonUserCode]
  public PaymentCompletePush(PaymentCompletePush other)
    : this()
  {
    this.outOrderNo_ = other.outOrderNo_;
    this.shopItemID_ = other.shopItemID_;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.products_ = other.products_ != null ? other.products_.Clone() : (ProductsInfo) null;
    this.price_ = other.price_;
    this.extInfo_ = other.extInfo_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PaymentCompletePush Clone() => new PaymentCompletePush(this);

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
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public ProductsInfo Products
  {
    get => this.products_;
    set => this.products_ = value;
  }

  [DebuggerNonUserCode]
  public int Price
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
  public override bool Equals(object other) => this.Equals(other as PaymentCompletePush);

  [DebuggerNonUserCode]
  public bool Equals(PaymentCompletePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.OutOrderNo != other.OutOrderNo) && this.ShopItemID == other.ShopItemID && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this.Products, (object) other.Products) && this.Price == other.Price && !(this.ExtInfo != other.ExtInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.OutOrderNo.Length != 0)
      hashCode ^= this.OutOrderNo.GetHashCode();
    if (this.ShopItemID != 0)
      hashCode ^= this.ShopItemID.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.products_ != null)
      hashCode ^= this.Products.GetHashCode();
    if (this.Price != 0)
      hashCode ^= this.Price.GetHashCode();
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
    if (this.OutOrderNo.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.OutOrderNo);
    }
    if (this.ShopItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ShopItemID);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.products_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.Products);
    }
    if (this.Price != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Price);
    }
    if (this.ExtInfo.Length != 0)
    {
      output.WriteRawTag((byte) 50);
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
    if (this.OutOrderNo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.OutOrderNo);
    if (this.ShopItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ShopItemID);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.products_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Products);
    if (this.Price != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Price);
    if (this.ExtInfo.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.ExtInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PaymentCompletePush other)
  {
    if (other == null)
      return;
    if (other.OutOrderNo.Length != 0)
      this.OutOrderNo = other.OutOrderNo;
    if (other.ShopItemID != 0)
      this.ShopItemID = other.ShopItemID;
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.products_ != null)
    {
      if (this.products_ == null)
        this.Products = new ProductsInfo();
      this.Products.MergeFrom(other.Products);
    }
    if (other.Price != 0)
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
        case 10:
          this.OutOrderNo = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.ShopItemID = input.ReadInt32();
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 34:
          if (this.products_ == null)
            this.Products = new ProductsInfo();
          input.ReadMessage((IMessage) this.Products);
          continue;
        case 40:
          this.Price = input.ReadInt32();
          continue;
        case 50:
          this.ExtInfo = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
