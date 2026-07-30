// Decompiled with JetBrains decompiler
// Type: Protos.AlertLevel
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

public sealed class AlertLevel : 
  IMessage<AlertLevel>,
  IMessage,
  IEquatable<AlertLevel>,
  IDeepCloneable<AlertLevel>
{
  private static readonly MessageParser<AlertLevel> _parser = new MessageParser<AlertLevel>((Func<AlertLevel>) (() => new AlertLevel()));
  private UnknownFieldSet _unknownFields;
  public const int LevelIDFieldNumber = 1;
  private int levelID_;
  public const int BuffIDsFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_buffIDs_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> buffIDs_ = new RepeatedField<int>();
  public const int ModIDsFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_modIDs_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> modIDs_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<AlertLevel> Parser => AlertLevel._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameReflection.Descriptor.MessageTypes[240 /*0xF0*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AlertLevel.Descriptor;
  }

  [DebuggerNonUserCode]
  public AlertLevel()
  {
  }

  [DebuggerNonUserCode]
  public AlertLevel(AlertLevel other)
    : this()
  {
    this.levelID_ = other.levelID_;
    this.buffIDs_ = other.buffIDs_.Clone();
    this.modIDs_ = other.modIDs_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AlertLevel Clone() => new AlertLevel(this);

  [DebuggerNonUserCode]
  public int LevelID
  {
    get => this.levelID_;
    set => this.levelID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> BuffIDs => this.buffIDs_;

  [DebuggerNonUserCode]
  public RepeatedField<int> ModIDs => this.modIDs_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AlertLevel);

  [DebuggerNonUserCode]
  public bool Equals(AlertLevel other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.LevelID == other.LevelID && this.buffIDs_.Equals(other.buffIDs_) && this.modIDs_.Equals(other.modIDs_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.LevelID != 0)
      num ^= this.LevelID.GetHashCode();
    int hashCode = num ^ this.buffIDs_.GetHashCode() ^ this.modIDs_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.LevelID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.LevelID);
    }
    this.buffIDs_.WriteTo(output, AlertLevel._repeated_buffIDs_codec);
    this.modIDs_.WriteTo(output, AlertLevel._repeated_modIDs_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.LevelID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.LevelID);
    int size = num + this.buffIDs_.CalculateSize(AlertLevel._repeated_buffIDs_codec) + this.modIDs_.CalculateSize(AlertLevel._repeated_modIDs_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AlertLevel other)
  {
    if (other == null)
      return;
    if (other.LevelID != 0)
      this.LevelID = other.LevelID;
    this.buffIDs_.Add((IEnumerable<int>) other.buffIDs_);
    this.modIDs_.Add((IEnumerable<int>) other.modIDs_);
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
          this.LevelID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
        case 18:
          this.buffIDs_.AddEntriesFrom(input, AlertLevel._repeated_buffIDs_codec);
          continue;
        case 24:
        case 26:
          this.modIDs_.AddEntriesFrom(input, AlertLevel._repeated_modIDs_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
