// Decompiled with JetBrains decompiler
// Type: Protos.TowerSquadFormat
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

public sealed class TowerSquadFormat : 
  IMessage<TowerSquadFormat>,
  IMessage,
  IEquatable<TowerSquadFormat>,
  IDeepCloneable<TowerSquadFormat>
{
  private static readonly MessageParser<TowerSquadFormat> _parser = new MessageParser<TowerSquadFormat>((Func<TowerSquadFormat>) (() => new TowerSquadFormat()));
  private UnknownFieldSet _unknownFields;
  public const int SquadIdxFieldNumber = 1;
  private int squadIdx_;
  public const int SquadNameFieldNumber = 2;
  private string squadName_ = "";
  public const int TowersFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_towers_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> towers_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<TowerSquadFormat> Parser => TowerSquadFormat._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[33];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => TowerSquadFormat.Descriptor;
  }

  [DebuggerNonUserCode]
  public TowerSquadFormat()
  {
  }

  [DebuggerNonUserCode]
  public TowerSquadFormat(TowerSquadFormat other)
    : this()
  {
    this.squadIdx_ = other.squadIdx_;
    this.squadName_ = other.squadName_;
    this.towers_ = other.towers_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public TowerSquadFormat Clone() => new TowerSquadFormat(this);

  [DebuggerNonUserCode]
  public int SquadIdx
  {
    get => this.squadIdx_;
    set => this.squadIdx_ = value;
  }

  [DebuggerNonUserCode]
  public string SquadName
  {
    get => this.squadName_;
    set => this.squadName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MapField<int, int> Towers => this.towers_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as TowerSquadFormat);

  [DebuggerNonUserCode]
  public bool Equals(TowerSquadFormat other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SquadIdx == other.SquadIdx && !(this.SquadName != other.SquadName) && this.Towers.Equals(other.Towers) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.SquadIdx != 0)
      num ^= this.SquadIdx.GetHashCode();
    if (this.SquadName.Length != 0)
      num ^= this.SquadName.GetHashCode();
    int hashCode = num ^ this.Towers.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SquadIdx != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SquadIdx);
    }
    if (this.SquadName.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.SquadName);
    }
    this.towers_.WriteTo(output, TowerSquadFormat._map_towers_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SquadIdx != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.SquadIdx);
    if (this.SquadName.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.SquadName);
    int size = num + this.towers_.CalculateSize(TowerSquadFormat._map_towers_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(TowerSquadFormat other)
  {
    if (other == null)
      return;
    if (other.SquadIdx != 0)
      this.SquadIdx = other.SquadIdx;
    if (other.SquadName.Length != 0)
      this.SquadName = other.SquadName;
    this.towers_.Add((IDictionary<int, int>) other.towers_);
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
          this.SquadIdx = input.ReadInt32();
          continue;
        case 18:
          this.SquadName = input.ReadString();
          continue;
        case 26:
          this.towers_.AddEntriesFrom(input, TowerSquadFormat._map_towers_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
