// Decompiled with JetBrains decompiler
// Type: Protos.SkinItemInfo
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

public sealed class SkinItemInfo : 
  IMessage<SkinItemInfo>,
  IMessage,
  IEquatable<SkinItemInfo>,
  IDeepCloneable<SkinItemInfo>
{
  private static readonly MessageParser<SkinItemInfo> _parser = new MessageParser<SkinItemInfo>((Func<SkinItemInfo>) (() => new SkinItemInfo()));
  private UnknownFieldSet _unknownFields;
  public const int ItemIDFieldNumber = 1;
  private int itemID_;
  public const int AccessoryFieldNumber = 2;
  private static readonly MapField<int, int>.Codec _map_accessory_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<int, int> accessory_ = new MapField<int, int>();
  public const int ColorInfosFieldNumber = 3;
  private static readonly MapField<int, FrameColor>.Codec _map_colorInfos_codec = new MapField<int, FrameColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<FrameColor>(18U, FrameColor.Parser), 26U);
  private readonly MapField<int, FrameColor> colorInfos_ = new MapField<int, FrameColor>();
  public const int AccessoryColorInfosFieldNumber = 4;
  private static readonly MapField<int, AccessoryColor>.Codec _map_accessoryColorInfos_codec = new MapField<int, AccessoryColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<AccessoryColor>(18U, AccessoryColor.Parser), 34U);
  private readonly MapField<int, AccessoryColor> accessoryColorInfos_ = new MapField<int, AccessoryColor>();

  [DebuggerNonUserCode]
  public static MessageParser<SkinItemInfo> Parser => SkinItemInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[107];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SkinItemInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public SkinItemInfo()
  {
  }

  [DebuggerNonUserCode]
  public SkinItemInfo(SkinItemInfo other)
    : this()
  {
    this.itemID_ = other.itemID_;
    this.accessory_ = other.accessory_.Clone();
    this.colorInfos_ = other.colorInfos_.Clone();
    this.accessoryColorInfos_ = other.accessoryColorInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SkinItemInfo Clone() => new SkinItemInfo(this);

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> Accessory => this.accessory_;

  [DebuggerNonUserCode]
  public MapField<int, FrameColor> ColorInfos => this.colorInfos_;

  [DebuggerNonUserCode]
  public MapField<int, AccessoryColor> AccessoryColorInfos => this.accessoryColorInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SkinItemInfo);

  [DebuggerNonUserCode]
  public bool Equals(SkinItemInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ItemID == other.ItemID && this.Accessory.Equals(other.Accessory) && this.ColorInfos.Equals(other.ColorInfos) && this.AccessoryColorInfos.Equals(other.AccessoryColorInfos) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.ItemID != 0)
      num ^= this.ItemID.GetHashCode();
    int hashCode = num ^ this.Accessory.GetHashCode() ^ this.ColorInfos.GetHashCode() ^ this.AccessoryColorInfos.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ItemID);
    }
    this.accessory_.WriteTo(output, SkinItemInfo._map_accessory_codec);
    this.colorInfos_.WriteTo(output, SkinItemInfo._map_colorInfos_codec);
    this.accessoryColorInfos_.WriteTo(output, SkinItemInfo._map_accessoryColorInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.ItemID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    int size = num + this.accessory_.CalculateSize(SkinItemInfo._map_accessory_codec) + this.colorInfos_.CalculateSize(SkinItemInfo._map_colorInfos_codec) + this.accessoryColorInfos_.CalculateSize(SkinItemInfo._map_accessoryColorInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SkinItemInfo other)
  {
    if (other == null)
      return;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    this.accessory_.Add((IDictionary<int, int>) other.accessory_);
    this.colorInfos_.Add((IDictionary<int, FrameColor>) other.colorInfos_);
    this.accessoryColorInfos_.Add((IDictionary<int, AccessoryColor>) other.accessoryColorInfos_);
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
          this.ItemID = input.ReadInt32();
          continue;
        case 18:
          this.accessory_.AddEntriesFrom(input, SkinItemInfo._map_accessory_codec);
          continue;
        case 26:
          this.colorInfos_.AddEntriesFrom(input, SkinItemInfo._map_colorInfos_codec);
          continue;
        case 34:
          this.accessoryColorInfos_.AddEntriesFrom(input, SkinItemInfo._map_accessoryColorInfos_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
