// Decompiled with JetBrains decompiler
// Type: Protos.PetSliceItem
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

public sealed class PetSliceItem : 
  IMessage<PetSliceItem>,
  IMessage,
  IEquatable<PetSliceItem>,
  IDeepCloneable<PetSliceItem>
{
  private static readonly MessageParser<PetSliceItem> _parser = new MessageParser<PetSliceItem>((Func<PetSliceItem>) (() => new PetSliceItem()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private int seqID_;
  public const int EggIDFieldNumber = 2;
  private int eggID_;
  public const int ItemIDFieldNumber = 3;
  private int itemID_;
  public const int PetIDFieldNumber = 4;
  private int petID_;
  public const int GeneFieldNumber = 5;
  private static readonly FieldCodec<int> _repeated_gene_codec = FieldCodec.ForInt32(42U);
  private readonly RepeatedField<int> gene_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<PetSliceItem> Parser => PetSliceItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[64 /*0x40*/];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PetSliceItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public PetSliceItem()
  {
  }

  [DebuggerNonUserCode]
  public PetSliceItem(PetSliceItem other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this.eggID_ = other.eggID_;
    this.itemID_ = other.itemID_;
    this.petID_ = other.petID_;
    this.gene_ = other.gene_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PetSliceItem Clone() => new PetSliceItem(this);

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public int EggID
  {
    get => this.eggID_;
    set => this.eggID_ = value;
  }

  [DebuggerNonUserCode]
  public int ItemID
  {
    get => this.itemID_;
    set => this.itemID_ = value;
  }

  [DebuggerNonUserCode]
  public int PetID
  {
    get => this.petID_;
    set => this.petID_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<int> Gene => this.gene_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PetSliceItem);

  [DebuggerNonUserCode]
  public bool Equals(PetSliceItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && this.EggID == other.EggID && this.ItemID == other.ItemID && this.PetID == other.PetID && this.gene_.Equals(other.gene_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.EggID != 0)
    {
      int num4 = num1;
      num2 = this.EggID;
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
    if (this.PetID != 0)
    {
      int num6 = num1;
      num2 = this.PetID;
      int hashCode = num2.GetHashCode();
      num1 = num6 ^ hashCode;
    }
    int hashCode1 = num1 ^ this.gene_.GetHashCode();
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
    if (this.EggID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.EggID);
    }
    if (this.ItemID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.ItemID);
    }
    if (this.PetID != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.PetID);
    }
    this.gene_.WriteTo(output, PetSliceItem._repeated_gene_codec);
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
    if (this.EggID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.EggID);
    if (this.ItemID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.ItemID);
    if (this.PetID != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.PetID);
    int size = num + this.gene_.CalculateSize(PetSliceItem._repeated_gene_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PetSliceItem other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
    if (other.EggID != 0)
      this.EggID = other.EggID;
    if (other.ItemID != 0)
      this.ItemID = other.ItemID;
    if (other.PetID != 0)
      this.PetID = other.PetID;
    this.gene_.Add((IEnumerable<int>) other.gene_);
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
          this.EggID = input.ReadInt32();
          continue;
        case 24:
          this.ItemID = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.PetID = input.ReadInt32();
          continue;
        case 40:
        case 42:
          this.gene_.AddEntriesFrom(input, PetSliceItem._repeated_gene_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
