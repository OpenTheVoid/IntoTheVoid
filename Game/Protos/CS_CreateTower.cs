// Decompiled with JetBrains decompiler
// Type: Protos.CS_CreateTower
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

public sealed class CS_CreateTower : 
  IMessage<CS_CreateTower>,
  IMessage,
  IEquatable<CS_CreateTower>,
  IDeepCloneable<CS_CreateTower>
{
  private static readonly MessageParser<CS_CreateTower> _parser = new MessageParser<CS_CreateTower>((Func<CS_CreateTower>) (() => new CS_CreateTower()));
  private UnknownFieldSet _unknownFields;
  public const int CreatorNetIdFieldNumber = 1;
  private int creatorNetId_;
  public const int AlliedEntityIdFieldNumber = 2;
  private int alliedEntityId_;
  public const int ModBuffLayerFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_modBuffLayer_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> modBuffLayer_ = new MapField<int, int>();
  public const int PosFieldNumber = 4;
  private v3 pos_;
  public const int RotFieldNumber = 5;
  private v3 rot_;
  public const int RemoveFieldNumber = 6;
  private bool remove_;
  public const int SeqIdFieldNumber = 7;
  private int seqId_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_CreateTower> Parser => CS_CreateTower._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[46];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_CreateTower.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_CreateTower()
  {
  }

  [DebuggerNonUserCode]
  public CS_CreateTower(CS_CreateTower other)
    : this()
  {
    this.creatorNetId_ = other.creatorNetId_;
    this.alliedEntityId_ = other.alliedEntityId_;
    this.modBuffLayer_ = other.modBuffLayer_.Clone();
    this.pos_ = other.pos_ != null ? other.pos_.Clone() : (v3) null;
    this.rot_ = other.rot_ != null ? other.rot_.Clone() : (v3) null;
    this.remove_ = other.remove_;
    this.seqId_ = other.seqId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_CreateTower Clone() => new CS_CreateTower(this);

  [DebuggerNonUserCode]
  public int CreatorNetId
  {
    get => this.creatorNetId_;
    set => this.creatorNetId_ = value;
  }

  [DebuggerNonUserCode]
  public int AlliedEntityId
  {
    get => this.alliedEntityId_;
    set => this.alliedEntityId_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> ModBuffLayer => this.modBuffLayer_;

  [DebuggerNonUserCode]
  public v3 Pos
  {
    get => this.pos_;
    set => this.pos_ = value;
  }

  [DebuggerNonUserCode]
  public v3 Rot
  {
    get => this.rot_;
    set => this.rot_ = value;
  }

  [DebuggerNonUserCode]
  public bool Remove
  {
    get => this.remove_;
    set => this.remove_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqId
  {
    get => this.seqId_;
    set => this.seqId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_CreateTower);

  [DebuggerNonUserCode]
  public bool Equals(CS_CreateTower other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CreatorNetId == other.CreatorNetId && this.AlliedEntityId == other.AlliedEntityId && this.ModBuffLayer.Equals(other.ModBuffLayer) && object.Equals((object) this.Pos, (object) other.Pos) && object.Equals((object) this.Rot, (object) other.Rot) && this.Remove == other.Remove && this.SeqId == other.SeqId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num1 = 1;
    int num2;
    if (this.CreatorNetId != 0)
    {
      int num3 = num1;
      num2 = this.CreatorNetId;
      int hashCode = num2.GetHashCode();
      num1 = num3 ^ hashCode;
    }
    if (this.AlliedEntityId != 0)
    {
      int num4 = num1;
      num2 = this.AlliedEntityId;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.ModBuffLayer.GetHashCode();
    if (this.pos_ != null)
      hashCode1 ^= this.Pos.GetHashCode();
    if (this.rot_ != null)
      hashCode1 ^= this.Rot.GetHashCode();
    if (this.Remove)
      hashCode1 ^= this.Remove.GetHashCode();
    if (this.SeqId != 0)
    {
      int num5 = hashCode1;
      num2 = this.SeqId;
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
    if (this.CreatorNetId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CreatorNetId);
    }
    if (this.AlliedEntityId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.AlliedEntityId);
    }
    this.modBuffLayer_.WriteTo(output, CS_CreateTower._map_modBuffLayer_codec);
    if (this.pos_ != null)
    {
      output.WriteRawTag((byte) 34);
      output.WriteMessage((IMessage) this.Pos);
    }
    if (this.rot_ != null)
    {
      output.WriteRawTag((byte) 42);
      output.WriteMessage((IMessage) this.Rot);
    }
    if (this.Remove)
    {
      output.WriteRawTag((byte) 48 /*0x30*/);
      output.WriteBool(this.Remove);
    }
    if (this.SeqId != 0)
    {
      output.WriteRawTag((byte) 56);
      output.WriteInt32(this.SeqId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.CreatorNetId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.CreatorNetId);
    if (this.AlliedEntityId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.AlliedEntityId);
    int size = num + this.modBuffLayer_.CalculateSize(CS_CreateTower._map_modBuffLayer_codec);
    if (this.pos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Pos);
    if (this.rot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Rot);
    if (this.Remove)
      size += 2;
    if (this.SeqId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_CreateTower other)
  {
    if (other == null)
      return;
    if (other.CreatorNetId != 0)
      this.CreatorNetId = other.CreatorNetId;
    if (other.AlliedEntityId != 0)
      this.AlliedEntityId = other.AlliedEntityId;
    this.modBuffLayer_.Add((IDictionary<int, int>) other.modBuffLayer_);
    if (other.pos_ != null)
    {
      if (this.pos_ == null)
        this.Pos = new v3();
      this.Pos.MergeFrom(other.Pos);
    }
    if (other.rot_ != null)
    {
      if (this.rot_ == null)
        this.Rot = new v3();
      this.Rot.MergeFrom(other.Rot);
    }
    if (other.Remove)
      this.Remove = other.Remove;
    if (other.SeqId != 0)
      this.SeqId = other.SeqId;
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
          this.CreatorNetId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.AlliedEntityId = input.ReadInt32();
          continue;
        case 26:
          this.modBuffLayer_.AddEntriesFrom(input, CS_CreateTower._map_modBuffLayer_codec);
          continue;
        case 34:
          if (this.pos_ == null)
            this.Pos = new v3();
          input.ReadMessage((IMessage) this.Pos);
          continue;
        case 42:
          if (this.rot_ == null)
            this.Rot = new v3();
          input.ReadMessage((IMessage) this.Rot);
          continue;
        case 48 /*0x30*/:
          this.Remove = input.ReadBool();
          continue;
        case 56:
          this.SeqId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
