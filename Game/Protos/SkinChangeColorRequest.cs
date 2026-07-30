// Decompiled with JetBrains decompiler
// Type: Protos.SkinChangeColorRequest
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

public sealed class SkinChangeColorRequest : 
  IMessage<SkinChangeColorRequest>,
  IMessage,
  IEquatable<SkinChangeColorRequest>,
  IDeepCloneable<SkinChangeColorRequest>
{
  private static readonly MessageParser<SkinChangeColorRequest> _parser = new MessageParser<SkinChangeColorRequest>((Func<SkinChangeColorRequest>) (() => new SkinChangeColorRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int SkinIDFieldNumber = 2;
  private int skinID_;
  public const int ColorInfoFieldNumber = 3;
  private static readonly MapField<int, FrameColor>.Codec _map_colorInfo_codec = new MapField<int, FrameColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<FrameColor>(18U, FrameColor.Parser), 26U);
  private readonly MapField<int, FrameColor> colorInfo_ = new MapField<int, FrameColor>();
  public const int AccessoryColorInfosFieldNumber = 4;
  private static readonly MapField<int, AccessoryColor>.Codec _map_accessoryColorInfos_codec = new MapField<int, AccessoryColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<AccessoryColor>(18U, AccessoryColor.Parser), 34U);
  private readonly MapField<int, AccessoryColor> accessoryColorInfos_ = new MapField<int, AccessoryColor>();

  [DebuggerNonUserCode]
  public static MessageParser<SkinChangeColorRequest> Parser => SkinChangeColorRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[101];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SkinChangeColorRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SkinChangeColorRequest()
  {
  }

  [DebuggerNonUserCode]
  public SkinChangeColorRequest(SkinChangeColorRequest other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.skinID_ = other.skinID_;
    this.colorInfo_ = other.colorInfo_.Clone();
    this.accessoryColorInfos_ = other.accessoryColorInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SkinChangeColorRequest Clone() => new SkinChangeColorRequest(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int SkinID
  {
    get => this.skinID_;
    set => this.skinID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, FrameColor> ColorInfo => this.colorInfo_;

  [DebuggerNonUserCode]
  public MapField<int, AccessoryColor> AccessoryColorInfos => this.accessoryColorInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SkinChangeColorRequest);

  [DebuggerNonUserCode]
  public bool Equals(SkinChangeColorRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.SkinID == other.SkinID && this.ColorInfo.Equals(other.ColorInfo) && this.AccessoryColorInfos.Equals(other.AccessoryColorInfos) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.SeqID != 0)
    {
      int num3 = num1;
      num2 = this.SeqID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.SkinID != 0)
    {
      int num4 = num1;
      num2 = this.SkinID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.ColorInfo.GetHashCode() ^ this.AccessoryColorInfos.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SeqID);
    }
    if (this.SkinID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SkinID);
    }
    this.colorInfo_.WriteTo(output, SkinChangeColorRequest._map_colorInfo_codec);
    this.accessoryColorInfos_.WriteTo(output, SkinChangeColorRequest._map_accessoryColorInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this.SkinID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SkinID);
    int size = num + this.colorInfo_.CalculateSize(SkinChangeColorRequest._map_colorInfo_codec) + this.accessoryColorInfos_.CalculateSize(SkinChangeColorRequest._map_accessoryColorInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SkinChangeColorRequest other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.SkinID != 0)
      this.SkinID = other.SkinID;
    this.colorInfo_.Add((IDictionary<int, FrameColor>) other.colorInfo_);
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
          this.SeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SkinID = input.ReadInt32();
          continue;
        case 26:
          this.colorInfo_.AddEntriesFrom(input, SkinChangeColorRequest._map_colorInfo_codec);
          continue;
        case 34:
          this.accessoryColorInfos_.AddEntriesFrom(input, SkinChangeColorRequest._map_accessoryColorInfos_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
