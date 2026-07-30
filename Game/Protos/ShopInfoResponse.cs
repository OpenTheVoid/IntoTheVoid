// Decompiled with JetBrains decompiler
// Type: Protos.ShopInfoResponse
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

public sealed class ShopInfoResponse : 
  IMessage<ShopInfoResponse>,
  IMessage,
  IEquatable<ShopInfoResponse>,
  IDeepCloneable<ShopInfoResponse>
{
  private static readonly MessageParser<ShopInfoResponse> _parser = new MessageParser<ShopInfoResponse>((Func<ShopInfoResponse>) (() => new ShopInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ShopSpecialInfoFieldNumber = 1;
  private ShopSpecialInfo shopSpecialInfo_;
  public const int ProductsFieldNumber = 2;
  private static readonly FieldCodec<ProductsInfo> _repeated_products_codec = FieldCodec.ForMessage<ProductsInfo>(18U, ProductsInfo.Parser);
  private readonly RepeatedField<ProductsInfo> products_ = new RepeatedField<ProductsInfo>();
  public const int SharedStoragesFieldNumber = 3;
  private static readonly FieldCodec<SharedStorageInfo> _repeated_sharedStorages_codec = FieldCodec.ForMessage<SharedStorageInfo>(26U, SharedStorageInfo.Parser);
  private readonly RepeatedField<SharedStorageInfo> sharedStorages_ = new RepeatedField<SharedStorageInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<ShopInfoResponse> Parser => ShopInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShopInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShopInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public ShopInfoResponse(ShopInfoResponse other)
    : this()
  {
    this.shopSpecialInfo_ = other.shopSpecialInfo_ != null ? other.shopSpecialInfo_.Clone() : (ShopSpecialInfo) null;
    this.products_ = other.products_.Clone();
    this.sharedStorages_ = other.sharedStorages_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShopInfoResponse Clone() => new ShopInfoResponse(this);

  [DebuggerNonUserCode]
  public ShopSpecialInfo ShopSpecialInfo
  {
    get => this.shopSpecialInfo_;
    set => this.shopSpecialInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<ProductsInfo> Products => this.products_;

  [DebuggerNonUserCode]
  public RepeatedField<SharedStorageInfo> SharedStorages => this.sharedStorages_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShopInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(ShopInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.ShopSpecialInfo, (object) other.ShopSpecialInfo) && this.products_.Equals(other.products_) && this.sharedStorages_.Equals(other.sharedStorages_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.shopSpecialInfo_ != null)
      num ^= this.ShopSpecialInfo.GetHashCode();
    int hashCode = num ^ this.products_.GetHashCode() ^ this.sharedStorages_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.shopSpecialInfo_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.ShopSpecialInfo);
    }
    this.products_.WriteTo(output, ShopInfoResponse._repeated_products_codec);
    this.sharedStorages_.WriteTo(output, ShopInfoResponse._repeated_sharedStorages_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.shopSpecialInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ShopSpecialInfo);
    int size = num + this.products_.CalculateSize(ShopInfoResponse._repeated_products_codec) + this.sharedStorages_.CalculateSize(ShopInfoResponse._repeated_sharedStorages_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShopInfoResponse other)
  {
    if (other == null)
      return;
    if (other.shopSpecialInfo_ != null)
    {
      if (this.shopSpecialInfo_ == null)
        this.ShopSpecialInfo = new ShopSpecialInfo();
      this.ShopSpecialInfo.MergeFrom(other.ShopSpecialInfo);
    }
    this.products_.Add((IEnumerable<ProductsInfo>) other.products_);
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
        case 10:
          if (this.shopSpecialInfo_ == null)
            this.ShopSpecialInfo = new ShopSpecialInfo();
          input.ReadMessage((IMessage) this.ShopSpecialInfo);
          continue;
        case 18:
          this.products_.AddEntriesFrom(input, ShopInfoResponse._repeated_products_codec);
          continue;
        case 26:
          this.sharedStorages_.AddEntriesFrom(input, ShopInfoResponse._repeated_sharedStorages_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
