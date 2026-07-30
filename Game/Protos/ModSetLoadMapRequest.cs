// Decompiled with JetBrains decompiler
// Type: Protos.ModSetLoadMapRequest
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

public sealed class ModSetLoadMapRequest : 
  IMessage<ModSetLoadMapRequest>,
  IMessage,
  IEquatable<ModSetLoadMapRequest>,
  IDeepCloneable<ModSetLoadMapRequest>
{
  private static readonly MessageParser<ModSetLoadMapRequest> _parser = new MessageParser<ModSetLoadMapRequest>((Func<ModSetLoadMapRequest>) (() => new ModSetLoadMapRequest()));
  private UnknownFieldSet _unknownFields;
  public const int CarrierSeqIDFieldNumber = 1;
  private int carrierSeqID_;
  public const int ItemTypeFieldNumber = 2;
  private int itemType_;
  public const int LoadMapFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_loadMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> loadMap_ = new MapField<int, int>();
  public const int GroupIDFieldNumber = 4;
  private int groupID_;

  [DebuggerNonUserCode]
  public static MessageParser<ModSetLoadMapRequest> Parser => ModSetLoadMapRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModSetLoadMapRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModSetLoadMapRequest()
  {
  }

  [DebuggerNonUserCode]
  public ModSetLoadMapRequest(ModSetLoadMapRequest other)
    : this()
  {
    this.carrierSeqID_ = other.carrierSeqID_;
    this.itemType_ = other.itemType_;
    this.loadMap_ = other.loadMap_.Clone();
    this.groupID_ = other.groupID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModSetLoadMapRequest Clone() => new ModSetLoadMapRequest(this);

  [DebuggerNonUserCode]
  public int CarrierSeqID
  {
    get => this.carrierSeqID_;
    set => this.carrierSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemType
  {
    get => this.itemType_;
    set => this.itemType_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> LoadMap => this.loadMap_;

  [DebuggerNonUserCode]
  public int GroupID
  {
    get => this.groupID_;
    set => this.groupID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModSetLoadMapRequest);

  [DebuggerNonUserCode]
  public bool Equals(ModSetLoadMapRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CarrierSeqID == other.CarrierSeqID && this.ItemType == other.ItemType && this.LoadMap.Equals(other.LoadMap) && this.GroupID == other.GroupID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.CarrierSeqID != 0)
    {
      int num3 = num1;
      num2 = this.CarrierSeqID;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.ItemType != 0)
    {
      int num4 = num1;
      num2 = this.ItemType;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.LoadMap.GetHashCode();
    if (this.GroupID != 0)
    {
      int num5 = hashCode1;
      num2 = this.GroupID;
      int hashCode2 = num2.GetHashCode();
      hashCode1 = num5 ^ hashCode2;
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
    if (this.CarrierSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CarrierSeqID);
    }
    if (this.ItemType != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemType);
    }
    this.loadMap_.WriteTo(output, ModSetLoadMapRequest._map_loadMap_codec);
    if (this.GroupID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.GroupID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CarrierSeqID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CarrierSeqID);
    if (this.ItemType != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemType);
    int size = num + this.loadMap_.CalculateSize(ModSetLoadMapRequest._map_loadMap_codec);
    if (this.GroupID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GroupID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModSetLoadMapRequest other)
  {
    if (other == null)
      return;
    if (other.CarrierSeqID != 0)
      this.CarrierSeqID = other.CarrierSeqID;
    if (other.ItemType != 0)
      this.ItemType = other.ItemType;
    this.loadMap_.Add((IDictionary<int, int>) other.loadMap_);
    if (other.GroupID != 0)
      this.GroupID = other.GroupID;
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
          this.CarrierSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.ItemType = input.ReadInt32();
          continue;
        case 26:
          this.loadMap_.AddEntriesFrom(input, ModSetLoadMapRequest._map_loadMap_codec);
          continue;
        case 32 /*0x20*/:
          this.GroupID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
