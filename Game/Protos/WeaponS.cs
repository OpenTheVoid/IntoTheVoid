// Decompiled with JetBrains decompiler
// Type: Protos.WeaponS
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

public sealed class WeaponS : 
  IMessage<WeaponS>,
  IMessage,
  IEquatable<WeaponS>,
  IDeepCloneable<WeaponS>
{
  private static readonly MessageParser<WeaponS> _parser = new MessageParser<WeaponS>((Func<WeaponS>) (() => new WeaponS()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int ItemIDFieldNumber = 2;
  private int itemID_;
  public const int RankFieldNumber = 3;
  private int rank_;
  public const int ModsFieldNumber = 4;
  private static readonly MapField<int, Mod>.Codec _map_mods_codec = new MapField<int, Mod>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForMessage<Mod>(18U, Mod.Parser), 34U);
  private readonly MapField<int, Mod> mods_ = new MapField<int, Mod>();
  public const int SlotAttachmentFieldNumber = 5;
  private static readonly MapField<int, int>.Codec _map_slotAttachment_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8U, 0), FieldCodec.ForInt32(16U /*0x10*/, 0), 42U);
  private readonly MapField<int, int> slotAttachment_ = new MapField<int, int>();

  [DebuggerNonUserCode]
  public static MessageParser<WeaponS> Parser => WeaponS._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[75];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponS.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponS()
  {
  }

  [DebuggerNonUserCode]
  public WeaponS(WeaponS other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.itemID_ = other.itemID_;
    this.rank_ = other.rank_;
    this.mods_ = other.mods_.Clone();
    this.slotAttachment_ = other.slotAttachment_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponS Clone() => new WeaponS(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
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
  public MapField<int, int> SlotAttachment => this.slotAttachment_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeaponS);

  [DebuggerNonUserCode]
  public bool Equals(WeaponS other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.ItemID == other.ItemID && this.Rank == other.Rank && this.Mods.Equals(other.Mods) && this.SlotAttachment.Equals(other.SlotAttachment) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.ItemID != 0)
    {
      int num4 = num1;
      num2 = this.ItemID;
      int hashCode = num2.GetHashCode();
      num1 = num4 ^ hashCode;
    }
    if (this.Rank != 0)
    {
      int num5 = num1;
      num2 = this.Rank;
      int hashCode = num2.GetHashCode();
      num1 = num5 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.Mods.GetHashCode() ^ this.SlotAttachment.GetHashCode();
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
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.ItemID);
    }
    if (this.Rank != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Rank);
    }
    this.mods_.WriteTo(output, WeaponS._map_mods_codec);
    this.slotAttachment_.WriteTo(output, WeaponS._map_slotAttachment_codec);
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
    if (this.ItemID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.Rank != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.Rank);
    int size = num + this.mods_.CalculateSize(WeaponS._map_mods_codec) + this.slotAttachment_.CalculateSize(WeaponS._map_slotAttachment_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeaponS other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.Rank != 0)
      this.Rank = other.Rank;
    this.mods_.Add((IDictionary<int, Mod>) other.mods_);
    this.slotAttachment_.Add((IDictionary<int, int>) other.slotAttachment_);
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
          this.ItemID = input.ReadInt32();
          continue;
        case 24:
          this.Rank = input.ReadInt32();
          continue;
        case 34:
          this.mods_.AddEntriesFrom(input, WeaponS._map_mods_codec);
          continue;
        case 42:
          this.slotAttachment_.AddEntriesFrom(input, WeaponS._map_slotAttachment_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
