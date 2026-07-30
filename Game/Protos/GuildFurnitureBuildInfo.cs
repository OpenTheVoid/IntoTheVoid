// Decompiled with JetBrains decompiler
// Type: Protos.GuildFurnitureBuildInfo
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

public sealed class GuildFurnitureBuildInfo : 
  IMessage<GuildFurnitureBuildInfo>,
  IMessage,
  IEquatable<GuildFurnitureBuildInfo>,
  IDeepCloneable<GuildFurnitureBuildInfo>
{
  private static readonly MessageParser<GuildFurnitureBuildInfo> _parser = new MessageParser<GuildFurnitureBuildInfo>((Func<GuildFurnitureBuildInfo>) (() => new GuildFurnitureBuildInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ItemFieldNumber = 1;
  private FurnitureItem item_;
  public const int ItemNumFieldNumber = 2;
  private static readonly MapField<int, int>.Codec _map_itemNum_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<int, int> itemNum_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<GuildFurnitureBuildInfo> Parser => GuildFurnitureBuildInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GuildReflection.Descriptor.MessageTypes[64 /*0x40*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildFurnitureBuildInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildInfo()
  {
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildInfo(GuildFurnitureBuildInfo other)
    : this()
  {
    this.item_ = other.item_ != null ? other.item_.Clone() : (FurnitureItem) null;
    this.itemNum_ = other.itemNum_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildFurnitureBuildInfo Clone() => new GuildFurnitureBuildInfo(this);

  [DebuggerNonUserCode]
  public FurnitureItem Item
  {
    get => this.item_;
    set => this.item_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> ItemNum => this.itemNum_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildFurnitureBuildInfo);

  [DebuggerNonUserCode]
  public bool Equals(GuildFurnitureBuildInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Item, (object) other.Item) && this.ItemNum.Equals(other.ItemNum) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.item_ != null)
      num ^= this.Item.GetHashCode();
    int hashCode = num ^ this.ItemNum.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.item_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Item);
    }
    this.itemNum_.WriteTo(output, GuildFurnitureBuildInfo._map_itemNum_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.item_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Item);
    int size = num + this.itemNum_.CalculateSize(GuildFurnitureBuildInfo._map_itemNum_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildFurnitureBuildInfo other)
  {
    if (other == null)
      return;
    if (other.item_ != null)
    {
      if (this.item_ == null)
        this.Item = new FurnitureItem();
      this.Item.MergeFrom(other.Item);
    }
    this.itemNum_.Add((IDictionary<int, int>) other.itemNum_);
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
          if (this.item_ == null)
            this.Item = new FurnitureItem();
          input.ReadMessage((IMessage) this.Item);
          continue;
        case 18:
          this.itemNum_.AddEntriesFrom(input, GuildFurnitureBuildInfo._map_itemNum_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
