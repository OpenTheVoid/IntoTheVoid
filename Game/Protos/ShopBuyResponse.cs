// Decompiled with JetBrains decompiler
// Type: Protos.ShopBuyResponse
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

public sealed class ShopBuyResponse : 
  IMessage<ShopBuyResponse>,
  IMessage,
  IEquatable<ShopBuyResponse>,
  IDeepCloneable<ShopBuyResponse>
{
  private static readonly MessageParser<ShopBuyResponse> _parser = new MessageParser<ShopBuyResponse>((Func<ShopBuyResponse>) (() => new ShopBuyResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ProductIDFieldNumber = 1;
  private int productID_;
  public const int ItemsFieldNumber = 2;
  private ItemList items_;
  public const int ProductsFieldNumber = 3;
  private ProductsInfo products_;
  public const int ShopSpecialInfoFieldNumber = 4;
  private ShopSpecialInfo shopSpecialInfo_;
  public const int UpdateInfoFieldNumber = 5;
  private UpdateInfo updateInfo_;
  public const int UsedDiscountFieldNumber = 6;
  private int usedDiscount_;
  public const int SharedStoragesFieldNumber = 7;
  private static readonly FieldCodec<SharedStorageInfo> _repeated_sharedStorages_codec = FieldCodec.ForMessage<SharedStorageInfo>(58U, SharedStorageInfo.Parser);
  private readonly RepeatedField<SharedStorageInfo> sharedStorages_ = new RepeatedField<SharedStorageInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<ShopBuyResponse> Parser => ShopBuyResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[32 /*0x20*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShopBuyResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShopBuyResponse()
  {
  }

  [DebuggerNonUserCode]
  public ShopBuyResponse(ShopBuyResponse other)
    : this()
  {
    this.productID_ = other.productID_;
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.products_ = other.products_ != null ? other.products_.Clone() : (ProductsInfo) null;
    this.shopSpecialInfo_ = other.shopSpecialInfo_ != null ? other.shopSpecialInfo_.Clone() : (ShopSpecialInfo) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.usedDiscount_ = other.usedDiscount_;
    this.sharedStorages_ = other.sharedStorages_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShopBuyResponse Clone() => new ShopBuyResponse(this);

  [DebuggerNonUserCode]
  public int ProductID
  {
    get => this.productID_;
    set => this.productID_ = value;
  }

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public ProductsInfo Products
  {
    get => this.products_;
    set => this.products_ = value;
  }

  [DebuggerNonUserCode]
  public ShopSpecialInfo ShopSpecialInfo
  {
    get => this.shopSpecialInfo_;
    set => this.shopSpecialInfo_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int UsedDiscount
  {
    get => this.usedDiscount_;
    set => this.usedDiscount_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SharedStorageInfo> SharedStorages => this.sharedStorages_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShopBuyResponse);

  [DebuggerNonUserCode]
  public bool Equals(ShopBuyResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ProductID == other.ProductID && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.Products, (object) other.Products) && object.Equals((object) this.ShopSpecialInfo, (object) other.ShopSpecialInfo) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.UsedDiscount == other.UsedDiscount && this.sharedStorages_.Equals(other.sharedStorages_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.ProductID != 0)
    {
      int num3 = num1;
      num2 = this.ProductID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.items_ != null)
      num1 ^= this.Items.GetHashCode();
    if (this.products_ != null)
      num1 ^= this.Products.GetHashCode();
    if (this.shopSpecialInfo_ != null)
      num1 ^= this.ShopSpecialInfo.GetHashCode();
    if (this.updateInfo_ != null)
      num1 ^= this.UpdateInfo.GetHashCode();
    if (this.UsedDiscount != 0)
    {
      int num4 = num1;
      num2 = this.UsedDiscount;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.sharedStorages_.GetHashCode();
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
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.products_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Products);
    }
    if (this.shopSpecialInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.ShopSpecialInfo);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.UsedDiscount != 0)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt32(this.UsedDiscount);
    }
    this.sharedStorages_.WriteTo(output, ShopBuyResponse._repeated_sharedStorages_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ProductID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ProductID);
    if (this.items_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.products_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Products);
    if (this.shopSpecialInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ShopSpecialInfo);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.UsedDiscount != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.UsedDiscount);
    int size = num + this.sharedStorages_.CalculateSize(ShopBuyResponse._repeated_sharedStorages_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShopBuyResponse other)
  {
    if (other == null)
      return;
    if (other.ProductID != 0)
      this.ProductID = other.ProductID;
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.products_ != null)
    {
      if (this.products_ == null)
        this.Products = new ProductsInfo();
      this.Products.MergeFrom(other.Products);
    }
    if (other.shopSpecialInfo_ != null)
    {
      if (this.shopSpecialInfo_ == null)
        this.ShopSpecialInfo = new ShopSpecialInfo();
      this.ShopSpecialInfo.MergeFrom(other.ShopSpecialInfo);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.UsedDiscount != 0)
      this.UsedDiscount = other.UsedDiscount;
    this.sharedStorages_.Add((IEnumerable<SharedStorageInfo>) other.sharedStorages_);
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
        case 18:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 26:
          if (this.products_ == null)
            this.Products = new ProductsInfo();
          input.ReadMessage((IMessage) this.Products);
          continue;
        case 34:
          if (this.shopSpecialInfo_ == null)
            this.ShopSpecialInfo = new ShopSpecialInfo();
          input.ReadMessage((IMessage) this.ShopSpecialInfo);
          continue;
        case 42:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 48 /*0x30*/:
          this.UsedDiscount = input.ReadInt32();
          continue;
        case 58:
          this.sharedStorages_.AddEntriesFrom(input, ShopBuyResponse._repeated_sharedStorages_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
