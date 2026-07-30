// Decompiled with JetBrains decompiler
// Type: Protos.ChangeFrameSkinAccessoryColorResponse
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

public sealed class ChangeFrameSkinAccessoryColorResponse : 
  IMessage<ChangeFrameSkinAccessoryColorResponse>,
  IMessage,
  IEquatable<ChangeFrameSkinAccessoryColorResponse>,
  IDeepCloneable<ChangeFrameSkinAccessoryColorResponse>
{
  private static readonly MessageParser<ChangeFrameSkinAccessoryColorResponse> _parser = new MessageParser<ChangeFrameSkinAccessoryColorResponse>((Func<ChangeFrameSkinAccessoryColorResponse>) (() => new ChangeFrameSkinAccessoryColorResponse()));
  private UnknownFieldSet _unknownFields;
  public const int FrameSeqIDFieldNumber = 1;
  private int frameSeqID_;
  public const int SkinIDFieldNumber = 2;
  private int skinID_;
  public const int AccessoryMapFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_accessoryMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> accessoryMap_ = new MapField<int, int>();
  public const int ColorInfoFieldNumber = 4;
  private static readonly MapField<int, FrameColor>.Codec _map_colorInfo_codec = new MapField<int, FrameColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<FrameColor>(18U, FrameColor.Parser), 34U);
  private readonly MapField<int, FrameColor> colorInfo_ = new MapField<int, FrameColor>();
  public const int AccessoryColorInfosFieldNumber = 5;
  private static readonly MapField<int, AccessoryColor>.Codec _map_accessoryColorInfos_codec = new MapField<int, AccessoryColor>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<AccessoryColor>(18U, AccessoryColor.Parser), 42U);
  private readonly MapField<int, AccessoryColor> accessoryColorInfos_ = new MapField<int, AccessoryColor>();
  public const int UpdateInfoFieldNumber = 6;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<ChangeFrameSkinAccessoryColorResponse> Parser
  {
    get => ChangeFrameSkinAccessoryColorResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[175];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ChangeFrameSkinAccessoryColorResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ChangeFrameSkinAccessoryColorResponse()
  {
  }

  [DebuggerNonUserCode]
  public ChangeFrameSkinAccessoryColorResponse(ChangeFrameSkinAccessoryColorResponse other)
    : this()
  {
    this.frameSeqID_ = other.frameSeqID_;
    this.skinID_ = other.skinID_;
    this.accessoryMap_ = other.accessoryMap_.Clone();
    this.colorInfo_ = other.colorInfo_.Clone();
    this.accessoryColorInfos_ = other.accessoryColorInfos_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ChangeFrameSkinAccessoryColorResponse Clone()
  {
    return new ChangeFrameSkinAccessoryColorResponse(this);
  }

  [DebuggerNonUserCode]
  public int FrameSeqID
  {
    get => this.frameSeqID_;
    set => this.frameSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int SkinID
  {
    get => this.skinID_;
    set => this.skinID_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> AccessoryMap => this.accessoryMap_;

  [DebuggerNonUserCode]
  public MapField<int, FrameColor> ColorInfo => this.colorInfo_;

  [DebuggerNonUserCode]
  public MapField<int, AccessoryColor> AccessoryColorInfos => this.accessoryColorInfos_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as ChangeFrameSkinAccessoryColorResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(ChangeFrameSkinAccessoryColorResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FrameSeqID == other.FrameSeqID && this.SkinID == other.SkinID && this.AccessoryMap.Equals(other.AccessoryMap) && this.ColorInfo.Equals(other.ColorInfo) && this.AccessoryColorInfos.Equals(other.AccessoryColorInfos) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.FrameSeqID != 0)
    {
      int num3 = num1;
      num2 = this.FrameSeqID;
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
    int hashCode1 = num1 ^ this.AccessoryMap.GetHashCode() ^ this.ColorInfo.GetHashCode() ^ this.AccessoryColorInfos.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.FrameSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.FrameSeqID);
    }
    if (this.SkinID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.SkinID);
    }
    this.accessoryMap_.WriteTo(output, ChangeFrameSkinAccessoryColorResponse._map_accessoryMap_codec);
    this.colorInfo_.WriteTo(output, ChangeFrameSkinAccessoryColorResponse._map_colorInfo_codec);
    this.accessoryColorInfos_.WriteTo(output, ChangeFrameSkinAccessoryColorResponse._map_accessoryColorInfos_codec);
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 50);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.FrameSeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.FrameSeqID);
    if (this.SkinID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SkinID);
    int size = num + this.accessoryMap_.CalculateSize(ChangeFrameSkinAccessoryColorResponse._map_accessoryMap_codec) + this.colorInfo_.CalculateSize(ChangeFrameSkinAccessoryColorResponse._map_colorInfo_codec) + this.accessoryColorInfos_.CalculateSize(ChangeFrameSkinAccessoryColorResponse._map_accessoryColorInfos_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ChangeFrameSkinAccessoryColorResponse other)
  {
    if (other == null)
      return;
    if (other.FrameSeqID != 0)
      this.FrameSeqID = other.FrameSeqID;
    if (other.SkinID != 0)
      this.SkinID = other.SkinID;
    this.accessoryMap_.Add((IDictionary<int, int>) other.accessoryMap_);
    this.colorInfo_.Add((IDictionary<int, FrameColor>) other.colorInfo_);
    this.accessoryColorInfos_.Add((IDictionary<int, AccessoryColor>) other.accessoryColorInfos_);
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          this.FrameSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.SkinID = input.ReadInt32();
          continue;
        case 26:
          this.accessoryMap_.AddEntriesFrom(input, ChangeFrameSkinAccessoryColorResponse._map_accessoryMap_codec);
          continue;
        case 34:
          this.colorInfo_.AddEntriesFrom(input, ChangeFrameSkinAccessoryColorResponse._map_colorInfo_codec);
          continue;
        case 42:
          this.accessoryColorInfos_.AddEntriesFrom(input, ChangeFrameSkinAccessoryColorResponse._map_accessoryColorInfos_codec);
          continue;
        case 50:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
