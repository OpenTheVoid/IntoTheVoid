// Decompiled with JetBrains decompiler
// Type: Protos.CS_ReportModBuffAndSkillLv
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

public sealed class CS_ReportModBuffAndSkillLv : 
  IMessage<CS_ReportModBuffAndSkillLv>,
  IMessage,
  IEquatable<CS_ReportModBuffAndSkillLv>,
  IDeepCloneable<CS_ReportModBuffAndSkillLv>
{
  private static readonly MessageParser<CS_ReportModBuffAndSkillLv> _parser = new MessageParser<CS_ReportModBuffAndSkillLv>((Func<CS_ReportModBuffAndSkillLv>) (() => new CS_ReportModBuffAndSkillLv()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int ModBuffsFieldNumber = 2;
  private static readonly MapField<int, int>.Codec _map_modBuffs_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 18U);
  private readonly MapField<int, int> modBuffs_ = new MapField<int, int>();
  public const int SkillLevelsFieldNumber = 3;
  private static readonly MapField<int, int>.Codec _map_skillLevels_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 26U);
  private readonly MapField<int, int> skillLevels_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<CS_ReportModBuffAndSkillLv> Parser
  {
    get => CS_ReportModBuffAndSkillLv._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[38];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_ReportModBuffAndSkillLv.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_ReportModBuffAndSkillLv()
  {
  }

  [DebuggerNonUserCode]
  public CS_ReportModBuffAndSkillLv(CS_ReportModBuffAndSkillLv other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.modBuffs_ = other.modBuffs_.Clone();
    this.skillLevels_ = other.skillLevels_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_ReportModBuffAndSkillLv Clone() => new CS_ReportModBuffAndSkillLv(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, int> ModBuffs => this.modBuffs_;

  [DebuggerNonUserCode]
  public MapField<int, int> SkillLevels => this.skillLevels_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_ReportModBuffAndSkillLv);

  [DebuggerNonUserCode]
  public bool Equals(CS_ReportModBuffAndSkillLv other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.ModBuffs.Equals(other.ModBuffs) && this.SkillLevels.Equals(other.SkillLevels) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.NetworkedId != 0)
      num ^= this.NetworkedId.GetHashCode();
    int hashCode = num ^ this.ModBuffs.GetHashCode() ^ this.SkillLevels.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    this.modBuffs_.WriteTo(output, CS_ReportModBuffAndSkillLv._map_modBuffs_codec);
    this.skillLevels_.WriteTo(output, CS_ReportModBuffAndSkillLv._map_skillLevels_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.NetworkedId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    int size = num + this.modBuffs_.CalculateSize(CS_ReportModBuffAndSkillLv._map_modBuffs_codec) + this.skillLevels_.CalculateSize(CS_ReportModBuffAndSkillLv._map_skillLevels_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_ReportModBuffAndSkillLv other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    this.modBuffs_.Add((IDictionary<int, int>) other.modBuffs_);
    this.skillLevels_.Add((IDictionary<int, int>) other.skillLevels_);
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
          this.NetworkedId = input.ReadInt32();
          continue;
        case 18:
          this.modBuffs_.AddEntriesFrom(input, CS_ReportModBuffAndSkillLv._map_modBuffs_codec);
          continue;
        case 26:
          this.skillLevels_.AddEntriesFrom(input, CS_ReportModBuffAndSkillLv._map_skillLevels_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
