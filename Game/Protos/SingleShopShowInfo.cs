// Decompiled with JetBrains decompiler
// Type: Protos.SingleShopShowInfo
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

public sealed class SingleShopShowInfo : 
  IMessage<SingleShopShowInfo>,
  IMessage,
  IEquatable<SingleShopShowInfo>,
  IDeepCloneable<SingleShopShowInfo>
{
  private static readonly MessageParser<SingleShopShowInfo> _parser = new MessageParser<SingleShopShowInfo>((Func<SingleShopShowInfo>) (() => new SingleShopShowInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ShopTypeFieldNumber = 1;
  private int shopType_;
  public const int CurrentSeasonFieldNumber = 2;
  private int currentSeason_;
  public const int ThisSeasonProductFieldNumber = 3;
  private static readonly FieldCodec<ProductsInfo> _repeated_thisSeasonProduct_codec = FieldCodec.ForMessage<ProductsInfo>(26U, ProductsInfo.Parser);
  private readonly RepeatedField<ProductsInfo> thisSeasonProduct_ = new RepeatedField<ProductsInfo>();
  public const int NextSeasonProductFieldNumber = 4;
  private static readonly FieldCodec<ProductsInfo> _repeated_nextSeasonProduct_codec = FieldCodec.ForMessage<ProductsInfo>(34U, ProductsInfo.Parser);
  private readonly RepeatedField<ProductsInfo> nextSeasonProduct_ = new RepeatedField<ProductsInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<SingleShopShowInfo> Parser => SingleShopShowInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[39];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SingleShopShowInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SingleShopShowInfo()
  {
  }

  [DebuggerNonUserCode]
  public SingleShopShowInfo(SingleShopShowInfo other)
    : this()
  {
    this.shopType_ = other.shopType_;
    this.currentSeason_ = other.currentSeason_;
    this.thisSeasonProduct_ = other.thisSeasonProduct_.Clone();
    this.nextSeasonProduct_ = other.nextSeasonProduct_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SingleShopShowInfo Clone() => new SingleShopShowInfo(this);

  [DebuggerNonUserCode]
  public int ShopType
  {
    get => this.shopType_;
    set => this.shopType_ = value;
  }

  [DebuggerNonUserCode]
  public int CurrentSeason
  {
    get => this.currentSeason_;
    set => this.currentSeason_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ProductsInfo> ThisSeasonProduct => this.thisSeasonProduct_;

  [DebuggerNonUserCode]
  public RepeatedField<ProductsInfo> NextSeasonProduct => this.nextSeasonProduct_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SingleShopShowInfo);

  [DebuggerNonUserCode]
  public bool Equals(SingleShopShowInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ShopType == other.ShopType && this.CurrentSeason == other.CurrentSeason && this.thisSeasonProduct_.Equals(other.thisSeasonProduct_) && this.nextSeasonProduct_.Equals(other.nextSeasonProduct_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.ShopType != 0)
    {
      int num3 = num1;
      num2 = this.ShopType;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.CurrentSeason != 0)
    {
      int num4 = num1;
      num2 = this.CurrentSeason;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.thisSeasonProduct_.GetHashCode() ^ this.nextSeasonProduct_.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ShopType != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ShopType);
    }
    if (this.CurrentSeason != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.CurrentSeason);
    }
    this.thisSeasonProduct_.WriteTo(output, SingleShopShowInfo._repeated_thisSeasonProduct_codec);
    this.nextSeasonProduct_.WriteTo(output, SingleShopShowInfo._repeated_nextSeasonProduct_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ShopType != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ShopType);
    if (this.CurrentSeason != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CurrentSeason);
    int size = num + this.thisSeasonProduct_.CalculateSize(SingleShopShowInfo._repeated_thisSeasonProduct_codec) + this.nextSeasonProduct_.CalculateSize(SingleShopShowInfo._repeated_nextSeasonProduct_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SingleShopShowInfo other)
  {
    if (other == null)
      return;
    if (other.ShopType != 0)
      this.ShopType = other.ShopType;
    if (other.CurrentSeason != 0)
      this.CurrentSeason = other.CurrentSeason;
    this.thisSeasonProduct_.Add((IEnumerable<ProductsInfo>) other.thisSeasonProduct_);
    this.nextSeasonProduct_.Add((IEnumerable<ProductsInfo>) other.nextSeasonProduct_);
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
          this.ShopType = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.CurrentSeason = input.ReadInt32();
          continue;
        case 26:
          this.thisSeasonProduct_.AddEntriesFrom(input, SingleShopShowInfo._repeated_thisSeasonProduct_codec);
          continue;
        case 34:
          this.nextSeasonProduct_.AddEntriesFrom(input, SingleShopShowInfo._repeated_nextSeasonProduct_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
