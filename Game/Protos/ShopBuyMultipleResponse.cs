// Decompiled with JetBrains decompiler
// Type: Protos.ShopBuyMultipleResponse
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

public sealed class ShopBuyMultipleResponse : 
  IMessage<ShopBuyMultipleResponse>,
  IMessage,
  IEquatable<ShopBuyMultipleResponse>,
  IDeepCloneable<ShopBuyMultipleResponse>
{
  private static readonly MessageParser<ShopBuyMultipleResponse> _parser = new MessageParser<ShopBuyMultipleResponse>((Func<ShopBuyMultipleResponse>) (() => new ShopBuyMultipleResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ProductsFieldNumber = 1;
  private static readonly FieldCodec<ProductsInfo> _repeated_products_codec = FieldCodec.ForMessage<ProductsInfo>(10U, ProductsInfo.Parser);
  private readonly RepeatedField<ProductsInfo> products_ = new RepeatedField<ProductsInfo>();
  public const int ItemsFieldNumber = 2;
  private ItemList items_;
  public const int UpdateInfoFieldNumber = 3;
  private UpdateInfo updateInfo_;
  public const int SharedStoragesFieldNumber = 4;
  private static readonly FieldCodec<SharedStorageInfo> _repeated_sharedStorages_codec = FieldCodec.ForMessage<SharedStorageInfo>(34U, SharedStorageInfo.Parser);
  private readonly RepeatedField<SharedStorageInfo> sharedStorages_ = new RepeatedField<SharedStorageInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<ShopBuyMultipleResponse> Parser => ShopBuyMultipleResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ShopReflection.Descriptor.MessageTypes[46];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ShopBuyMultipleResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ShopBuyMultipleResponse()
  {
  }

  [DebuggerNonUserCode]
  public ShopBuyMultipleResponse(ShopBuyMultipleResponse other)
    : this()
  {
    this.products_ = other.products_.Clone();
    this.items_ = other.items_ != null ? other.items_.Clone() : (ItemList) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.sharedStorages_ = other.sharedStorages_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ShopBuyMultipleResponse Clone() => new ShopBuyMultipleResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ProductsInfo> Products => this.products_;

  [DebuggerNonUserCode]
  public ItemList Items
  {
    get => this.items_;
    set => this.items_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SharedStorageInfo> SharedStorages => this.sharedStorages_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ShopBuyMultipleResponse);

  [DebuggerNonUserCode]
  public bool Equals(ShopBuyMultipleResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.products_.Equals(other.products_) && object.Equals((object) this.Items, (object) other.Items) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.sharedStorages_.Equals(other.sharedStorages_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1 ^ this.products_.GetHashCode();
    if (this.items_ != null)
      num ^= this.Items.GetHashCode();
    if (this.updateInfo_ != null)
      num ^= this.UpdateInfo.GetHashCode();
    int hashCode = num ^ this.sharedStorages_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.products_.WriteTo(output, ShopBuyMultipleResponse._repeated_products_codec);
    if (this.items_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Items);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    this.sharedStorages_.WriteTo(output, ShopBuyMultipleResponse._repeated_sharedStorages_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0 + this.products_.CalculateSize(ShopBuyMultipleResponse._repeated_products_codec);
    if (this.items_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Items);
    if (this.updateInfo_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    int size = num + this.sharedStorages_.CalculateSize(ShopBuyMultipleResponse._repeated_sharedStorages_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ShopBuyMultipleResponse other)
  {
    if (other == null)
      return;
    this.products_.Add((IEnumerable<ProductsInfo>) other.products_);
    if (other.items_ != null)
    {
      if (this.items_ == null)
        this.Items = new ItemList();
      this.Items.MergeFrom(other.Items);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.products_.AddEntriesFrom(input, ShopBuyMultipleResponse._repeated_products_codec);
          continue;
        case 18:
          if (this.items_ == null)
            this.Items = new ItemList();
          input.ReadMessage((IMessage) this.Items);
          continue;
        case 26:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 34:
          this.sharedStorages_.AddEntriesFrom(input, ShopBuyMultipleResponse._repeated_sharedStorages_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
