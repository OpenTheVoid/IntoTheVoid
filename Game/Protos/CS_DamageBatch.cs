// Decompiled with JetBrains decompiler
// Type: Protos.CS_DamageBatch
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

public sealed class CS_DamageBatch : 
  IMessage<CS_DamageBatch>,
  IMessage,
  IEquatable<CS_DamageBatch>,
  IDeepCloneable<CS_DamageBatch>
{
  private static readonly MessageParser<CS_DamageBatch> _parser = new MessageParser<CS_DamageBatch>((Func<CS_DamageBatch>) (() => new CS_DamageBatch()));
  private UnknownFieldSet _unknownFields;
  public const int NidFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_nid_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> nid_ = new RepeatedField<int>();
  public const int DamageFieldNumber = 2;
  private static readonly FieldCodec<int> _repeated_damage_codec = FieldCodec.ForInt32(18U);
  private readonly RepeatedField<int> damage_ = new RepeatedField<int>();
  public const int AttackerFieldNumber = 3;
  private static readonly FieldCodec<int> _repeated_attacker_codec = FieldCodec.ForInt32(26U);
  private readonly RepeatedField<int> attacker_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<CS_DamageBatch> Parser => CS_DamageBatch._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[54];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_DamageBatch.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_DamageBatch()
  {
  }

  [DebuggerNonUserCode]
  public CS_DamageBatch(CS_DamageBatch other)
    : this()
  {
    this.nid_ = other.nid_.Clone();
    this.damage_ = other.damage_.Clone();
    this.attacker_ = other.attacker_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_DamageBatch Clone() => new CS_DamageBatch(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> Nid => this.nid_;

  [DebuggerNonUserCode]
  public RepeatedField<int> Damage => this.damage_;

  [DebuggerNonUserCode]
  public RepeatedField<int> Attacker => this.attacker_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_DamageBatch);

  [DebuggerNonUserCode]
  public bool Equals(CS_DamageBatch other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.nid_.Equals(other.nid_) && this.damage_.Equals(other.damage_) && this.attacker_.Equals(other.attacker_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.nid_.GetHashCode() ^ this.damage_.GetHashCode() ^ this.attacker_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.nid_.WriteTo(output, CS_DamageBatch._repeated_nid_codec);
    this.damage_.WriteTo(output, CS_DamageBatch._repeated_damage_codec);
    this.attacker_.WriteTo(output, CS_DamageBatch._repeated_attacker_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.nid_.CalculateSize(CS_DamageBatch._repeated_nid_codec) + this.damage_.CalculateSize(CS_DamageBatch._repeated_damage_codec) + this.attacker_.CalculateSize(CS_DamageBatch._repeated_attacker_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_DamageBatch other)
  {
    if (other == null)
      return;
    this.nid_.Add((IEnumerable<int>) other.nid_);
    this.damage_.Add((IEnumerable<int>) other.damage_);
    this.attacker_.Add((IEnumerable<int>) other.attacker_);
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
        case 10:
          this.nid_.AddEntriesFrom(input, CS_DamageBatch._repeated_nid_codec);
          continue;
        case 16 /*0x10*/:
        case 18:
          this.damage_.AddEntriesFrom(input, CS_DamageBatch._repeated_damage_codec);
          continue;
        case 24:
        case 26:
          this.attacker_.AddEntriesFrom(input, CS_DamageBatch._repeated_attacker_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
