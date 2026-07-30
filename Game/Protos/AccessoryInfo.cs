// Decompiled with JetBrains decompiler
// Type: Protos.AccessoryInfo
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

public sealed class AccessoryInfo : 
  IMessage<AccessoryInfo>,
  IMessage,
  IEquatable<AccessoryInfo>,
  IDeepCloneable<AccessoryInfo>
{
  private static readonly MessageParser<AccessoryInfo> _parser = new MessageParser<AccessoryInfo>((Func<AccessoryInfo>) (() => new AccessoryInfo()));
  private UnknownFieldSet _unknownFields;
  public const int AccessoryIDFieldNumber = 1;
  private int accessoryID_;
  public const int ColorInfoFieldNumber = 2;
  private static readonly MapField<int, FrameColor>.Codec _map_colorInfo_codec = new MapField<int, FrameColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<FrameColor>(18U, FrameColor.Parser), 18U);
  private readonly MapField<int, FrameColor> colorInfo_ = new MapField<int, FrameColor>();

  [DebuggerNonUserCode]
  public static MessageParser<AccessoryInfo> Parser => AccessoryInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[108];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AccessoryInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public AccessoryInfo()
  {
  }

  [DebuggerNonUserCode]
  public AccessoryInfo(AccessoryInfo other)
    : this()
  {
    this.accessoryID_ = other.accessoryID_;
    this.colorInfo_ = other.colorInfo_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AccessoryInfo Clone() => new AccessoryInfo(this);

  [DebuggerNonUserCode]
  public int AccessoryID
  {
    get => this.accessoryID_;
    set => this.accessoryID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, FrameColor> ColorInfo => this.colorInfo_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AccessoryInfo);

  [DebuggerNonUserCode]
  public bool Equals(AccessoryInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.AccessoryID == other.AccessoryID && this.ColorInfo.Equals(other.ColorInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.AccessoryID != 0)
      num ^= this.AccessoryID.GetHashCode();
    int hashCode = num ^ this.ColorInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.AccessoryID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.AccessoryID);
    }
    this.colorInfo_.WriteTo(output, AccessoryInfo._map_colorInfo_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.AccessoryID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.AccessoryID);
    int size = num + this.colorInfo_.CalculateSize(AccessoryInfo._map_colorInfo_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AccessoryInfo other)
  {
    if (other == null)
      return;
    if (other.AccessoryID != 0)
      this.AccessoryID = other.AccessoryID;
    this.colorInfo_.Add((IDictionary<int, FrameColor>) other.colorInfo_);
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
          this.AccessoryID = input.ReadInt32();
          continue;
        case 18:
          this.colorInfo_.AddEntriesFrom(input, AccessoryInfo._map_colorInfo_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
