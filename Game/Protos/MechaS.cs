// Decompiled with JetBrains decompiler
// Type: Protos.MechaS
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

public sealed class MechaS : IMessage<MechaS>, IMessage, IEquatable<MechaS>, IDeepCloneable<MechaS>
{
  private static readonly MessageParser<MechaS> _parser = new MessageParser<MechaS>((Func<MechaS>) (() => new MechaS()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int SlotFieldNumber = 2;
  private int slot_;
  public const int ItemIDFieldNumber = 3;
  private int itemID_;
  public const int RankFieldNumber = 4;
  private int rank_;
  public const int ModsFieldNumber = 5;
  private static readonly MapField<int, Mod>.Codec _map_mods_codec = new MapField<int, Mod>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<Mod>(18U, Mod.Parser), 42U);
  private readonly MapField<int, Mod> mods_ = new MapField<int, Mod>();

  [DebuggerNonUserCode]
  public static MessageParser<MechaS> Parser => MechaS._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[77];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => MechaS.Descriptor;
  }

  [DebuggerNonUserCode]
  public MechaS()
  {
  }

  [DebuggerNonUserCode]
  public MechaS(MechaS other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.slot_ = other.slot_;
    this.itemID_ = other.itemID_;
    this.rank_ = other.rank_;
    this.mods_ = other.mods_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public MechaS Clone() => new MechaS(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int Slot
  {
    get => this.slot_;
    set => this.slot_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int Rank
  {
    get => this.rank_;
    set => this.rank_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<int, Mod> Mods => this.mods_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as MechaS);

  [DebuggerNonUserCode]
  public bool Equals(MechaS other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.Slot == other.Slot && this.ItemID == other.ItemID && this.Rank == other.Rank && this.Mods.Equals(other.Mods) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.Slot != 0)
    {
      int num4 = num1;
      num2 = this.Slot;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.ItemID != 0)
    {
      int num5 = num1;
      num2 = this.ItemID;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    if (this.Rank != 0)
    {
      int num6 = num1;
      num2 = this.Rank;
      int hashCode = num2.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.Mods.GetHashCode();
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
    if (this.Slot != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Slot);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.ItemID);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Rank);
    }
    this.mods_.WriteTo(output, MechaS._map_mods_codec);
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
    if (this.Slot != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Slot);
    if (this.ItemID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.Rank != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    int size = num + this.mods_.CalculateSize(MechaS._map_mods_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(MechaS other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.Slot != 0)
      this.Slot = other.Slot;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    this.mods_.Add((IDictionary<int, Mod>) other.mods_);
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
          this.Slot = input.ReadInt32();
          continue;
        case 24:
          this.ItemID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Rank = input.ReadInt32();
          continue;
        case 42:
          this.mods_.AddEntriesFrom(input, MechaS._map_mods_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
