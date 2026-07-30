// Decompiled with JetBrains decompiler
// Type: Protos.ProductsInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ProductsInfo : 
  IMessage<ProductsInfo>,
  IMessage,
  IEquatable<ProductsInfo>,
  IDeepCloneable<ProductsInfo>
{
  private static readonly MessageParser<ProductsInfo> _parser = new MessageParser<ProductsInfo>((Func<ProductsInfo>) (() => new ProductsInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ProductIDFieldNumber = 1;
  private int productID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int LimitCountFieldNumber = 3;
  private int limitCount_;
  public const int StockFieldNumber = 4;
  private int stock_;
  public const int PriceFieldNumber = 5;
  private int price_;
  public const int NextTimeFieldNumber = 6;
  private long nextTime_;
  public const int LimitEndTimeFieldNumber = 7;
  private long limitEndTime_;
  public const int DiscountEndTimeFieldNumber = 8;
  private long discountEndTime_;

  [DebuggerNonUserCode]
  public static MessageParser<ProductsInfo> Parser => ProductsInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[226];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProductsInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProductsInfo()
  {
  }

  [DebuggerNonUserCode]
  public ProductsInfo(ProductsInfo other)
    : this()
  {
    this.productID_ = other.productID_;
    this.itemID_ = other.itemID_;
    this.limitCount_ = other.limitCount_;
    this.stock_ = other.stock_;
    this.price_ = other.price_;
    this.nextTime_ = other.nextTime_;
    this.limitEndTime_ = other.limitEndTime_;
    this.discountEndTime_ = other.discountEndTime_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProductsInfo Clone() => new ProductsInfo(this);

  [DebuggerNonUserCode]
  public int ProductID
  {
    get => this.productID_;
    set => this.productID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int LimitCount
  {
    get => this.limitCount_;
    set => this.limitCount_ = value;
  }

  [DebuggerNonUserCode]
  public int Stock
  {
    get => this.stock_;
    set => this.stock_ = value;
  }

  [DebuggerNonUserCode]
  public int Price
  {
    get => this.price_;
    set => this.price_ = value;
  }

  [DebuggerNonUserCode]
  public long NextTime
  {
    get => this.nextTime_;
    set => this.nextTime_ = value;
  }

  [DebuggerNonUserCode]
  public long LimitEndTime
  {
    get => this.limitEndTime_;
    set => this.limitEndTime_ = value;
  }

  [DebuggerNonUserCode]
  public long DiscountEndTime
  {
    get => this.discountEndTime_;
    set => this.discountEndTime_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProductsInfo);

  [DebuggerNonUserCode]
  public bool Equals(ProductsInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ProductID == other.ProductID && this.ItemID == other.ItemID && this.LimitCount == other.LimitCount && this.Stock == other.Stock && this.Price == other.Price && this.NextTime == other.NextTime && this.LimitEndTime == other.LimitEndTime && this.DiscountEndTime == other.DiscountEndTime && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.ItemID != 0)
    {
      int num3 = hashCode1;
      num1 = this.ItemID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.LimitCount != 0)
    {
      int num4 = hashCode1;
      num1 = this.LimitCount;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.Stock != 0)
    {
      int num5 = hashCode1;
      num1 = this.Stock;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.Price != 0)
    {
      int num6 = hashCode1;
      num1 = this.Price;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
    }
    long num7;
    if (this.NextTime != 0L)
    {
      int num8 = hashCode1;
      num7 = this.NextTime;
      int hashCode7 = num7.GetHashCode();
      hashCode1 = num8 ^ hashCode7;
    }
    if (this.LimitEndTime != 0L)
    {
      int num9 = hashCode1;
      num7 = this.LimitEndTime;
      int hashCode8 = num7.GetHashCode();
      hashCode1 = num9 ^ hashCode8;
    }
    if (this.DiscountEndTime != 0L)
    {
      int num10 = hashCode1;
      num7 = this.DiscountEndTime;
      int hashCode9 = num7.GetHashCode();
      hashCode1 = num10 ^ hashCode9;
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
    }
    if (this.LimitCount != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.LimitCount);
    }
    if (this.Stock != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Stock);
    }
    if (this.Price != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.Price);
    }
    if (this.NextTime != 0L)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteInt64(this.NextTime);
    }
    if (this.LimitEndTime != 0L)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt64(this.LimitEndTime);
    }
    if (this.DiscountEndTime != 0L)
    {
      output.WriteRawTag((byte) 64 /*0x40*/);
      output.WriteInt64(this.DiscountEndTime);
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
    if (this.ItemID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.LimitCount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.LimitCount);
    if (this.Stock != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Stock);
    if (this.Price != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Price);
    if (this.NextTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.NextTime);
    if (this.LimitEndTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.LimitEndTime);
    if (this.DiscountEndTime != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.DiscountEndTime);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProductsInfo other)
  {
    if (other == null)
      return;
    if (other.ProductID != 0)
      this.ProductID = other.ProductID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.LimitCount != 0)
      this.LimitCount = other.LimitCount;
    if (other.Stock != 0)
      this.Stock = other.Stock;
    if (other.Price != 0)
      this.Price = other.Price;
    if (other.NextTime != 0L)
      this.NextTime = other.NextTime;
    if (other.LimitEndTime != 0L)
      this.LimitEndTime = other.LimitEndTime;
    if (other.DiscountEndTime != 0L)
      this.DiscountEndTime = other.DiscountEndTime;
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
          this.ItemID = input.ReadInt32();
          continue;
        case 24:
          this.LimitCount = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Stock = input.ReadInt32();
          continue;
        case 40:
          this.Price = input.ReadInt32();
          continue;
        case 48 /*0x30*/:
          this.NextTime = input.ReadInt64();
          continue;
        case 56:
          this.LimitEndTime = input.ReadInt64();
          continue;
        case 64 /*0x40*/:
          this.DiscountEndTime = input.ReadInt64();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
