// Decompiled with JetBrains decompiler
// Type: Protos.CharacterSquadFormat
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

public sealed class CharacterSquadFormat : 
  IMessage<CharacterSquadFormat>,
  IMessage,
  IEquatable<CharacterSquadFormat>,
  IDeepCloneable<CharacterSquadFormat>
{
  private static readonly MessageParser<CharacterSquadFormat> _parser = new MessageParser<CharacterSquadFormat>((Func<CharacterSquadFormat>) (() => new CharacterSquadFormat()));
  private UnknownFieldSet _unknownFields;
  public const int SquadIDFieldNumber = 1;
  private int squadID_;
  public const int SquadNameFieldNumber = 2;
  private string squadName_ = "";
  public const int SquadsFieldNumber = 3;
  private static readonly MapField<int, SquadEntity>.Codec _map_squads_codec = new MapField<int, SquadEntity>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<SquadEntity>(18U, SquadEntity.Parser), 26U);
  private readonly MapField<int, SquadEntity> squads_ = new MapField<int, SquadEntity>();
  public const int WheelsFieldNumber = 4;
  private static readonly MapField<int, SquadInWheel>.Codec _map_wheels_codec = new MapField<int, SquadInWheel>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<SquadInWheel>(18U, SquadInWheel.Parser), 34U);
  private readonly MapField<int, SquadInWheel> wheels_ = new MapField<int, SquadInWheel>();

  [DebuggerNonUserCode]
  public static MessageParser<CharacterSquadFormat> Parser => CharacterSquadFormat._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[23];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CharacterSquadFormat.Descriptor;
  }

  [DebuggerNonUserCode]
  public CharacterSquadFormat()
  {
  }

  [DebuggerNonUserCode]
  public CharacterSquadFormat(CharacterSquadFormat other)
    : this()
  {
    this.squadID_ = other.squadID_;
    this.squadName_ = other.squadName_;
    this.squads_ = other.squads_.Clone();
    this.wheels_ = other.wheels_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CharacterSquadFormat Clone() => new CharacterSquadFormat(this);

  [DebuggerNonUserCode]
  public int SquadID
  {
    get => this.squadID_;
    set => this.squadID_ = value;
  }

  [DebuggerNonUserCode]
  public string SquadName
  {
    get => this.squadName_;
    set => this.squadName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MapField<int, SquadEntity> Squads => this.squads_;

  [DebuggerNonUserCode]
  public MapField<int, SquadInWheel> Wheels => this.wheels_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CharacterSquadFormat);

  [DebuggerNonUserCode]
  public bool Equals(CharacterSquadFormat other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SquadID == other.SquadID && !(this.SquadName != other.SquadName) && this.Squads.Equals(other.Squads) && this.Wheels.Equals(other.Wheels) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.SquadID != 0)
      num ^= this.SquadID.GetHashCode();
    if (this.SquadName.Length != 0)
      num ^= this.SquadName.GetHashCode();
    int hashCode = num ^ this.Squads.GetHashCode() ^ this.Wheels.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SquadID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SquadID);
    }
    if (this.SquadName.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.SquadName);
    }
    this.squads_.WriteTo(output, CharacterSquadFormat._map_squads_codec);
    this.wheels_.WriteTo(output, CharacterSquadFormat._map_wheels_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SquadID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SquadID);
    if (this.SquadName.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.SquadName);
    int size = num + this.squads_.CalculateSize(CharacterSquadFormat._map_squads_codec) + this.wheels_.CalculateSize(CharacterSquadFormat._map_wheels_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CharacterSquadFormat other)
  {
    if (other == null)
      return;
    if (other.SquadID != 0)
      this.SquadID = other.SquadID;
    if (other.SquadName.Length != 0)
      this.SquadName = other.SquadName;
    this.squads_.Add((IDictionary<int, SquadEntity>) other.squads_);
    this.wheels_.Add((IDictionary<int, SquadInWheel>) other.wheels_);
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
          this.SquadID = input.ReadInt32();
          continue;
        case 18:
          this.SquadName = input.ReadString();
          continue;
        case 26:
          this.squads_.AddEntriesFrom(input, CharacterSquadFormat._map_squads_codec);
          continue;
        case 34:
          this.wheels_.AddEntriesFrom(input, CharacterSquadFormat._map_wheels_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
